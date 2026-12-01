using FFTS.Core;
using FFTS.Session;
using FFTS.World;
using NUnit.Framework;

namespace FFTS.Tests
{
    public class ConversationRuleTests
    {
        [Test]
        public void RulesFileValidates()
        {
            var s = TestContent.NewSession();
            var report = new ValidationReport();
            TestRules.Rules(s, report);
            var layout = DistrictLayout.Parse(TestData.Read("World/southside_layout.json"), report);
            foreach (var n in layout.Npcs)
            {
                if (n.ShowAfterObjective != null) NpcConversationRules.CheckObjectiveRef(n.ShowAfterObjective, s.Content, report);
                if (n.HideAfterObjective != null) NpcConversationRules.CheckObjectiveRef(n.HideAfterObjective, s.Content, report);
            }
            Assert.IsTrue(report.IsValid, report.ToString());
        }

        [Test]
        public void TalkingToNpcsFollowsMissionState()
        {
            var s = TestContent.NewSession();
            var rules = TestRules.Rules(s);
            Assert.AreEqual("dialogue.act1.ruth_homecoming", rules.Choose(s, "npc.grandma").DialogueId);
            StringAssert.Contains("go see your grandmama first", rules.Choose(s, "npc.lou").Bark);
            Assert.IsNotNull(rules.Choose(s, "npc.brick").Bark, "Brick won't fight before Reece books it");

            TestContent.Scene(s, "cs.act1.m01_opening");
            TestContent.Talk(s, "dialogue.act1.ruth_homecoming", "starving", "ok", "joke", "ok", "why", "how", "yes");
            StringAssert.Contains("Food's on the stove", rules.Choose(s, "npc.grandma").Bark);
            Assert.AreEqual("dialogue.act1.tate_porch", rules.Choose(s, "npc.tate").DialogueId);
            StringAssert.Contains("almost done", rules.Choose(s, "npc.lou").Bark);
            StringAssert.Contains("doesn't look up", rules.Choose(s, "npc.malik").Bark);

            TestContent.Scene(s, "cs.act1.m01_phone", TestContent.Store);
            TestContent.Scene(s, "cs.act1.m01_lous", TestContent.Shop);
            TestContent.Talk(s, "dialogue.act1.m01_standoff", "lou");
            TestContent.Scene(s, "cs.act1.m01_resolve_lou", TestContent.Shop);
            TestContent.Scene(s, "cs.act1.m02_reunion", TestContent.Shop);
            Assert.AreEqual("dialogue.act1.lou_neighborhood", rules.Choose(s, "npc.lou").DialogueId);
            Assert.AreEqual("dialogue.act1.nia_sidewalk", rules.Choose(s, "npc.nia").DialogueId);
            StringAssert.Contains("Courts, X", rules.Choose(s, "npc.darius").Bark);

            TestContent.PlayMission2Remaining(s);
            TestContent.PlayMission3ToFight(s);
            Assert.AreEqual("fighter.malik", rules.Choose(s, "npc.malik").FightId, "after the choice, talking to Malik restarts the fight");
            TestContent.FinishMission3(s);
            Assert.AreEqual("dialogue.act1.lou_shop", rules.Choose(s, "npc.lou").DialogueId, "the retired Finess City gossip is gone");
            StringAssert.Contains("I'll send for you", rules.Choose(s, "npc.goldie").Bark);
            StringAssert.Contains("Keep walking, Hollywood", rules.Choose(s, "npc.malik").Bark);
        }

        [Test]
        public void MaliksFightCanBeRestartedFromTheChoiceAfterALoad()
        {
            // If the game is quit with the fight choice still open, talking to Malik at the courts offers it again.
            var s = TestContent.NewSession();
            var rules = TestRules.Rules(s);
            TestContent.PlayMission1(s); TestContent.PlayMission2(s);
            s.ReportTrigger("interact.grandma_house.rest");
            TestContent.Scene(s, "cs.act1.m03_morning", TestContent.Grandma);
            TestContent.Scene(s, "cs.act1.m03_jam", TestContent.Courts);
            s.ReportTrigger("interact.courts.game");
            TestContent.Scene(s, "cs.act1.m03_confrontation", TestContent.Courts);
            Assert.AreEqual("dialogue.act1.m03_fight_start", rules.Choose(s, "npc.malik").DialogueId);
            s.TickWorld(1f, -100, -30);
            Assert.IsTrue(s.LivingWorld.IsAt("npc.malik", TestContent.Courts), "Malik stays on the court until the fight");
        }

        [Test]
        public void DreMovesFromCourtsToGymAfterAgreeingToSpar()
        {
            var s = TestContent.NewSession();
            Assert.AreNotEqual(FFTS.Missions.MissionActionResult.Ok, s.Missions.Start("mission.ch1.old_friends"), "locked missions cannot be forced");
            TestContent.PlayAct1Opening(s);
            s.TickWorld(0.1f, 0, 0);
            Assert.AreEqual("location.southside.basketball_courts", s.LivingWorld.Get("npc.dre").TargetLocationId, "waiting at the courts for Spar Day");
            TestContent.Talk(s, "dialogue.side.dre_spar", "ugly", "go");
            s.TickWorld(0.1f, 0, 0);
            var dre = s.LivingWorld.Get("npc.dre");
            Assert.AreEqual("location.southside.community_gym", dre.TargetLocationId);
            Assert.AreEqual(FFTS.LivingWorld.NpcStatus.Traveling, dre.Status, "he walks there; no teleport");
            for (int i = 0; i < 600 && dre.Status == FFTS.LivingWorld.NpcStatus.Traveling; i++) s.TickWorld(0.5f, dre.X, dre.Z);
            Assert.IsTrue(s.LivingWorld.IsAt("npc.dre", "location.southside.community_gym"));
        }
    }
}

namespace FFTS.Tests
{
    public class MissionQueryTests
    {
        [Test]
        public void WantsTriggerOnlyForUnfinishedLiveObjectives()
        {
            var s = TestContent.NewSession();
            Assert.IsTrue(s.Missions.WantsTrigger("cutscene.cs.act1.m01_opening.done"));
            Assert.IsFalse(s.Missions.WantsTrigger("interact.grandma_house.photo"), "not before the opening (story order)");
            Assert.IsFalse(s.Missions.WantsTrigger("interact.corner_store.prescription"), "errand not started yet");
            TestContent.Scene(s, "cs.act1.m01_opening");
            Assert.IsFalse(s.Missions.WantsTrigger("cutscene.cs.act1.m01_opening.done"));
            Assert.IsTrue(s.Missions.WantsTrigger("interact.grandma_house.photo"));
            TestContent.PlayMission1Remaining(s);
            Assert.IsTrue(s.Missions.WantsTrigger("interact.corner_store.prescription"));
        }

        [Test]
        public void EveryButtonActionHasAMask()
        {
            foreach (FFTS.Input.GameAction a in System.Enum.GetValues(typeof(FFTS.Input.GameAction)))
            {
                bool axis = a == FFTS.Input.GameAction.Move || a == FFTS.Input.GameAction.Look || a == FFTS.Input.GameAction.Steer;
                Assert.AreEqual(axis, FFTS.Input.InputBindingMap.MaskFor(a) == FFTS.Input.ButtonMask.None, a.ToString());
            }
        }
    }
}
