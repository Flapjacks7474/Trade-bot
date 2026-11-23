// FIGHT FOR THE SOUTH - FFTSCore
// Open-world rules that sit between the session and the presentation: which place the player is in (and its enter
// trigger), what the player can interact with right now, what pressing "act" does, which venue a fight happens in,
// who saw it, and where the tracked objective is. Port of the explore/drive glue in WebPrototype/src/game/main.js,
// so the Unreal (or any other) front end only has to move actors and draw UI.
// Units: sim metres on the X/Z ground plane (see FFTSCoords.h for the Unreal mapping).
#pragma once
#include "FFTSSession.h"
#include <string>
#include <vector>

#ifdef _MSC_VER
#pragma warning(push)
#pragma warning(disable : 4251 4275)
#endif

namespace ffts {

enum class InteractKind { Npc, Interaction, Garage, Car };

/** Something the player can press "act" on. */
struct FFTSCORE_API Interactable {
    InteractKind kind = InteractKind::Interaction;
    std::string id;         // npc id, interaction id, garage id or owned car id
    std::string prompt;     // "Talk to Grandma Ruth", "Rest", "Open Grandma's Driveway", "Drive the ..."
    std::string verb, trigger, dialogueId, fighterId, venue;   // interactions only
    double x = 0, z = 0, radius = 2.6;
};

enum class ActAction { None, Toast, Dialogue, Fight, OpenGarage, EnterCar };

/** What the front end should do after the player pressed "act". */
struct FFTSCORE_API ActResult {
    ActAction action = ActAction::None;
    std::string text;         // toast text (Toast; also set for rest/look interactions)
    std::string npcId;        // Dialogue / Fight: who
    std::string dialogueId;   // Dialogue
    std::string fighterId;    // Fight
    std::string venue;        // Fight: "" = decide with venueAt()
    std::string garageId;     // OpenGarage
    std::string carId;        // EnterCar
    bool save = false;        // the front end should autosave now
};

struct FFTSCORE_API ObjectiveTarget {
    bool any = false;         // there is a tracked objective
    bool hasPoint = false;    // and it has a place on the map
    double x = 0, z = 0;
    std::string text;
};

class FFTSCORE_API Explorer {
public:
    explicit Explorer(Game& game);

    /** Call every frame with the player's (or the driven car's) position. Fires each location's EnterTrigger once per
     *  entry (inside = within Width/2+4 and Depth/2+4). Returns the display name of a place just entered, else "". */
    std::string updatePlace(double x, double z);
    /** The location the player is in (first one entered), or "". */
    std::string currentLocation() const;

    /** NPCs asleep at home are not drawn and cannot be talked to (Grandma is always around). */
    bool npcIndoors(const std::string& npcId) const;
    /** NPCs driving somewhere cannot be talked to. */
    bool npcTalkable(const std::string& npcId) const;

    /** Fixed markers: layout interactions and garage doors. */
    const std::vector<Interactable>& markers() const { return markers_; }
    bool markerAvailable(const Interactable& m) const;
    /** The closest thing in reach, or false. parkedCarId: the car left standing in the street ("" = none). */
    bool candidate(double x, double z, const std::string& parkedCarId, Interactable& out) const;
    ActResult activate(const Interactable& c);
    /** Talk rule for an NPC: bark, fight or dialogue (the front end holds the NPC while the dialogue is open). */
    ActResult talkTo(const std::string& npcId);

    // ---- fights
    std::string venueAt(double x, double z) const;   // Underground, Sanctioned or Street
    std::vector<std::string> witnesses(double x, double z, const std::string& opponentNpcId) const;
    static std::string npcForFighter(const std::string& fighterId);   // fighter.dre -> npc.dre
    std::string fightToast(const std::string& npcId, const std::string& venue) const;

    // ---- driving
    /** An owned garage whose parking spot is within 14 m, or nullptr. */
    const Json* garageSpotNear(double x, double z) const;
    /** A race whose start location is within reach (max(W,D)/2 + 12), or nullptr. */
    const Json* raceStartNear(double x, double z) const;
    /** Where the player stands after getting out of a car (2.4 m to the driver's left). */
    static Vec2 exitPoint(double carX, double carZ, double headingDeg);

    ObjectiveTarget objectiveTarget() const;

    std::vector<std::string> inside;   // location ids in entry order (playerState.inside is an insertion-ordered Set)

private:
    Game& game_;
    std::vector<Interactable> markers_;
};

} // namespace ffts

#ifdef _MSC_VER
#pragma warning(pop)
#endif
