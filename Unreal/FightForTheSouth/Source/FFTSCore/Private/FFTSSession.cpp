#include "FFTSSession.h"
#include <algorithm>
#include <cstdio>

namespace ffts {

namespace {
bool contains(const Json& arr, const std::string& v) { for (const Json& x : arr.items()) if (x.str() == v) return true; return false; }
StatMap stats(const Json& o) { StatMap m; for (const auto& kv : o.members()) m[kv.first] = kv.second.integer(); return m; }
void split(const std::string& s, char c, std::string& a, std::string& b) {
    const size_t i = s.find(c); a = s.substr(0, i); b = i == std::string::npos ? std::string() : s.substr(i + 1);
}
}

// ================================================================================================= garage / racing saves
namespace {
Json strArr(const std::vector<std::string>& v) { Json a = Json::makeArray(); for (const auto& x : v) a.push(Json::makeString(x)); return a; }
std::vector<std::string> strVec(const Json& a) { std::vector<std::string> v; for (const Json& x : a.items()) v.push_back(x.str()); return v; }
template <class T> Json numMap(const std::map<std::string, T>& m) { Json o = Json::makeObject(); for (const auto& kv : m) o.set(kv.first, Json::makeNumber(static_cast<double>(kv.second))); return o; }

Json captureGarage(const GarageState& g) {
    Json cars = Json::makeArray();
    for (const OwnedCar& c : g.cars)
        cars.push(Json::makeObject().set("id", Json::makeString(c.id)).set("def", Json::makeString(c.def)).set("garage", Json::makeString(c.garage))
                  .set("state", Json::makeString(c.state)).set("color", Json::makeString(c.color)).set("damage", Json::makeNumber(c.damage))
                  .set("km", Json::makeNumber(c.km)).set("x", Json::makeNumber(c.x)).set("z", Json::makeNumber(c.z)).set("heading", Json::makeNumber(c.heading))
                  .set("repairs", Json::makeNumber(c.repairs)).set("upgrades", strArr(c.upgrades)));
    return Json::makeObject().set("cars", cars).set("active", Json::makeString(g.active)).set("preset", Json::makeString(g.preset))
        .set("next", Json::makeNumber(g.next)).set("slots", numMap(g.slots));
}

GarageState restoreGarage(const Json& s) {
    GarageState g;
    for (const Json& j : s["cars"].items()) {
        OwnedCar c; c.id = j["id"].str(); c.def = j["def"].str(); c.garage = j["garage"].str(); c.state = j["state"].strOr("Stored");
        c.color = j["color"].strOr("#9b2226"); c.damage = j["damage"].num(); c.km = j["km"].num(); c.x = j["x"].num(); c.z = j["z"].num();
        c.heading = j["heading"].num(); c.repairs = j["repairs"].integer(); c.upgrades = strVec(j["upgrades"]);
        g.cars.push_back(c);
    }
    g.active = s["active"].str(); g.preset = s["preset"].strOr("Street"); g.next = s["next"].integer(1);
    for (const auto& kv : s["slots"].members()) g.slots[kv.first] = kv.second.integer();
    return g;
}

Json captureRacing(const RacingState& r) {
    return Json::makeObject().set("points", Json::makeNumber(r.points)).set("attempts", numMap(r.attempts)).set("wins", numMap(r.wins))
        .set("best", numMap(r.best)).set("resolved", strArr(r.resolved));
}

RacingState restoreRacing(const Json& s) {
    RacingState r; r.points = s["points"].integer();
    for (const auto& kv : s["attempts"].members()) r.attempts[kv.first] = kv.second.integer();
    for (const auto& kv : s["wins"].members()) r.wins[kv.first] = kv.second.integer();
    for (const auto& kv : s["best"].members()) r.best[kv.first] = kv.second.num();
    r.resolved = strVec(s["resolved"]);
    return r;
}
}

// ================================================================================================= data
bool GameData::load(const std::function<std::string(const std::string&)>& read, std::vector<std::string>& errors) {
    struct Src { const char* path; const char* member; Json* out; };
    const Src srcs[] = { { "Missions/chapter1.json", "Missions", &missions }, { "Dialogue/chapter1_dialogue.json", "Dialogues", &dialogues },
                         { "Dialogue/npc_conversations.json", "Rules", &rules }, { "Characters/npc_profiles.json", "Npcs", &npcs },
                         { "World/southside_layout.json", nullptr, &layout }, { "Vehicles/vehicles.json", nullptr, &vehicles },
                         { "Racing/races.json", "Races", &races } };
    const size_t before = errors.size();
    for (const Src& s : srcs) {
        const std::string text = read(s.path);
        if (text.empty()) { errors.push_back(std::string(s.path) + ": missing"); continue; }
        std::string err; Json root = Json::parse(text, &err);
        if (!err.empty()) { errors.push_back(std::string(s.path) + ": " + err); continue; }
        *s.out = s.member ? root[s.member] : root;
        if (s.member ? !s.out->isArray() : !s.out->isObject()) errors.push_back(std::string(s.path) + ": unexpected shape");
    }
    return errors.size() == before;
}

// ================================================================================================= dialogue
DialogueRunner::DialogueRunner(const Json& def, Game& game) : def_(def), game_(game) { current_ = node(def_["StartNode"].str()); }

const Json* DialogueRunner::node(const std::string& id) const {
    for (const Json& n : def_["Nodes"].items()) if (n["Id"].str() == id) return &n;
    return nullptr;
}
const std::string& DialogueRunner::id() const { return def_["Id"].str(); }
const std::string& DialogueRunner::speaker() const { return current_ ? (*current_)["Speaker"].str() : def_["NoSpeaker"].str(); }

bool DialogueRunner::matches(const Json& c) const {
    if (c.isNull()) return true;
    for (const Json& f : c["RequireFlags"].items()) if (!game_.story.has(f.str())) return false;
    for (const Json& f : c["ForbidFlags"].items()) if (game_.story.has(f.str())) return false;
    const std::string npc = def_["NpcId"].str();
    const StatMap r = game_.social.get(npc);
    if (c["MinTrust"].isNumber() && r.at("Trust") < c["MinTrust"].integer()) return false;
    if (c["MinRespect"].isNumber() && r.at("Respect") < c["MinRespect"].integer()) return false;
    if (!c["MinAttitude"].str().empty()) {
        const auto& a = Social::attitudes();
        const auto have = std::find(a.begin(), a.end(), game_.social.attitude(npc)) - a.begin();
        const auto need = std::find(a.begin(), a.end(), c["MinAttitude"].str()) - a.begin();
        if (have < need) return false;
    }
    if (c["Segments"].size() && !contains(c["Segments"], game_.segment())) return false;
    return true;
}

std::string DialogueRunner::line() const {
    if (!current_) return std::string();
    for (const Json& v : (*current_)["Variants"].items()) if (matches(v["When"])) return v["Text"].str();
    return (*current_)["Text"].str();
}

std::vector<const Json*> DialogueRunner::options() const {
    std::vector<const Json*> out;
    if (current_) for (const Json& o : (*current_)["Options"].items()) if (matches(o["When"])) out.push_back(&o);
    return out;
}

DialogueChoice DialogueRunner::choose(const std::string& optionId) {
    DialogueChoice out;
    const Json* o = nullptr;
    for (const Json* x : options()) if ((*x)["Id"].str() == optionId) { o = x; break; }
    if (!o) return out;
    out.ok = true;
    const auto& effects = (*o)["Effects"].items();
    for (size_t i = 0; i < effects.size(); ++i) game_.applyEffect("dialogue." + id() + "." + optionId + "." + std::to_string(i), effects[i]);
    if (!(*o)["MissionBranch"].str().empty()) { std::string m, b; split((*o)["MissionBranch"].str(), ':', m, b); game_.missions->choose(m, b); }
    if (!(*o)["Trigger"].str().empty()) game_.trigger((*o)["Trigger"].str());
    out.fight = (*o)["StartFight"].str();
    const std::string next = (*o)["Next"].str();
    current_ = next.empty() ? nullptr : node(next);
    if (!current_) { out.ended = true; if (!def_["EndTrigger"].str().empty()) game_.trigger(def_["EndTrigger"].str()); }
    return out;
}

// ================================================================================================= session
Game::Game(const GameData& data) : data_(data) {
    missions = std::make_unique<Missions>(data_.missions, story, [this](const std::string& k, const Json& r) { grant(k, r); });
    for (const Json& d : data_.dialogues.items()) dialogues_[d["Id"].str()] = &d;
    for (const Json& p : data_.npcs.items()) social.personality[p["NpcId"].str()] = stats(p["Personality"]);
    world = std::make_unique<LivingWorld>(data_.npcs, data_.layout, [this](const Json& e) { return pinMet(e); });
    world->init(day(), hour());
    lastHour_ = hour();
    missions->pump();
}

std::string Game::segment() const {
    const int h = hour();
    if (h >= 6 && h < 12) return "Morning";
    if (h >= 12 && h < 17) return "Afternoon";
    if (h >= 17 && h < 21) return "Evening";
    if (h >= 21 || h < 2) return "Night";
    return "LateNight";
}

std::string Game::clockText() const {
    static const char* days[] = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
    char b[32]; std::snprintf(b, sizeof b, "%s %02d:%02d", days[day() % 7], hour(), minute());
    return b;
}

bool Game::pinMet(const Json& e) const {
    if (!e["MissionActive"].str().empty() && missions->status(e["MissionActive"].str()) != "Active") return false;
    for (const Json& o : e["ObjectivesDone"].items()) if (!missions->objectiveDone(o.str())) return false;
    for (const Json& o : e["ObjectivesNotDone"].items()) if (missions->objectiveDone(o.str())) return false;
    for (const Json& f : e["RequireFlags"].items()) if (!story.has(f.str())) return false;
    return true;
}

void Game::tick(double sec, double px, double pz, bool clockRunning) {
    if (clockRunning) {
        clockAcc += sec;
        const long long m = static_cast<long long>(clockAcc);
        if (m > 0) { clockAcc -= static_cast<double>(m); minutes += m; }
    }
    if (hour() != lastHour_ || dirty_) { lastHour_ = hour(); dirty_ = false; world->plan(day(), hour()); }
    world->step(sec, px, pz);
}

void Game::sleepUntilMorning() {
    long long m = (24 * 60 - minutes % 1440 + 8 * 60) % 1440;
    if (m == 0) m = 1440;
    minutes += m;
}

void Game::trigger(const std::string& t) {
    if (t.empty()) return;
    const size_t before = missions->log.size();
    missions->report(t);
    for (size_t i = before; i < missions->log.size(); ++i) {
        const MissionLogEntry& e = missions->log[i];
        if (e.type == "completed") toasts.push_back("Mission complete: " + e.text);
        else if (e.type == "objective") toasts.push_back("Done: " + e.text);
        else if (e.type == "failed") toasts.push_back("Mission failed: " + e.text + " - try again");
    }
    dirty_ = true;
}

void Game::grant(const std::string& key, const Json& r) {
    const std::string& type = r["Type"].str();
    const std::string memo = r["Memo"].str();
    if (type == "Money") {
        const Cents amount = static_cast<Cents>(r["AmountCents"].num());
        if (amount > 0) { if (bank.post(key, "cash", amount, memo) == PostResult::Posted) toasts.push_back("+" + Bank::fmt(amount) + (memo.empty() ? "" : " - " + memo)); }
        else if (amount < 0 && bank.pay(key, -amount, memo) == PostResult::Posted) toasts.push_back("-" + Bank::fmt(-amount) + (memo.empty() ? "" : " - " + memo));
    } else if (type == "Reputation") {
        RepChange ch; ch.face = stats(r["FaceCard"]); ch.image = stats(r["PublicImage"]); rep.apply(ch);
    } else if (type == "Relationship") {
        social.modify(r["Target"].str(), stats(r["Relationship"]));
    } else if (type == "Flag") {
        story.set(r["Target"].str(), r["Value"].isNumber() ? r["Value"].integer() : 1);
        missions->refresh();
    } else if (type == "Contact") {
        const std::string& who = r["Target"].str();
        if (std::find(contacts.begin(), contacts.end(), who) == contacts.end()) { contacts.push_back(who); toasts.push_back("New contact: " + npcName(who)); }
    } else if (type == "Item") {
        const int n = r["Value"].integer(); inventory[r["Target"].str()] += n ? n : 1;
    }
}

void Game::applyEffect(const std::string& key, const Json& e) {
    if (missions->granted.count(key)) return;
    missions->granted.insert(key);
    grant(key, e);
}

std::string Game::npcName(const std::string& id) const {
    for (const Json& n : data_.npcs.items()) if (n["NpcId"].str() == id) return n["DisplayName"].str();
    return id.rfind("npc.", 0) == 0 ? id.substr(4) : id;
}

std::unique_ptr<DialogueRunner> Game::startDialogue(const std::string& id) {
    auto it = dialogues_.find(id);
    return it == dialogues_.end() ? nullptr : std::make_unique<DialogueRunner>(*it->second, *this);
}

const Json* Game::talkTo(const std::string& npcId) {
    for (const Json& r : data_.rules.items()) {
        if (r["NpcId"].str() != npcId) continue;
        if (!r["MissionActive"].str().empty() && missions->status(r["MissionActive"].str()) != "Active") continue;
        bool skip = false;
        for (const Json& o : r["ObjectivesDone"].items()) if (!missions->objectiveDone(o.str())) skip = true;
        for (const Json& o : r["ObjectivesNotDone"].items()) if (missions->objectiveDone(o.str())) skip = true;
        if (skip) continue;
        if (!r["Branch"].str().empty()) {
            std::string m, b; split(r["Branch"].str(), ':', m, b);
            const MissionProgress* p = missions->progress(m);
            if (!p || p->branch != b) continue;
        }
        for (const Json& f : r["RequireFlags"].items()) if (!story.has(f.str())) skip = true;
        for (const Json& f : r["ForbidFlags"].items()) if (story.has(f.str())) skip = true;
        if (skip) continue;
        if (r["Segments"].size() && !contains(r["Segments"], segment())) continue;
        if (!r["Activity"].str().empty()) {
            const WorldNpc* n = world->npc(npcId);
            if (!n || n->activity != r["Activity"].str() || n->status == "Traveling") continue;
        }
        return &r;
    }
    return nullptr;
}

bool Game::onFight(const std::string& winnerId, const std::string& method, const std::string& opponentId, const std::string& venue,
                   const std::string& locationId, const std::vector<std::string>& witnesses) {
    const bool won = !winnerId.empty() && winnerId != opponentId;
    const std::string key = "fight." + std::to_string(++fightCount);
    rep.apply(fightReputation(venue, won, method));
    std::string npc = opponentId;
    const size_t f = npc.find("fighter.");
    if (f != std::string::npos) npc.erase(f, 8);
    npc = "npc." + npc;
    social.modify(npc, won ? StatMap{ { "Respect", 8 }, { "Resentment", method == "Finisher" ? 15 : 8 }, { "Rivalry", 10 }, { "Fear", 5 } }
                           : StatMap{ { "Respect", -3 }, { "Rivalry", 4 } });
    SocialEvent e;
    e.id = "event." + key; e.type = won ? "player.won_fight" : "player.lost_fight";
    e.actor = won ? "player" : npc; e.target = won ? npc : "player"; e.location = locationId;
    e.witnesses.push_back(npc); e.witnesses.insert(e.witnesses.end(), witnesses.begin(), witnesses.end());
    social.record(e);
    trigger((won ? "fight.won." : "fight.lost.") + opponentId);
    return won;
}

Json Game::capture(double px, double pz) const {
    Json flags = Json::makeObject(); for (const auto& kv : story.flags) flags.set(kv.first, Json::makeNumber(kv.second));
    Json c = Json::makeArray(); for (const auto& x : contacts) c.push(Json::makeString(x));
    Json inv = Json::makeObject(); for (const auto& kv : inventory) inv.set(kv.first, Json::makeNumber(kv.second));
    return Json::makeObject()
        .set("v", Json::makeNumber(SaveVersion)).set("format", Json::makeString("ffts-cpp"))
        .set("minutes", Json::makeNumber(static_cast<double>(minutes)))
        .set("bank", bank.capture()).set("rep", rep.capture()).set("social", social.capture())
        .set("story", Json::makeObject().set("chapter", Json::makeNumber(story.chapter)).set("flags", flags))
        .set("missions", missions->capture())
        .set("player", Json::makeObject().set("contacts", c).set("inventory", inv))
        .set("fightCount", Json::makeNumber(fightCount))
        .set("garage", captureGarage(garage)).set("racing", captureRacing(racing))
        .set("world", world->capture())
        .set("pos", Json::makeObject().set("x", Json::makeNumber(px)).set("z", Json::makeNumber(pz)));
}

bool Game::restore(const Json& s) {
    if (!s.isObject() || s["v"].integer() != SaveVersion || s["format"].str() != "ffts-cpp") return false;
    minutes = static_cast<long long>(s["minutes"].num(8 * 60));
    bank.restore(s["bank"]); rep.restore(s["rep"]); social.restore(s["social"]);
    story.chapter = s["story"]["chapter"].integer(1);
    story.flags.clear(); for (const auto& kv : s["story"]["flags"].members()) story.flags[kv.first] = kv.second.integer();
    missions->restore(s["missions"]);
    contacts.clear(); for (const Json& x : s["player"]["contacts"].items()) contacts.push_back(x.str());
    inventory.clear(); for (const auto& kv : s["player"]["inventory"].members()) inventory[kv.first] = kv.second.integer();
    fightCount = s["fightCount"].integer();
    garage = restoreGarage(s["garage"]);
    racing = restoreRacing(s["racing"]);
    world->restore(s["world"]);
    savedX = s["pos"]["x"].num(); savedZ = s["pos"]["z"].num();
    lastHour_ = -1;
    return true;
}

// ================================================================================================= garage
const Json* Game::vehicleDef(const std::string& id) const { for (const Json& v : data_.vehicles["Vehicles"].items()) if (v["Id"].str() == id) return &v; return nullptr; }
const Json* Game::garageDef(const std::string& id) const { for (const Json& g : data_.vehicles["Garages"].items()) if (g["Id"].str() == id) return &g; return nullptr; }
bool Game::ownsGarage(const std::string& id) const { const Json* g = garageDef(id); return g && (*g)["StarterOwned"].boolean(); }

int Game::capacity(const std::string& id) const {
    const Json* g = garageDef(id); if (!g || !ownsGarage(id)) return 0;
    auto extra = garage.slots.find(id);
    return std::min((*g)["MaxCapacity"].integer(), (*g)["BaseCapacity"].integer() + (extra == garage.slots.end() ? 0 : extra->second));
}

int Game::assigned(const std::string& id) const { int n = 0; for (const OwnedCar& c : garage.cars) if (c.garage == id) ++n; return n; }
OwnedCar* Game::car(const std::string& id) { for (OwnedCar& c : garage.cars) if (c.id == id) return &c; return nullptr; }
const OwnedCar* Game::car(const std::string& id) const { for (const OwnedCar& c : garage.cars) if (c.id == id) return &c; return nullptr; }

std::string Game::buyCar(const std::string& defId, const std::string& garageId, const std::string& key) {
    const Json* d = vehicleDef(defId); const Json* g = garageDef(garageId);
    if (!d || !g || !contains((*g)["ForSale"], defId)) return "Not sold here";
    if (bank.wasPosted("vehicle.buy." + key + ".cash") || bank.wasPosted("vehicle.buy." + key + ".checking")) return "Already bought";
    const Json* home = nullptr;
    for (const Json& x : data_.vehicles["Garages"].items()) if (ownsGarage(x["Id"].str()) && assigned(x["Id"].str()) < capacity(x["Id"].str())) { home = &x; break; }
    if (!home) return "No garage space";
    if (bank.pay("vehicle.buy." + key, static_cast<Cents>((*d)["BaseValueCents"].num()), "Bought " + (*d)["DisplayName"].str()) != PostResult::Posted) return "Not enough money";
    OwnedCar c; c.id = "veh." + std::to_string(garage.next++); c.def = defId; c.garage = (*home)["Id"].str();
    garage.cars.push_back(c);
    toasts.push_back("Bought the " + (*d)["DisplayName"].str() + ". It's parked at " + (*home)["DisplayName"].str() + ".");
    return "Ok";
}

OwnedCar* Game::retrieve(const std::string& carId) {
    OwnedCar* c = car(carId); if (!c || c->state != "Stored") return nullptr;
    const Json* g = garageDef(c->garage); if (!g) return nullptr;
    c->state = "Out"; c->x = (*g)["SpawnX"].num(); c->z = (*g)["SpawnZ"].num(); c->heading = (*g)["SpawnHeadingDeg"].num();
    garage.active = carId;
    return c;
}

Car Game::makeCar(const OwnedCar& c) const {
    const Json* d = vehicleDef(c.def);
    Car out(d ? statsFor(*d, c.upgrades, data_.vehicles["Upgrades"]) : CarStats(), garage.preset, c.damage);
    out.x = c.x; out.z = c.z; out.heading = c.heading;
    return out;
}

void Game::recordDrive(OwnedCar& c, const Car& driven, double meters) {
    c.x = driven.x; c.z = driven.z; c.heading = driven.heading; c.damage = driven.damage; c.km += meters / 1000;
    if (driven.wrecked()) c.state = "Wrecked";
}

bool Game::store(OwnedCar& c, const std::string& garageId) {
    if (!ownsGarage(garageId)) return false;
    c.state = "Stored"; c.garage = garageId;
    if (garage.active == c.id) garage.active.clear();
    return true;
}

Cents Game::repairCost(const OwnedCar& c) const {
    const Json* d = vehicleDef(c.def);
    return c.damage <= 0.01 || !d ? 0 : 2500 + jsRound((*d)["BaseValueCents"].num() * 0.004 * c.damage);
}

std::string Game::repair(OwnedCar& c) {
    const Cents cost = repairCost(c); if (!cost) return "Nothing to fix";
    if (bank.pay("vehicle.repair." + c.id + "." + std::to_string(c.repairs), cost, "Repair") != PostResult::Posted) return "Not enough money";
    c.damage = 0; ++c.repairs; if (c.state == "Wrecked") c.state = "Stored";
    return "Ok";
}

std::string Game::tow(OwnedCar& c) {
    if (c.state != "Out" && c.state != "Wrecked") return "It is not out";
    if (bank.pay("vehicle.tow." + c.id + "." + std::to_string(minutes), 15000, "Tow") != PostResult::Posted) return "Not enough money";
    if (c.state == "Out") c.state = "Stored";
    if (garage.active == c.id) garage.active.clear();
    return "Ok";
}

std::string Game::upgrade(OwnedCar& c, const std::string& upId) {
    const Json* u = nullptr;
    for (const Json& x : data_.vehicles["Upgrades"].items()) if (x["Id"].str() == upId) { u = &x; break; }
    const Json* d = vehicleDef(c.def);
    if (!u || !d || !contains((*d)["UpgradeSlots"], (*u)["Slot"].str()) || std::find(c.upgrades.begin(), c.upgrades.end(), upId) != c.upgrades.end()) return "Not available";
    if (bank.pay("vehicle.upgrade." + c.id + "." + upId, static_cast<Cents>((*u)["PriceCents"].num()), (*u)["DisplayName"].str()) != PostResult::Posted) return "Not enough money";
    // one upgrade per slot: the new part replaces the old one
    std::vector<std::string> keep;
    for (const std::string& x : c.upgrades) {
        std::string slot;
        for (const Json& y : data_.vehicles["Upgrades"].items()) if (y["Id"].str() == x) { slot = y["Slot"].str(); break; }
        if (slot != (*u)["Slot"].str()) keep.push_back(x);
    }
    keep.push_back(upId); c.upgrades = keep;
    return "Ok";
}

// ================================================================================================= racing
std::unique_ptr<Race> Game::beginRace(const std::string& raceId, const Car& playerCar, std::string& error) {
    const Json* def = nullptr;
    for (const Json& r : data_.races.items()) if (r["Id"].str() == raceId) { def = &r; break; }
    if (!def) { error = "Unknown race"; return nullptr; }
    if (playerCar.wrecked()) { error = "Your car is wrecked"; return nullptr; }
    const int attempt = racing.attempts[raceId] + 1;
    const Cents fee = static_cast<Cents>((*def)["EntryFeeCents"].num());
    if (fee > 0 && bank.pay("race." + raceId + ".attempt." + std::to_string(attempt) + ".entry", fee, (*def)["DisplayName"].str() + " entry") != PostResult::Posted) {
        error = "Entry costs " + Bank::fmt(fee); return nullptr;
    }
    racing.attempts[raceId] = attempt;
    return std::make_unique<Race>(*def, playerCar, data_.vehicles["Vehicles"], static_cast<uint64_t>(minutes) * 7919ULL + static_cast<uint64_t>(attempt), attempt);
}

RaceOutcome Game::resolveRace(const Race& race) {
    const Json& def = race.def;
    const std::string id = def["Id"].str(), key = "race." + id + ".attempt." + std::to_string(race.attempt);
    const Racer& p = race.player();
    RaceOutcome out; out.place = p.place; out.dnf = race.dnf; out.rankBefore = racingRank(); out.rankAfter = out.rankBefore;
    if (std::find(racing.resolved.begin(), racing.resolved.end(), key) != racing.resolved.end()) { out.already = true; return out; }
    racing.resolved.push_back(key);
    if (!race.dnf) {
        const size_t i = static_cast<size_t>(p.place - 1);
        const Cents purse = static_cast<Cents>(def["PurseCents"][i].num());
        if (purse > 0 && bank.post(key + ".purse", "cash", purse, def["DisplayName"].str() + " purse") == PostResult::Posted) out.purse = purse;
        if (p.place == 1) {
            ++racing.wins[id];
            const Cents bonus = static_cast<Cents>(def["FirstWinBonusCents"].num());
            if (bonus > 0 && bank.post("race." + id + ".first_win", "cash", bonus, "First win bonus") == PostResult::Posted) out.bonus = bonus;
        }
        out.points = def["RankPoints"][i].integer(); racing.points += out.points;
        auto best = racing.best.find(id);
        if (best == racing.best.end() || best->second == 0 || p.time < best->second) racing.best[id] = p.time;
        const bool clean = p.impacts <= 1;
        RepChange ch;
        if (p.place == 1) {
            ch.face["Respect"] = 3; if (!clean) ch.face["Notoriety"] = 2;
            ch.image["Popularity"] = clean ? 3 : 1; if (!clean) ch.image["Credibility"] = -1;
        } else if (p.place <= 3) ch.face["Respect"] = 1;
        rep.apply(ch);
        trigger("race.finished." + id);
        if (p.place == 1) trigger("race.won." + id);
    } else {
        RepChange ch; ch.face["Respect"] = -1; rep.apply(ch);
    }
    for (const Racer& r : race.racers)
        if (!r.isPlayer && !r.npc.empty())
            social.modify(r.npc, !race.dnf && p.place < r.place ? StatMap{ { "Respect", 4 }, { "Rivalry", 5 } } : StatMap{ { "Respect", -1 }, { "Rivalry", 2 } });
    out.rankAfter = racingRank();
    return out;
}

} // namespace ffts
