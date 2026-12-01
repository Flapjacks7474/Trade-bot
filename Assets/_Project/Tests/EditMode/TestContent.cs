using System.Collections.Generic;
using FFTS.Combat;
using FFTS.Core;
using FFTS.Session;
using FFTS.World;

namespace FFTS.Tests
{
    public static class TestContent
    {
        public static ContentSources Sources() => new ContentSources
        {
            Missions = { TestData.Read("Missions/chapter1.json"), TestData.Read("Missions/act1.json") },
            Dialogues = { TestData.Read("Dialogue/chapter1_dialogue.json"), TestData.Read("Dialogue/act1_dialogue.json") },
            Styles = new System.Collections.Generic.List<string>(TestData.AllStyles()),
            Fighters = { TestData.Read("Characters/fighters.json") },
            Layouts = { TestData.Read("World/southside_layout.json") },
            Vehicles = { TestData.Read("Vehicles/vehicles.json") },
            Races = { TestData.Read("Racing/races.json") },
            NpcProfiles = { TestData.Read("Characters/npc_profiles.json") },
            Appearance = new System.Collections.Generic.List<string>(TestData.Appearance()),
            Cinematics = { TestData.Read("Cinematics/act1_cinematics.json") },
        };

        public static GameSession NewSession(out ValidationReport report, ulong seed = 1, IDictionary<string, int> newGameFlags = null)
        {
            report = new ValidationReport();
            var content = GameContentLoader.Load(Sources(), report, out _);
            return new GameSession(content, seed, report, newGameFlags);
        }

        public static GameSession NewSession()
        {
            var s = NewSession(out var report);
            if (!report.IsValid) throw new System.InvalidOperationException(report.ToString());
            return s;
        }

        /// <summary>A new game of the retired Finess City chapter 1 (kept for tests only, CHG-010).</summary>
        public static GameSession LegacySession()
        {
            var s = NewSession(out var report, 1, new Dictionary<string, int> { ["legacy.ch1_main"] = 1 });
            if (!report.IsValid) throw new System.InvalidOperationException(report.ToString());
            return s;
        }

        public const string M1 = "mission.act1.home_aint_home", M2 = "mission.act1.old_friends", M3 = "mission.act1.first_impressions";
        public const string Grandma = "location.southside.grandma_house", Shop = "location.southside.barbershop",
            Courts = "location.southside.basketball_courts", Store = "location.southside.corner_store";

        /// <summary>
        /// Plays a story scene the way the Unity player does (Begin, then Finish), after checking it is the scene the
        /// director would start next with the player inside <paramref name="at"/>.
        /// </summary>
        public static void Scene(GameSession s, string id, params string[] at)
        {
            var next = s.Cinematics.Next(at);
            if (next == null || next.Id != id)
                throw new System.InvalidOperationException($"Expected scene {id} next at [{string.Join(", ", at)}], director picked {next?.Id ?? "nothing"}.");
            s.Cinematics.Begin(next);
            s.Cinematics.Finish(next);
        }

        /// <summary>Mission 1 with the chosen standoff (stand, lou or pay).</summary>
        public static void PlayMission1(GameSession s, string standoff = "stand")
        {
            Scene(s, "cs.act1.m01_opening");
            PlayMission1Remaining(s, standoff);
        }

        public static void PlayMission1Remaining(GameSession s, string standoff = "stand")
        {
            Talk(s, "dialogue.act1.ruth_homecoming", "starving", "ok", "truth", "ok", "marcus", "yes");
            Scene(s, "cs.act1.m01_phone", Store);
            Scene(s, "cs.act1.m01_lous", Shop);
            Talk(s, "dialogue.act1.m01_standoff", standoff == "pay" ? new[] { "pay", "forty", "pay" } : new[] { standoff });
            Scene(s, "cs.act1.m01_resolve_" + standoff, Shop);
        }

        public static void PlayMission2(GameSession s, bool promise = true)
        {
            Scene(s, "cs.act1.m02_reunion", Shop);
            PlayMission2Remaining(s, promise);
        }

        public static void PlayMission2Remaining(GameSession s, bool promise = true)
        {
            Talk(s, "dialogue.act1.lou_neighborhood", "crews", "ok", "enough");
            Talk(s, "dialogue.act1.nia_sidewalk", "sorry", "ok", promise ? "promise" : "see", "ok");
            Scene(s, "cs.act1.m02_courts", Courts);
            s.ReportTrigger("interact.courts.shoot");
            Scene(s, "cs.act1.m02_goodnight", Courts);
        }

        /// <summary>Mission 3 up to the choice that starts the fight (the fight itself is left to the caller).</summary>
        public static string PlayMission3ToFight(GameSession s, string fightStart = "stand")
        {
            s.ReportTrigger("interact.grandma_house.rest");
            Scene(s, "cs.act1.m03_morning", Grandma);
            Scene(s, "cs.act1.m03_jam", Courts);
            s.ReportTrigger("interact.courts.game");
            Scene(s, "cs.act1.m03_confrontation", Courts);
            return Talk(s, "dialogue.act1.m03_fight_start", fightStart == "swing" ? new[] { "swing" } : new[] { fightStart, "fight" });
        }

        public static void FinishMission3(GameSession s, string after = "offer")
        {
            s.OnFightCompleted(Win("fighter.malik"), "fighter.malik", VenueType.Street, Courts, new[] { "npc.darius", "npc.nia" });
            Scene(s, "cs.act1.m03_post_fight", Courts);
            Talk(s, "dialogue.act1.m03_aftermath", after == "offer" ? new[] { "offer", "ok" } : new[] { after });
            Scene(s, "cs.act1.m03_aftermath", Courts);
            s.ReportTrigger("location.southside.grandma_house");
            Scene(s, "cs.act1.m03_goldie", Grandma);
        }

        /// <summary>The opening and Missions 1-3 (South Side Stories v1.0).</summary>
        public static void PlayAct1Opening(GameSession s)
        {
            PlayMission1(s);
            PlayMission2(s);
            PlayMission3ToFight(s);
            FinishMission3(s);
        }

        /// <summary>Plays a dialogue choosing options by id in order; returns any fight requested.</summary>
        public static string Talk(GameSession s, string dialogueId, params string[] choices)
        {
            var run = s.StartDialogue(dialogueId);
            string fight = null;
            foreach (var c in choices)
            {
                var outcome = run.Choose(c);
                if (outcome == null) throw new System.InvalidOperationException($"Option '{c}' not available at node '{run.Current?.Id}' of {dialogueId}.");
                fight = outcome.StartFight ?? fight;
            }
            return fight;
        }

        public static FightResult Win(string opponent, FightEndMethod method = FightEndMethod.Knockout)
            => new FightResult { FightId = null, WinnerId = "fighter.player", LoserId = opponent, Method = method };

        public static FightResult Lose(string opponent)
            => new FightResult { WinnerId = opponent, LoserId = "fighter.player", Method = FightEndMethod.Knockout };
    }
}

namespace FFTS.Tests
{
    public static class TestRules
    {
        public static NpcConversationRules Rules(GameSession s, FFTS.Core.ValidationReport report = null)
            => NpcConversationRules.Parse(TestData.Read("Dialogue/npc_conversations.json"), s.Content, report ?? new FFTS.Core.ValidationReport());
    }
}
