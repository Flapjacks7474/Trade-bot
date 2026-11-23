// Stand-alone tests for the FFTSCore story/session layer. Mirrors WebPrototype/tests/session.test.mjs and the C#
// CampaignTests so the three implementations agree. Build and run: Unreal/FightForTheSouth/CoreTests/run.sh
#include "FFTSSession.h"
#include <cmath>
#include <cstdio>
#include <fstream>
#include <functional>
#include <sstream>

using namespace ffts;

static int g_pass = 0, g_fail = 0;
static std::string g_current, g_data;
#define CHECK(cond, msg) do { if (!(cond)) { std::printf("    FAIL %s: %s (line %d)\n", g_current.c_str(), std::string(msg).c_str(), __LINE__); throw 1; } } while (0)

static void test(const char* name, const std::function<void()>& fn) {
    g_current = name;
    try { fn(); ++g_pass; std::printf("ok   %s\n", name); } catch (...) { ++g_fail; std::printf("FAIL %s\n", name); }
}

static std::string readFile(const std::string& p) { std::ifstream f(p, std::ios::binary); std::stringstream ss; ss << f.rdbuf(); return ss.str(); }

static const GameData& data() {
    static GameData d; static bool loaded = false;
    if (!loaded) {
        std::vector<std::string> errs;
        d.load([](const std::string& rel) { return readFile(g_data + "/" + rel); }, errs);
        for (auto& e : errs) std::printf("    content error: %s\n", e.c_str());
        loaded = true;
    }
    return d;
}

/** Plays the given options in order; returns the fight the dialogue starts (if any). */
static std::string talk(Game& g, const std::string& id, std::initializer_list<const char*> choices) {
    auto r = g.startDialogue(id);
    CHECK(r != nullptr, "no dialogue " + id);
    std::string fight;
    for (const char* c : choices) {
        DialogueChoice o = r->choose(c);
        CHECK(o.ok, id + ": option " + c + " not available");
        if (!o.fight.empty()) fight = o.fight;
    }
    return fight;
}

static void playChapterOne(Game& g) {
    g.trigger("location.southside.grandma_house");
    talk(g, "dialogue.grandma.welcome", { "respect", "photo", "ok" });
    talk(g, "dialogue.lou.barbershop", { "ask", "more", "sharp" });
    g.trigger("location.southside.corner_store");
    g.trigger("location.southside.tone_studio");
    talk(g, "dialogue.dre.reunion", { "challenge", "go" });
    g.trigger("location.southside.community_gym");
    const Json* rule = g.talkTo("npc.dre");
    CHECK(rule && (*rule)["FightId"].str() == "fighter.dre", "Dre's talk rule should start the spar");
    g.onFight("fighter.player", "Knockout", "fighter.dre", "Sanctioned", "location.southside.community_gym", {});
    g.trigger("location.southside.tone_studio");
    CHECK(talk(g, "dialogue.rell.confrontation", { "fight" }) == "fighter.rell", "Rell starts a fight");
    g.onFight("fighter.player", "Knockout", "fighter.rell", "Street", "location.southside.tone_studio", { "npc.tone" });
    talk(g, "dialogue.tone.studio", { "record", "thanks" });
    g.trigger("location.southside.underground_venue");
    talk(g, "dialogue.reece.venue", { "yes" });
    g.onFight("fighter.player", "Finisher", "fighter.brick", "Underground", "location.southside.underground_venue", {});
    talk(g, "dialogue.nia.invitation", { "yes" });
    talk(g, "dialogue.grandma.invitation", { "tell", "promise" });
}

