// FIGHT FOR THE SOUTH - FFTSCore
// Driving model, race AI and races. Port of WebPrototype/src/sim/vehicles.js (itself FFTS.Vehicles / FFTS.Racing).
// Units: metres, seconds, degrees (0 = +Z, clockwise toward +X). Doubles throughout so results match the reference.
#pragma once
#include "FFTSCombat.h"   // Rng
#include "FFTSJson.h"
#include <string>
#include <vector>

#ifdef _MSC_VER
#pragma warning(push)
#pragma warning(disable : 4251 4275)
#endif

namespace ffts {

FFTSCORE_API double normDeg(double d);   // (-180, 180]

struct FFTSCORE_API CarStats { double maxSpeed = 0, accel = 0, braking = 0, steer = 0, grip = 0, traction = 0, durability = 0, nitrous = 0; };

/** Base stats of a vehicle definition plus the bonuses of the installed upgrades (unknown ids are ignored). */
FFTSCORE_API CarStats statsFor(const Json& vehicleDef, const std::vector<std::string>& upgrades = {}, const Json& upgradeDefs = Json());

struct FFTSCORE_API DriveInput { double throttle = 0, brake = 0, steer = 0, surface = 0; bool handbrake = false, nitrous = false; };

class FFTSCORE_API Car {
public:
    explicit Car(const CarStats& stats = CarStats(), const std::string& preset = "Street", double damage = 0);
    void step(const DriveInput& in, double dt);
    /** Collision: returns the damage taken. Bumps under 1.5 m/s only scrub speed. */
    double impact(double closingSpeed);
    bool wrecked() const { return damage >= 100; }
    double kph() const { return speed * 3.6; }
    double maxSpeed() const;

    CarStats s;
    std::string preset;     // Arcade, Street, Expert
    double damage = 0, x = 0, z = 0, heading = 0, speed = 0, drift = 0, nos = 0, distance = 0, topSpeed = 0;
    bool nosActive = false;
private:
    double gripMul() const { return preset == "Arcade" ? 1.25 : preset == "Expert" ? 0.9 : 1; }
    double steerMul() const { return preset == "Arcade" ? 1.2 : 1; }
    double brakeMul() const { return preset == "Arcade" ? 1.2 : 1; }
    double recovery() const { return preset == "Arcade" ? 8 : preset == "Expert" ? 3.5 : 5; }
    double accelFactor() const { return damage >= 90 ? 0.5 : damage >= 60 ? 0.75 : 1; }
};

class Race;
struct Racer;

class FFTSCORE_API RaceDriverAI {
public:
    RaceDriverAI(double skill = 0.5, Rng rng = Rng(1));
    DriveInput think(const Race& race, const Racer& me);
    double skill;
    Rng rng;
private:
    int mistakeFor_ = -1;
    bool mistake_ = false;
};

struct FFTSCORE_API Racer {
    std::string id, name, npc, vehicleId;
    Car car;
    int next = 0, lap = 0, place = 0, impacts = 0;
    bool done = false, isPlayer = false, hasAi = false;
    double time = 0;
    RaceDriverAI ai;
};

struct FFTSCORE_API RaceEvent { std::string type, racer; int value = 0; };   // Countdown, Go, Checkpoint, Finished, TimeExpired

class FFTSCORE_API Race {
public:
    Race(const Json& def, const Car& playerCar, const Json& vehicleDefs, uint64_t seed, int attempt);
    void step(const DriveInput& playerInput, double dt);
    double progress(const Racer& r) const;
    std::vector<const Racer*> standings() const;
    int position(const Racer& r) const;
    Racer& player() { return racers[0]; }
    const Racer& player() const { return racers[0]; }

    const Json& def;
    int attempt;
    double elapsed = 0, countdown;
    bool over = false, dnf = false;
    int finished = 0, lastSec = -1;
    std::vector<RaceEvent> events;
    std::vector<Racer> racers;
private:
    void add(const std::string& id, const std::string& name, const std::string& npc, const Car& car, size_t slot);
    void finish();
};

FFTSCORE_API const std::vector<std::string>& racingRanks();   // Unknown Driver .. Southern Road Legend
FFTSCORE_API int rankFor(int points);                        // 0, 100, 300, 700, 1500

} // namespace ffts

#ifdef _MSC_VER
#pragma warning(pop)
#endif
