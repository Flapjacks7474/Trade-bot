#include "FFTSVehicles.h"
#include <algorithm>
#include <cmath>

namespace ffts {

namespace {
constexpr double Pi = 3.14159265358979323846;
double clampd(double v, double a, double b) { return v < a ? a : (v > b ? b : v); }
double clamp01(double v) { return clampd(v, 0, 1); }
double sgn(double v) { return v > 0 ? 1 : (v < 0 ? -1 : 0); }
/** Rng::chance with a double threshold (the reference compares in double precision). */
bool chance(Rng& r, double p) { if (p <= 0) return false; if (p >= 1) return true; return static_cast<double>(r.value()) < p; }
}

double normDeg(double d) { d = std::fmod(d, 360.0); if (d > 180) d -= 360; if (d <= -180) d += 360; return d; }

CarStats statsFor(const Json& d, const std::vector<std::string>& upgrades, const Json& upgradeDefs) {
    CarStats s;
    s.maxSpeed = d["MaxSpeedKph"].num() / 3.6; s.accel = d["Acceleration"].num(); s.braking = d["Braking"].num();
    s.steer = d["SteeringResponse"].num(); s.grip = d["Grip"].num(); s.traction = d["Traction"].num(); s.durability = d["Durability"].num();
    for (const std::string& id : upgrades)
        for (const Json& u : upgradeDefs.items()) {
            if (u["Id"].str() != id) continue;
            s.accel += u["AccelerationBonus"].num(); s.maxSpeed += u["MaxSpeedBonusKph"].num() / 3.6; s.braking += u["BrakingBonus"].num();
            s.grip += u["GripBonus"].num(); s.steer += u["SteeringBonus"].num(); s.nitrous += u["NitrousCapacity"].num();
            break;
        }
    return s;
}

// ================================================================================================= car
Car::Car(const CarStats& stats, const std::string& p, double dmg) : s(stats), preset(p), damage(dmg), nos(stats.nitrous) {}

double Car::maxSpeed() const { return s.maxSpeed * (damage >= 90 ? 0.8 : 1) * (nosActive ? 1.15 : 1); }

void Car::step(const DriveInput& in, double dt) {
    const double surface = in.surface > 0 ? clampd(in.surface, 0.2, 1.2) : 1;
    const double throttle = wrecked() ? 0 : clamp01(in.throttle), brake = clamp01(in.brake), steer = clampd(in.steer, -1, 1);
    nosActive = in.nitrous && !wrecked() && nos > 0 && throttle > 0.1 && speed > 1;
    if (nosActive) nos = std::max(0.0, nos - dt);
    const double max = maxSpeed();
    if (throttle > 0 && speed >= -0.1) {
        const double r = clamp01(speed / max), launch = speed < 8 ? clampd(s.traction * surface, 0.3, 1.2) : 1;
        speed += throttle * (s.accel * accelFactor() * launch * (1 - r * r) + (nosActive ? s.accel * 0.6 : 0)) * dt;
    }
    if (brake > 0) {
        if (speed > 0.05) speed = std::max(0.0, speed - brake * s.braking * brakeMul() * surface * dt);
        else if (speed > -7) speed = std::max(-7.0, speed - brake * s.accel * 0.5 * dt);
    }
    if (throttle > 0 && speed < -0.1) speed = std::min(0.0, speed + s.braking * dt);
    const double drag = (0.25 + 0.0005 * speed * speed) * dt;
    speed = std::fabs(speed) <= drag ? (throttle > 0 || brake > 0 ? speed : 0) : speed - sgn(speed) * drag;
    if (speed > max) speed = std::max(max, speed - 6 * dt);

    const double grip = s.grip * gripMul() * surface * (in.handbrake ? 0.35 : 1);
    const double abs = std::fabs(speed);
    const double sf = clamp01(abs / 6) * (1 - 0.45 * clamp01(abs / s.maxSpeed));
    double yaw = steer * s.steer * steerMul() * sf * (speed == 0 ? 1 : sgn(speed));
    if (in.handbrake && abs > 4) { yaw *= 1.35; speed -= sgn(speed) * std::min(abs, 3.5 * dt); }
    heading = normDeg(heading + yaw * dt);
    const double target = clampd(yaw * 0.35 / clampd(grip, 0.25, 2) * clamp01(abs / 12), -45, 45);
    drift += (target - drift) * clamp01(recovery() * clampd(grip, 0.2, 2) * dt);
    if (std::fabs(drift) > 8) speed -= sgn(speed) * std::min(std::fabs(speed), std::fabs(drift) * 0.04 * dt);
    const double t = (heading - drift) * Pi / 180;
    const double dx = std::sin(t) * speed * dt, dz = std::cos(t) * speed * dt;
    x += dx; z += dz; distance += std::hypot(dx, dz); topSpeed = std::max(topSpeed, speed);
}

double Car::impact(double closing) {
    closing = std::fabs(closing);
    if (closing < 1.5) { speed *= 0.9; return 0; }
    const double dmg = closing * 1.4 * (1.25 - s.durability / 133);
    damage = std::min(100.0, damage + dmg); speed *= closing > 12 ? 0.15 : 0.4; drift *= 0.5;
    return dmg;
}

// ================================================================================================= AI
RaceDriverAI::RaceDriverAI(double sk, Rng r) : skill(clamp01(sk)), rng(r) {}

DriveInput RaceDriverAI::think(const Race& race, const Racer& me) {
    const Car& car = me.car;
    const auto& cps = race.def["Checkpoints"].items();
    const int i = me.next;
    const Json& c = cps[static_cast<size_t>(i)];
    const Json* n = static_cast<size_t>(i) + 1 < cps.size() ? &cps[static_cast<size_t>(i) + 1] : (race.def["Laps"].integer() > 1 ? &cps[0] : nullptr);
    const double cx = c["X"].num(), cz = c["Z"].num();
    const double dC = std::hypot(car.x - cx, car.z - cz);
    const double blend = n ? clamp01(1 - dC / (18 + 12 * skill)) * (0.3 + 0.4 * skill) : 0;
    double tx = cx, tz = cz;
    if (n) { tx += ((*n)["X"].num() - cx) * blend * 0.5; tz += ((*n)["Z"].num() - cz) * blend * 0.5; }
    const double desired = std::atan2(tx - car.x, tz - car.z) * 180 / Pi;
    const double err = normDeg(desired - car.heading);
    double steer = clampd(err / (20 + 10 * (1 - skill)), -1, 1);
    for (const Racer& o : race.racers) {
        if (&o == &me) continue;
        const double ox = o.car.x - car.x, oz = o.car.z - car.z, d = std::hypot(ox, oz);
        if (d > 9 || d < 0.01) continue;
        const double bearing = normDeg(std::atan2(ox, oz) * 180 / Pi - car.heading);
        if (std::fabs(bearing) < 25) steer = clampd(steer + (bearing >= 0 ? -0.35 : 0.35), -1, 1);
    }
    double corner = car.s.maxSpeed;
    if (n) {
        const double ih = std::atan2(cx - car.x, cz - car.z) * 180 / Pi, oh = std::atan2((*n)["X"].num() - cx, (*n)["Z"].num() - cz) * 180 / Pi;
        corner = car.s.maxSpeed * clampd(1 - std::fabs(normDeg(oh - ih)) / 120, 0.3, 1);
    }
    if (mistakeFor_ != i) { mistakeFor_ = i; mistake_ = chance(rng, (1 - skill) * 0.35); }
    const double margin = mistake_ ? 0.55 : 0.9 + 0.1 * skill, v = car.speed;
    const double need = v > corner ? (v * v - corner * corner) / (2 * car.s.braking) : 0;
    DriveInput in; in.steer = steer; in.throttle = 0.82 + 0.18 * skill;
    if (dC * margin < need) { in.throttle = 0; in.brake = 1; }
    if (std::fabs(err) > 70 && v > 12) { in.throttle = 0.3; in.handbrake = skill > 0.6; if (!in.handbrake) in.brake = 0.6; }
    return in;
}

// ================================================================================================= race
Race::Race(const Json& d, const Car& playerCar, const Json& vehicleDefs, uint64_t seed, int att)
    : def(d), attempt(att), countdown(d["CountdownSeconds"].num()) {
    racers.reserve(d["Opponents"].size() + 1);
    add("racer.player", "You", "", playerCar, 0);
    Rng rng(seed);
    const auto& opps = def["Opponents"].items();
    for (size_t i = 0; i < opps.size(); ++i) {
        const Json& o = opps[i];
        const Json* vd = nullptr;
        for (const Json& v : vehicleDefs.items()) if (v["Id"].str() == o["VehicleId"].str()) { vd = &v; break; }
        add(o["RacerId"].str(), o["DisplayName"].str(), o["NpcId"].str(), Car(vd ? statsFor(*vd) : CarStats()), i + 1);
        Racer& r = racers.back();
        r.hasAi = true;
        r.ai = RaceDriverAI(o["Skill"].num(), Rng(rng.state ^ (static_cast<uint64_t>(i + 1) * 0x9E3779B97F4A7C15ULL)));
        r.vehicleId = o["VehicleId"].str();
    }
}

void Race::add(const std::string& id, const std::string& name, const std::string& npc, const Car& car, size_t slot) {
    Racer r; r.id = id; r.name = name; r.npc = npc; r.car = car; r.isPlayer = id == "racer.player";
    const Json& g = def["Grid"][slot];
    r.car.x = g["X"].num(); r.car.z = g["Z"].num(); r.car.heading = g["HeadingDeg"].num(); r.car.speed = 0; r.car.drift = 0;
    racers.push_back(r);
}

void Race::step(const DriveInput& input, double dt) {
    events.clear();
    if (over) return;
    if (countdown > 0) {
        countdown -= dt;
        const int sec = static_cast<int>(std::ceil(std::max(0.0, countdown)));
        if (sec != lastSec) { lastSec = sec; events.push_back({ sec > 0 ? "Countdown" : "Go", "", sec }); }
        for (Racer& r : racers) r.car.speed = 0;
        return;
    }
    elapsed += dt;
    const auto& cps = def["Checkpoints"].items();
    for (Racer& r : racers) {
        if (r.done) { DriveInput b; b.brake = r.car.speed > 0.05 ? 1 : 0; r.car.step(b, dt); continue; }   // roll to a stop (BUG-018: a held brake at rest reverses)
        r.car.step(r.isPlayer ? input : r.ai.think(*this, r), dt);
        const Json& c = cps[static_cast<size_t>(r.next)];
        if (std::hypot(r.car.x - c["X"].num(), r.car.z - c["Z"].num()) <= c["Radius"].num()) {
            events.push_back({ "Checkpoint", r.id, r.next });
            ++r.next;
            if (static_cast<size_t>(r.next) >= cps.size()) {
                ++r.lap;
                if (r.lap >= def["Laps"].integer()) { r.done = true; r.time = elapsed; r.place = ++finished; events.push_back({ "Finished", r.id, r.place }); }
                else r.next = 0;
            }
        }
    }
    if (player().done) { finish(); return; }
    if (elapsed >= def["TimeLimitSeconds"].num()) { dnf = true; events.push_back({ "TimeExpired", "", 0 }); finish(); }
}

double Race::progress(const Racer& r) const {
    if (r.done) return 1e9 - r.time;
    const Json& c = def["Checkpoints"][static_cast<size_t>(r.next)];
    return (r.lap * static_cast<double>(def["Checkpoints"].size()) + r.next) * 10000 - std::hypot(r.car.x - c["X"].num(), r.car.z - c["Z"].num());
}

std::vector<const Racer*> Race::standings() const {
    std::vector<const Racer*> out; for (const Racer& r : racers) out.push_back(&r);
    std::stable_sort(out.begin(), out.end(), [this](const Racer* a, const Racer* b) { return progress(*b) < progress(*a); });
    return out;
}

int Race::position(const Racer& r) const {
    const auto s = standings();
    for (size_t i = 0; i < s.size(); ++i) if (s[i] == &r) return static_cast<int>(i) + 1;
    return 0;
}

void Race::finish() {
    over = true; int place = finished;
    for (const Racer* c : standings()) {
        Racer& r = racers[static_cast<size_t>(c - racers.data())];   // standings() points into racers
        if (!r.done && !(r.isPlayer && dnf)) r.place = ++place;
    }
    if (dnf) player().place = static_cast<int>(racers.size());
}

const std::vector<std::string>& racingRanks() {
    static const std::vector<std::string> r = { "Unknown Driver", "Neighborhood Runner", "City Contender", "Street Circuit Elite", "Southern Road Legend" };
    return r;
}

int rankFor(int points) {
    static const int t[] = { 0, 100, 300, 700, 1500 };
    int r = 0; for (int i = 0; i < 5; ++i) if (points >= t[i]) r = i;
    return r;
}

} // namespace ffts