int main(int argc, char** argv) {
    g_data = argc > 1 ? argv[1] : "../Content/FFTSData";

    test("json writer round-trips through the parser", [] {
        Json j = Json::makeObject().set("s", Json::makeString("a\"b\\c\n\x01" "é")).set("n", Json::makeNumber(-12.5)).set("i", Json::makeNumber(4000000000.0))
                     .set("b", Json::makeBool(true)).set("z", Json()).set("a", Json::makeArray().push(Json::makeNumber(1)).push(Json::makeObject()));
        j.set("n", Json::makeNumber(3));   // replace keeps one key
        std::string err; Json back = Json::parse(j.dump(), &err);
        CHECK(err.empty(), err);
        CHECK(back["s"].str() == "a\"b\\c\n\x01" "é", "string escapes");
        CHECK(back["n"].num() == 3 && back["i"].num() == 4000000000.0 && back.size() == 6, "numbers / replace");
        CHECK(back["b"].boolean() && back["z"].isNull() && back["a"].size() == 2 && back["a"][1].isObject(), "literals / nesting");
        CHECK(back.dump() == j.dump(), "stable output");
    });

    test("story content loads", [] {
        const GameData& d = data();
        CHECK(d.missions.size() >= 7 && d.dialogues.size() > 5 && d.rules.size() > 5 && d.npcs.size() >= 10, "content counts");
        CHECK(d.layout["Roads"].size() > 0 && d.layout["Locations"].size() > 0, "layout");
    });

    test("bank: idempotent posts, pay falls back to checking, formatting", [] {
        Bank b(4000);
        CHECK(b.post("k", "cash", 100, "x") == PostResult::Posted && b.post("k", "cash", 100, "x") == PostResult::Duplicate, "duplicate key");
        CHECK(b.post("z", "cash", 0, "x") == PostResult::InvalidAmount, "zero");
        CHECK(b.post("m", "checking", 5000, "move", "cash") == PostResult::InsufficientFunds, "overdraw");
        b.post("dep", "checking", 10000, "deposit");
        CHECK(b.pay("buy", 6000, "thing") == PostResult::Posted && b.wasPosted("buy.checking") && b.balance("checking") == 4000, "checking fallback");
        CHECK(b.pay("buy", 1, "again") == PostResult::Duplicate, "pay idempotent");
        CHECK(Bank::fmt(123456789) == "$1,234,567.89" && Bank::fmt(-500) == "-$5" && Bank::fmt(0) == "$0", Bank::fmt(123456789));
    });

    test("relationships: temper scales resentment, fear needs courage, attitude from memories", [] {
        Social s;
        s.personality["npc.hot"] = { { "Temper", 90 }, { "Patience", 20 }, { "Courage", 30 } };
        s.modify("npc.hot", { { "Resentment", 10 }, { "Fear", 10 } });
        CHECK(s.get("npc.hot").at("Resentment") == 17 && s.get("npc.hot").at("Fear") == 11, "scaled deltas");
        CHECK(s.attitude("npc.calm") == "Neutral", "default neutral");
        s.record({ "e1", "player.betrayed", "player", "npc.calm", "loc", { "npc.calm" } });
        s.record({ "e1", "player.betrayed", "player", "npc.calm", "loc", { "npc.calm" } });   // recorded once
        CHECK(s.memories["npc.calm"].size() == 1 && s.knows("npc.calm", "e1"), "memory once");
        CHECK(s.attitude("npc.calm") == "Hostile", "betrayal turns hostile, got " + s.attitude("npc.calm"));
        s.modify("npc.scared", { { "Fear", 50 } });   // x0.9 at average courage = 45 >= 40
        CHECK(s.attitude("npc.scared") == "Intimidated", "fear");
    });

    test("Chairman reveal flag is refused before Chapter 7", [] {
        Game g(data());
        CHECK(!g.story.set(RevealFlag) && !g.story.has(RevealFlag), "guarded in chapter 1");
        g.story.chapter = 7;
        CHECK(!g.story.set(RevealFlag), "still guarded until the Chapter 7 mission is reached");
    });

    test("full Chapter 1 reaches Chapter 2 with correct money", [] {
        Game g(data());
        CHECK(g.missions->status("mission.ch1.home_again") == "Active", "first mission active at start");
        playChapterOne(g);
        CHECK(g.missions->status("mission.ch1.the_invitation") == "Completed", "last mission " + g.missions->status("mission.ch1.the_invitation"));
        CHECK(g.story.chapter == 2, "chapter " + std::to_string(g.story.chapter));
        CHECK(g.bank.total() == 4000 + 20000 + 10000 + 50000, "money " + std::to_string(g.bank.total()));
        CHECK(!g.story.has(RevealFlag), "no reveal");
        CHECK(g.rep.face["Respect"] > 0 && g.social.get("npc.rell").at("Rivalry") > 0, "fights left a mark");
        CHECK(!g.takeToasts().empty(), "toasts");
    });

    test("rewards are paid once even if triggers repeat", [] {
        Game g(data());
        playChapterOne(g);
        const Cents money = g.bank.total();
        g.trigger("location.southside.grandma_house");
        g.onFight("fighter.player", "Knockout", "fighter.brick", "Underground", "location.southside.underground_venue", {});
        CHECK(g.bank.total() == money, "paid twice");
    });

    test("save round trip mid-chapter restores everything", [] {
        Game g(data());
        g.trigger("location.southside.grandma_house");
        talk(g, "dialogue.grandma.welcome", { "respect", "photo", "ok" });
        talk(g, "dialogue.lou.barbershop", { "ask", "more", "sharp" });
        g.minutes += 95;
        g.tick(0.1, 0, 0, false);
        const std::string text = g.capture(12, -3).dump();
        std::string err; Json save = Json::parse(text, &err);
        CHECK(err.empty(), err);
        Game h(data());
        CHECK(h.restore(save), "restore accepted");
        CHECK(h.capture(12, -3).dump() == text, "capture after restore is identical");
        CHECK(h.bank.total() == g.bank.total() && h.story.flags == g.story.flags && h.contacts == g.contacts, "state");
        CHECK(h.missions->tracked == g.missions->tracked && h.missions->status("mission.ch1.home_again") == g.missions->status("mission.ch1.home_again"), "missions");
        CHECK(h.savedX == 12 && h.savedZ == -3 && h.clockText() == g.clockText(), "position and clock");
        // finishing the chapter from the loaded game works and pays the same total
        g.trigger("location.southside.corner_store"); h.trigger("location.southside.corner_store");
        CHECK(h.bank.total() == g.bank.total(), "same progress after load");
        Json bad = Json::makeObject().set("v", Json::makeNumber(99));
        CHECK(!h.restore(bad), "wrong version refused");
    });

    test("NPCs follow schedules and travel along roads", [] {
        Game g(data());
        WorldNpc* lou = g.world->npc("npc.lou");
        CHECK(lou && lou->loc == "location.southside.apartments", "Lou starts at home");
        g.minutes += 60; g.tick(0.1, 0, 0, false);
        CHECK(lou->status == "Traveling", "Lou leaves at 9: " + lou->status);
        for (int i = 0; i < 400 && lou->status == "Traveling"; ++i) g.tick(1, lou->pos.x, lou->pos.z, false);
        CHECK(lou->loc == "location.southside.barbershop", "Lou reaches the barbershop: " + lou->loc);
    });

    test("sleep goes to the next 08:00 and the clock reads correctly", [] {
        Game g(data());
        CHECK(g.clockText() == "Mon 08:00" && g.segment() == "Morning", g.clockText());
        g.sleepUntilMorning();
        CHECK(g.clockText() == "Tue 08:00", g.clockText());
        g.minutes += 14 * 60; CHECK(g.segment() == "Night", g.segment());
    });

    test("driving model matches the reference trace (JS / C#)", [] {
        // Same inputs as the JS fingerprint: Kudzu-class car with Engine Stage 1, Arcade preset, steer, handbrake, rough surface.
        const GameData& d = data();
        Car c(statsFor(d.vehicles["Vehicles"][1], { "upgrade.engine_stage1" }, d.vehicles["Upgrades"]), "Arcade");
        const double expect[6][5] = { { 0, 10.239121268, 11.916965766, 0, 0 }, { 0, 39.003342707, 22.216002811, 0, 0 },
                                       { 20.881465416, 73.753260621, 29.932293851, 79.433317380, 11.321884225 },
                                       { 70.611329691, 61.971354658, 35.495931358, 154.249685119, 15.218598051 },
                                       { 75.559061541, 11.855050883, 36.692028758, -120.451908978, 15.027704123 },
                                       { 15.882853485, 2.501528432, 40.338057075, -50.385646720, 14.364583052 } };
        for (int i = 0; i < 600; ++i) {
            DriveInput in; in.throttle = 1; in.steer = i > 200 ? 0.6 : 0; in.handbrake = i > 400 && i < 450; in.surface = i > 300 ? 0.7 : 1;
            c.step(in, 1.0 / 60);
            if (i % 100 == 99) {
                const double* e = expect[i / 100];
                const double got[5] = { c.x, c.z, c.speed, c.heading, c.drift };
                for (int k = 0; k < 5; ++k) CHECK(std::fabs(got[k] - e[k]) < 1e-6, "step " + std::to_string(i) + " value " + std::to_string(k) + " = " + std::to_string(got[k]));
            }
        }
        CHECK(std::fabs(c.impact(10) - 13.289473684) < 1e-6 && c.speed < 17, "impact damage and speed loss");
    });

    test("garage: one starter slot, repair, upgrade, tow (same results as JS)", [] {
        Game g(data());
        g.bank.post("t", "cash", 500000, "test");
        CHECK(g.buyCar("vehicle.magnolia_cruiser", "garage.grandma_driveway", "x") == "Not sold here", "driveway sells nothing");
        CHECK(g.buyCar("vehicle.magnolia_cruiser", "garage.southside_motors", "a") == "Ok", "buy");
        CHECK(g.buyCar("vehicle.kudzu_rs", "garage.southside_motors", "b") == "No garage space", "starter driveway holds one car");
        OwnedCar& c = g.garage.cars[0];
        CHECK(c.garage == "garage.grandma_driveway" && c.state == "Stored", "parked at Grandma's");
        c.damage = 37.5;
        CHECK(g.repairCost(c) == 13750 && g.repair(c) == "Ok" && g.repair(c) == "Nothing to fix", "repair");
        CHECK(g.upgrade(c, "upgrade.engine_stage1") == "Ok" && g.upgrade(c, "upgrade.engine_stage1") == "Not available", "upgrade once");
        CHECK(g.tow(c) == "It is not out", "can't tow a stored car");
        OwnedCar* out = g.retrieve(c.id);
        CHECK(out && out->state == "Out" && out->x == -60 && out->z == 22, "spawns at the driveway");
        CHECK(g.tow(c) == "Ok" && c.state == "Stored" && g.garage.active.empty(), "tow");
        CHECK(g.bank.total() == 310250, "money " + std::to_string(g.bank.total()));
    });

    test("buy a car, race, rewards once, save round trip", [] {
        Game g(data());
        g.bank.post("test", "cash", 200000, "test");
        CHECK(g.buyCar("vehicle.magnolia_cruiser", "garage.southside_motors", "k1") == "Ok", "buy");
        CHECK(g.buyCar("vehicle.magnolia_cruiser", "garage.southside_motors", "k1") == "Already bought", "idempotent");
        OwnedCar* c = g.retrieve(g.garage.cars[0].id);
        std::string err;
        auto race = g.beginRace("race.southside.pecan_sprint", g.makeCar(*c), err);
        CHECK(race != nullptr, err);
        for (int i = 0; i < 200; ++i) race->step(DriveInput(), 1.0 / 60);
        for (const Json& cp : race->def["Checkpoints"].items()) {
            race->player().car.x = cp["X"].num(); race->player().car.z = cp["Z"].num(); race->player().car.speed = 0;
            race->step(DriveInput(), 1.0 / 60);
        }
        const RaceOutcome o = g.resolveRace(*race);
        CHECK(o.place == 1 && o.purse == 30000 && o.bonus == 25000 && o.points == 60, "first place pays purse + bonus");
        const Cents money = g.bank.total();
        CHECK(g.resolveRace(*race).already && g.bank.total() == money, "paid once");
        CHECK(g.missions->status("mission.ch1.home_again") == "Active", "race does not disturb the story");
        Game h(data());
        std::string perr;
        CHECK(h.restore(Json::parse(g.capture(1, 2).dump(), &perr)) && perr.empty(), "restore");
        CHECK(h.bank.total() == money && h.racing.points == 60 && h.garage.cars.size() == 1 && h.racing.wins["race.southside.pecan_sprint"] == 1, "saved garage + racing");
        CHECK(h.capture(1, 2).dump() == g.capture(1, 2).dump(), "byte-identical");
        std::string err2;
        Car wrecked = g.makeCar(g.garage.cars[0]); wrecked.damage = 100;
        CHECK(!g.beginRace("race.southside.pecan_sprint", wrecked, err2) && err2 == "Your car is wrecked", "wrecked car refused");
    });

    test("AI racers finish the sprint, then stop past the line (BUG-018)", [] {
        const GameData& d = data();
        Game g(d); g.bank.post("t", "cash", 100000, "test");
        std::string err;
        auto race = g.beginRace("race.southside.pecan_sprint", Car(statsFor(d.vehicles["Vehicles"][0])), err);
        CHECK(race != nullptr, err);
        for (int i = 0; i < 60 * 140; ++i) race->step(DriveInput(), 1.0 / 60);
        for (const Racer& r : race->racers) {
            if (r.isPlayer) continue;
            CHECK(r.done, r.name + " did not finish");
            CHECK(std::fabs(r.car.speed) < 0.01, r.name + " still moving after the finish: " + std::to_string(r.car.speed));
        }
        CHECK(race->racers[1].place == 1 && std::fabs(race->racers[1].time - 19.35) < 1e-6, "Rell wins in 19.35 s like the reference");
    });

    std::printf("\n%d passed, %d failed\n", g_pass, g_fail);
    return g_fail ? 1 : 0;
}
