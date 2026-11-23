// FIGHT FOR THE SOUTH - FFTSCore
#include "FFTSExplore.h"
#include <algorithm>
#include <cmath>
#include <limits>

namespace ffts {

namespace {
const Json* findById(const Json& list, const std::string& id) {
    for (const Json& j : list.items()) if (j["Id"].str() == id) return &j;
    return nullptr;
}
bool endsWith(const std::string& s, const std::string& tail) {
    return s.size() >= tail.size() && s.compare(s.size() - tail.size(), tail.size(), tail) == 0;
}
bool startsWith(const std::string& s, const char* head) { return s.rfind(head, 0) == 0; }
} // namespace

Explorer::Explorer(Game& game) : game_(game) {
    const GameData& d = game_.data();
    for (const Json& l : d.layout["Locations"].items()) {
        for (const Json& ia : l["Interactions"].items()) {
            Interactable m;
            m.kind = InteractKind::Interaction;
            m.id = ia["Id"].str();
            m.prompt = ia["Prompt"].str();
            m.verb = ia["Verb"].str();
            m.trigger = ia["Trigger"].str();
            m.dialogueId = ia["DialogueId"].str();
            m.fighterId = ia["FighterId"].str();
            m.venue = ia["VenueType"].str();
            m.x = l["X"].num() + ia["OffsetX"].num();
            m.z = l["Z"].num() + ia["OffsetZ"].num();
            markers_.push_back(m);
        }
    }
    for (const Json& g : d.vehicles["Garages"].items()) {
        Interactable m;
        m.kind = InteractKind::Garage;
        m.id = g["Id"].str();
        m.prompt = "Open " + g["DisplayName"].str();
        m.x = g["SpawnX"].num() + 4;
        m.z = g["SpawnZ"].num();
        markers_.push_back(m);
    }
}

std::string Explorer::updatePlace(double x, double z) {
    std::string entered;
    for (const Json& l : game_.data().layout["Locations"].items()) {
        const std::string& id = l["Id"].str();
        const bool in = std::fabs(x - l["X"].num()) <= l["Width"].num() / 2 + 4 && std::fabs(z - l["Z"].num()) <= l["Depth"].num() / 2 + 4;
        auto it = std::find(inside.begin(), inside.end(), id);
        if (in && it == inside.end()) {
            inside.push_back(id);
            if (!l["EnterTrigger"].str().empty()) game_.trigger(l["EnterTrigger"].str());
            entered = l["DisplayName"].str();
        } else if (!in && it != inside.end()) {
            inside.erase(it);
        }
    }
    return entered;
}

std::string Explorer::currentLocation() const { return inside.empty() ? std::string() : inside.front(); }

bool Explorer::npcIndoors(const std::string& npcId) const {
    const WorldNpc* n = game_.world->npc(npcId);
    return n && n->status != "Traveling" && n->activity == "sleep" && npcId != "npc.grandma";
}

bool Explorer::npcTalkable(const std::string& npcId) const {
    const WorldNpc* n = game_.world->npc(npcId);
    if (!n || npcIndoors(npcId)) return false;
    const Json* prof = game_.world->profile(npcId);
    return !(n->status == "Traveling" && prof && (*prof)["Travel"].str() == "Drive");
}

bool Explorer::markerAvailable(const Interactable& m) const {
    if (m.kind == InteractKind::Interaction) return m.verb == "look" || m.verb == "rest" || game_.missions->wants(m.trigger);
    return true;
}

bool Explorer::candidate(double x, double z, const std::string& parkedCarId, Interactable& out) const {
    double best = std::numeric_limits<double>::infinity();
    bool found = false;
    auto consider = [&](const Interactable& c) {
        const double d = std::hypot(x - c.x, z - c.z);
        if (d <= c.radius && d < best) { best = d; out = c; found = true; }
    };
    for (const auto& kv : game_.world->npcs) {
        if (!npcTalkable(kv.first)) continue;
        Interactable c;
        c.kind = InteractKind::Npc;
        c.id = kv.first;
        c.prompt = "Talk to " + game_.npcName(kv.first);
        c.x = kv.second.pos.x;
        c.z = kv.second.pos.z;
        consider(c);
    }
    for (const Interactable& m : markers_) if (markerAvailable(m)) consider(m);
    if (!parkedCarId.empty()) {
        const OwnedCar* car = game_.car(parkedCarId);
        if (car && car->state == "Out") {
            Interactable c;
            c.kind = InteractKind::Car;
            c.id = car->id;
            const Json* def = game_.vehicleDef(car->def);
            c.prompt = "Drive " + (def ? (*def)["DisplayName"].str() : std::string("car"));
            c.x = car->x;
            c.z = car->z;
            c.radius = 3.6;
            consider(c);
        }
    }
    return found;
}

ActResult Explorer::talkTo(const std::string& npcId) {
    ActResult r;
    r.npcId = npcId;
    const Json* rule = game_.talkTo(npcId);
    if (!rule) { r.action = ActAction::Toast; r.text = game_.npcName(npcId) + " has nothing to say."; return r; }
    if (!(*rule)["Bark"].str().empty()) { r.action = ActAction::Toast; r.text = (*rule)["Bark"].str(); return r; }
    if (!(*rule)["FightId"].str().empty()) {
        r.action = ActAction::Fight;
        r.fighterId = (*rule)["FightId"].str();
        r.venue = (*rule)["Venue"].str();
        return r;
    }
    r.action = ActAction::Dialogue;
    r.dialogueId = (*rule)["DialogueId"].str();
    return r;
}

ActResult Explorer::activate(const Interactable& c) {
    ActResult r;
    switch (c.kind) {
    case InteractKind::Npc: return talkTo(c.id);
    case InteractKind::Garage: r.action = ActAction::OpenGarage; r.garageId = c.id; return r;
    case InteractKind::Car: {
        const OwnedCar* car = game_.car(c.id);
        if (car && car->state == "Wrecked") { r.action = ActAction::Toast; r.text = "It's wrecked. Tow it from a garage and repair it."; return r; }
        r.action = ActAction::EnterCar; r.carId = c.id; return r;
    }
    case InteractKind::Interaction:
        if (c.verb == "rest") {
            game_.sleepUntilMorning();
            r.action = ActAction::Toast;
            r.text = "You slept until morning. " + game_.clockText();
            r.save = true;
        } else if (c.verb == "look") {
            r.action = ActAction::Toast;
            r.text = "An old photo: two boys on a porch on Pecan Street. The bigger one's face has worn away.";
        }
        game_.trigger(c.trigger);
        return r;
    }
    return r;
}

std::string Explorer::venueAt(double x, double z) const {
    for (const Json& l : game_.data().layout["Locations"].items()) {
        if (std::fabs(x - l["X"].num()) <= l["Width"].num() / 2 + 8 && std::fabs(z - l["Z"].num()) <= l["Depth"].num() / 2 + 8) {
            const std::string& t = l["Type"].str();
            return t == "venue" ? "Underground" : t == "gym" ? "Sanctioned" : "Street";
        }
    }
    return "Street";
}

std::vector<std::string> Explorer::witnesses(double x, double z, const std::string& opponentNpcId) const {
    std::vector<std::string> w = game_.world->nearby(x, z, 25);
    w.erase(std::remove(w.begin(), w.end(), opponentNpcId), w.end());
    return w;
}

std::string Explorer::npcForFighter(const std::string& fighterId) {
    return startsWith(fighterId, "fighter.") ? "npc." + fighterId.substr(8) : "npc." + fighterId;
}

std::string Explorer::fightToast(const std::string& npcId, const std::string& venue) const {
    const char* kind = venue == "Underground" ? "underground fight" : venue == "Sanctioned" ? "sparring" : "street fight";
    return game_.npcName(npcId) + " \xC2\xB7 " + kind;   // middle dot, as in the reference
}

const Json* Explorer::garageSpotNear(double x, double z) const {
    for (const Json& g : game_.data().vehicles["Garages"].items())
        if (game_.ownsGarage(g["Id"].str()) && std::hypot(x - g["SpawnX"].num(), z - g["SpawnZ"].num()) < 14) return &g;
    return nullptr;
}

const Json* Explorer::raceStartNear(double x, double z) const {
    const GameData& d = game_.data();
    for (const Json& r : d.races.items()) {
        const Json* l = findById(d.layout["Locations"], r["LocationId"].str());
        if (!l) continue;
        if (std::hypot(x - (*l)["X"].num(), z - (*l)["Z"].num()) < std::max((*l)["Width"].num(), (*l)["Depth"].num()) / 2 + 12) return &r;
    }
    return nullptr;
}

Vec2 Explorer::exitPoint(double carX, double carZ, double headingDeg) {
    const double h = headingDeg * 3.14159265358979323846 / 180.0;
    Vec2 p;
    p.x = carX - std::cos(h) * 2.4;
    p.z = carZ + std::sin(h) * 2.4;
    return p;
}

ObjectiveTarget Explorer::objectiveTarget() const {
    ObjectiveTarget out;
    const std::string& id = game_.missions->tracked;
    if (id.empty()) return out;
    const Json* d = game_.missions->def(id);
    const MissionProgress* p = game_.missions->progress(id);
    if (!d || !p) return out;
    const GameData& data = game_.data();
    auto at = [&](double x, double z) { out.hasPoint = true; out.x = x; out.z = z; };
    auto atNpc = [&](const std::string& npcId) {
        const WorldNpc* n = game_.world->npc(npcId);
        if (n) at(n->pos.x, n->pos.z);
    };
    for (const Json& o : (*d)["Objectives"].items()) {
        if (o["Optional"].boolean() || p->hasDone(o["Id"].str())) continue;
        if (!o["Branch"].str().empty() && o["Branch"].str() != p->branch) continue;
        out.any = true;
        out.text = o["Text"].str();
        const std::string& t = o["Trigger"].str();
        if (startsWith(t, "location.")) {
            if (const Json* l = findById(data.layout["Locations"], t)) at((*l)["X"].num(), (*l)["Z"].num());
        } else if (startsWith(t, "interact.")) {
            for (const Interactable& m : markers_) if (m.kind == InteractKind::Interaction && m.trigger == t) { at(m.x, m.z); break; }
        } else if (startsWith(t, "fight.won.")) {
            atNpc("npc." + t.substr(t.rfind('.') + 1));
        } else if (startsWith(t, "race.")) {
            for (const Json& r : data.races.items()) {
                if (!endsWith(t, r["Id"].str())) continue;
                if (const Json* l = findById(data.layout["Locations"], r["LocationId"].str())) at((*l)["X"].num(), (*l)["Z"].num());
                break;
            }
        } else if (startsWith(t, "dialogue.")) {
            for (const Json& dl : data.dialogues.items()) {
                bool match = dl["EndTrigger"].str() == t;
                for (const Json& n : dl["Nodes"].items())
                    for (const Json& op : n["Options"].items()) if (op["Trigger"].str() == t) match = true;
                if (match) { atNpc(dl["NpcId"].str()); break; }
            }
        }
        return out;
    }
    return out;
}

} // namespace ffts
