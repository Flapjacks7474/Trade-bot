using System.Linq;
using FFTS.Combat;
using FFTS.Core;
using FFTS.Economy;
using FFTS.Missions;
using FFTS.Reputation;
using FFTS.SaveSystem;
using FFTS.Session;
using FFTS.Story;
using NUnit.Framework;
using static FFTS.Tests.TestContent;

namespace FFTS.Tests
{
    /// <summary>The opening and Missions 1-3 (South Side Stories v1.0), the side content they unlock, and the mission system rules.</summary>
    public class CampaignTests
    {
        private const string Recording = "mission.ch1.first_recording", Prove = "mission.ch1.prove_yourself", SparDay = "mission.ch1.old_friends",
                             Porch = "mission.ch1.porch_lights", Errand = "mission.side.grandmas_errand",
                             LegacyHome = "mission.ch1.home_again", LegacyInvitation = "mission.ch1.the_invitation";

        [Test]
        public void NewGameStartsMissionOneWithTheOpening()
        {
            var s = NewSession();
            Assert.AreEqual(MissionStatus.Active, s.Missions.Status(M1));
            Assert.AreEqual(M1, s.Missions.TrackedMission);
            Assert.AreEqual(MissionStatus.Locked, s.Missions.Status(M2));
            Assert.AreEqual(MissionStatus.Locked, s.Missions.Status(Errand));
            Assert.AreEqual(MissionStatus.Locked, s.Missions.Status(LegacyHome), "the Finess City chapter 1 is retired");
            Assert.AreEqual("cs.act1.m01_opening", s.Cinematics.Next(new string[0])?.Id, "the game opens on the cinematic");
            Assert.IsTrue(s.Missions.IsObjectiveOpen(M1, "come_home"));
            Assert.IsFalse(s.Missions.IsObjectiveOpen(M1, "visit_grandma"), "nothing before the opening");
        }

        [Test]
        public void OpeningSetsTheEveningAndLeavesEveryoneInPlace()
        {
            var s = NewSession();
            Scene(s, "cs.act1.m01_opening");
            Assert.AreEqual(17, s.Clock.Hour); Assert.AreEqual(30, s.Clock.Minute);
            CollectionAssert.Contains(s.Missions.Progress(M1).CompletedObjectives, "come_home");
            Assert.IsTrue(s.Story.Has("cutscene.cs.act1.m01_opening.seen"));
            Assert.IsTrue(s.LivingWorld.IsAt("npc.grandma", Grandma));
            Assert.IsNull(s.Cinematics.Next(new string[0]), "nothing else plays until the player moves");
        }

        [Test]
        public void LousSceneWaitsForGrandmaAndTheWalk()
        {
            var s = NewSession();
            Scene(s, "cs.act1.m01_opening");
            Assert.AreEqual("cs.act1.m01_phone", s.Cinematics.Next(new[] { Shop })?.Id, "Marcus calls on the way, even straight to Lou's");
            Scene(s, "cs.act1.m01_phone", Shop);
            Assert.IsNull(s.Cinematics.Next(new[] { Shop }), "Lou's scene waits for Grandma");
            Assert.AreEqual(MissionActionResult.Blocked, s.Missions.CompleteObjective(M1, "visit_lou"));
            Talk(s, "dialogue.act1.ruth_homecoming", "no_need", "ok", "why", "how", "yes");
            Assert.IsFalse(s.Story.Has("act1.ruth.told_truth"));
            Assert.AreEqual("cs.act1.m01_lous", s.Cinematics.Next(new[] { Shop })?.Id);
            Assert.IsNull(s.Cinematics.Next(new[] { Courts }), "only at Lou's");
        }

        [Test]
        public void FullOpeningThroughMissionThree()
        {
            var s = NewSession();
            PlayAct1Opening(s);
            Assert.AreEqual(MissionStatus.Completed, s.Missions.Status(M1));
            Assert.AreEqual(MissionStatus.Completed, s.Missions.Status(M2));
            Assert.AreEqual(MissionStatus.Completed, s.Missions.Status(M3));
            foreach (var f in new[] { "act1.ruth.told_truth", "act1.m01.stood_up_to_malik", "act1.nia.promised_jam", "act1.m02.learned_neighborhood",
                                      "act1.m03.stood_ground", "act1.m03.offered_hand", "act1.goldie_aware", "act1.m03.fight_started" })
                Assert.IsTrue(s.Story.Has(f), f);
            Assert.IsFalse(s.Story.Has(StoryFlags.ChairmanIdentityRevealed));
            CollectionAssert.IsSupersetOf(s.Player.Contacts, new[] { "npc.lou", "npc.grandma", "npc.darius", "npc.nia" });
            Assert.AreEqual(4000, s.Bank.PersonalTotal(), "nobody pays you for any of this: still the $40 he came home with");
            Assert.GreaterOrEqual(s.Reputation.Get(FaceCardAttribute.Respect), 1 + 1 + 3 + 2, "M1 stand + M1 + the win + offered hand (the fight adds its own)");
            Assert.Greater(s.Social.Get("npc.darius", "player").Friendship, 0);
            Assert.Greater(s.Social.Get("npc.malik", "player").Resentment, 0);
            Assert.IsTrue(s.Social.MemoriesOf("npc.darius").Any(), "Darius saw the fight");
            Assert.AreEqual(21, s.Clock.Hour, "Goldie's scene is at 9 PM");
            // What the opening unlocks; the retired chapter stays locked.
            foreach (var m in new[] { Errand, Recording, SparDay, Porch }) Assert.AreEqual(MissionStatus.Active, s.Missions.Status(m), m);
            Assert.AreEqual(MissionStatus.Locked, s.Missions.Status(LegacyHome));
            Assert.AreEqual(MissionStatus.Locked, s.Missions.Status(LegacyInvitation));
            Assert.IsNull(s.Cinematics.Next(new[] { Courts, Grandma, Shop }), "every Act 1 scene has played");
        }

        [Test]
        public void StandoffChoicesHaveTheirOwnScenesAndCosts()
        {
            var pay = NewSession();
            PlayMission1(pay, "pay");
            Assert.AreEqual(0, pay.Bank.PersonalTotal(), "the $40 went to Malik");
            Assert.IsTrue(pay.Story.Has("act1.m01.paid_malik"));
            Assert.IsTrue(pay.Story.Has("cutscene.cs.act1.m01_resolve_pay.seen"));
            Assert.IsFalse(pay.Story.Has("cutscene.cs.act1.m01_resolve_stand.seen"));
            // Paying ends the mission, so a second choice is refused as "not active"; either way it can't change.
            Assert.AreNotEqual(MissionActionResult.Ok, pay.Missions.ChooseBranch(M1, "stand"));
            Assert.AreEqual("pay", pay.Missions.Progress(M1).ChosenBranch);
            Assert.Less(pay.Social.Get("npc.lou", "player").Trust, 0);

            var lou = NewSession();
            PlayMission1(lou, "lou");
            Assert.AreEqual(4000, lou.Bank.PersonalTotal());
            Assert.IsTrue(lou.Story.Has("act1.m01.let_lou_handle_it"));
            Assert.AreEqual(MissionStatus.Completed, lou.Missions.Status(M1));

            // The branch alone doesn't finish the mission: its outcome scene does.
            var s = NewSession();
            Scene(s, "cs.act1.m01_opening");
            Talk(s, "dialogue.act1.ruth_homecoming", "starving", "ok", "truth", "ok", "marcus", "yes");
            Scene(s, "cs.act1.m01_phone", Store);
            Scene(s, "cs.act1.m01_lous", Shop);
            Talk(s, "dialogue.act1.m01_standoff", "stand");
            Assert.AreEqual(MissionStatus.Active, s.Missions.Status(M1));
            Assert.AreEqual("cs.act1.m01_resolve_stand", s.Cinematics.Next(new[] { Shop })?.Id);
        }

        [Test]
        public void SceneLineVariantsFollowEarlierChoices()
        {
            var s = NewSession();
            PlayMission1(s, "pay");
            var reunion = s.Cinematics.Find("cs.act1.m02_reunion");
            var lines = reunion.Shots.SelectMany(x => x.Lines).Where(s.Cinematics.Shows).Select(l => l.Text).ToList();
            Assert.IsTrue(lines.Contains("You PAID Malik?"));
            Assert.IsFalse(lines.Any(l => l.Contains("sent him home to his mama")));
            Assert.Greater(FFTS.Cinematics.CinematicTiming.ShotSeconds(reunion.Shots.First(x => x.Id == "2.1h"), s.Cinematics.Shows),
                           FFTS.Cinematics.CinematicTiming.ShotSeconds(reunion.Shots.First(x => x.Id == "2.1h"), l => l.RequireFlags.Count == 0),
                           "the shot runs long enough for the variant lines");
        }

        [Test]
        public void ObjectivesFollowStoryOrder()
        {
            var s = NewSession();
            PlayMission1(s); PlayMission2(s);
            PlayMission3ToFight(s);
            Assert.IsFalse(s.Missions.WantsTrigger(Grandma), "can't go home in the middle of the fight");
            s.ReportTrigger(Grandma);
            CollectionAssert.DoesNotContain(s.Missions.Progress(M3).CompletedObjectives, "head_home");
            Assert.AreEqual(MissionActionResult.Blocked, s.Missions.CompleteObjective(M3, "head_home"));
            FinishMission3(s);
            Assert.AreEqual(MissionStatus.Completed, s.Missions.Status(M3));
        }

        [Test]
        public void LosingToMalikRestartsTheFightThroughTheRematchScene()
        {
            var s = NewSession();
            PlayMission1(s); PlayMission2(s);
            Assert.AreEqual("fighter.malik", PlayMission3ToFight(s, "talk"));
            Assert.IsNull(s.Cinematics.Next(new[] { Courts }), "no rematch scene before a loss");
            s.OnFightCompleted(Lose("fighter.malik"), "fighter.malik", VenueType.Street, Courts, null);
            var p = s.Missions.Progress(M3);
            Assert.AreEqual(MissionStatus.Active, p.Status, "recoverable missions restart automatically");
            Assert.AreEqual(2, p.Attempts);
            CollectionAssert.AreEquivalent(new[] { "rest", "go_jam", "join_game" }, p.CompletedObjectives, "checkpoints survive");
            var rematch = s.Cinematics.Next(new[] { Courts });
            Assert.AreEqual("cs.act1.m03_rematch", rematch?.Id);
            Assert.AreEqual("fighter.malik", rematch.Then.Fight);
            Scene(s, "cs.act1.m03_rematch", Courts);
            Assert.IsNull(s.Cinematics.Next(new[] { Courts }), "once per attempt");
            s.OnFightCompleted(Lose("fighter.malik"), "fighter.malik", VenueType.Street, Courts, null);
            Assert.AreEqual("cs.act1.m03_rematch", s.Cinematics.Next(new[] { Courts })?.Id, "plays again after the next loss");
            Scene(s, "cs.act1.m03_rematch", Courts);
            Assert.IsTrue(s.Story.Has("act1.m03.tried_to_talk"), "the first choice stands");
            FinishMission3(s);
            Assert.AreEqual(MissionStatus.Completed, s.Missions.Status(M3));
            Assert.AreEqual(3, s.Missions.Progress(M3).Attempts);
        }

        [Test]
        public void JamScenePutsEveryoneAtTheCourtsWithoutWaiting()
        {
            var s = NewSession();
            PlayMission1(s); PlayMission2(s);
            s.ReportTrigger("interact.grandma_house.rest");
            Scene(s, "cs.act1.m03_morning", Grandma);
            Scene(s, "cs.act1.m03_jam", Courts);
            foreach (var npc in new[] { "npc.nia", "npc.lou", "npc.grandma", "npc.tate", "npc.darius" })
            {
                Assert.IsTrue(s.LivingWorld.IsAt(npc, Courts), npc + " staged by the scene (BUG-027)");
                s.TickWorld(1f, -100, -30);
                Assert.IsTrue(s.LivingWorld.IsAt(npc, Courts), npc + " stays: the story pin agrees");
            }
        }

        [Test]
        public void SceneProgressSurvivesSaveAndLoad()
        {
            var s = NewSession();
            PlayMission1(s, "lou");
            Scene(s, "cs.act1.m02_reunion", Shop);
            var storage = new InMemorySaveStorage();
            var saves = GameSession.CreateSaveManager(storage);
            saves.Save("manual_0", s.Capture("test"));
            var loaded = saves.Load("manual_0");
            Assert.AreEqual(LoadOutcome.Loaded, loaded.Outcome, loaded.Message);
            var r = NewSession();
            r.Restore(loaded.Data);
            Assert.AreEqual(MissionStatus.Completed, r.Missions.Status(M1));
            Assert.AreEqual("lou", r.Missions.Progress(M1).ChosenBranch);
            Assert.AreEqual(MissionStatus.Active, r.Missions.Status(M2));
            Assert.IsTrue(r.Story.Has("cutscene.cs.act1.m02_reunion.seen"));
            Assert.IsNull(r.Cinematics.Next(new[] { Shop }), "a loaded game never replays a seen scene");
            Assert.AreEqual(s.Clock.TotalMinutes, r.Clock.TotalMinutes);
            PlayMission2Rest(r);
            Assert.AreEqual(MissionStatus.Completed, r.Missions.Status(M2));
        }

        private static void PlayMission2Rest(GameSession s)
        {
            Talk(s, "dialogue.act1.lou_neighborhood", "goldie", "ok", "enough");
            Talk(s, "dialogue.act1.nia_sidewalk", "flirt", "truth", "ok", "see", "ok");
            Scene(s, "cs.act1.m02_courts", Courts);
            Scene(s, "cs.act1.m02_goodnight", Courts);
        }

        [Test]
        public void LouOnlyCountsTheNeighborhoodWhenAskedAboutTheCrews()
        {
            var s = NewSession();
            PlayMission1(s);
            Scene(s, "cs.act1.m02_reunion", Shop);
            Talk(s, "dialogue.act1.lou_neighborhood", "marcus", "thats", "ok");
            var p = s.Missions.Progress(M2);
            CollectionAssert.Contains(p.CompletedObjectives, "talk_lou");
            CollectionAssert.DoesNotContain(p.CompletedObjectives, "learn_neighborhood");
            var again = s.StartDialogue("dialogue.act1.lou_neighborhood");
            Assert.IsFalse(again.AvailableOptions().Any(o => o.Id == "marcus"), "Marcus already asked about");
            StringAssert.Contains("real questions", again.CurrentLine);
            again.Choose("crews");
            CollectionAssert.Contains(p.CompletedObjectives, "learn_neighborhood");
        }

        // ------------------------------------------------------------------ mission system rules (First Recording, side content after Mission 2)

        private static GameSession ToFirstRecording()
        {
            var s = NewSession();
            PlayMission1(s); PlayMission2(s);
            Assert.AreEqual(MissionStatus.Active, s.Missions.Status(Recording));
            s.ReportTrigger("location.southside.tone_studio");
            return s;
        }

        [Test]
        public void BranchChoiceIsLockedAndOnlyItsObjectivesCount()
        {
            var s = ToFirstRecording();
            Talk(s, "dialogue.rell.confrontation", "talk");
            Assert.AreEqual(MissionActionResult.AlreadyChosen, s.Missions.ChooseBranch(Recording, "fight"));
            Assert.AreEqual(MissionActionResult.WrongBranch, s.Missions.CompleteObjective(Recording, "win_rell"));
            Talk(s, "dialogue.tone.studio", "record", "thanks");
            Assert.AreEqual(MissionStatus.Completed, s.Missions.Status(Recording), "talk branch needs no fight");
            Assert.IsTrue(s.Story.Has("ch1.rell_talked"));
            Assert.AreEqual(MissionStatus.Active, s.Missions.Status(Prove));
        }

        [Test]
        public void LosingAFightFailsThenRetriesFromCheckpoint()
        {
            var s = ToFirstRecording();
            Talk(s, "dialogue.rell.confrontation", "fight");
            s.OnFightCompleted(Lose("fighter.rell"), "fighter.rell", VenueType.Street, "location.southside.tone_studio", null);
            var p = s.Missions.Progress(Recording);
            Assert.AreEqual(MissionStatus.Active, p.Status);
            Assert.AreEqual(2, p.Attempts);
            Assert.AreEqual("fight.lost.fighter.rell", p.LastFailure);
            CollectionAssert.AreEquivalent(new[] { "go_studio", "handle_rell" }, p.CompletedObjectives, "checkpoint objectives survive");
            Assert.AreEqual("fight", p.ChosenBranch, "the choice itself persists through failure");
            s.OnFightCompleted(Win("fighter.rell"), "fighter.rell", VenueType.Street, "location.southside.tone_studio", null);
            Talk(s, "dialogue.tone.studio", "record", "thanks");
            Assert.AreEqual(MissionStatus.Completed, s.Missions.Status(Recording));
        }

        [Test]
        public void ReplayNeverDuplicatesRewardsOrRewritesChoices()
        {
            var s = ToFirstRecording();
            Talk(s, "dialogue.rell.confrontation", "talk");
            Talk(s, "dialogue.tone.studio", "record", "thanks");
            long money = s.Bank.PersonalTotal();
            int respect = s.Reputation.Get(FaceCardAttribute.Respect);
            int ledger = s.Bank.Ledger.Count;

            Assert.AreEqual(MissionActionResult.Ok, s.Missions.Start(Recording)); // replay a completed mission
            s.ReportTrigger("location.southside.tone_studio");
            s.Missions.ChooseBranch(Recording, "fight");
            Assert.AreEqual("talk", s.Missions.Progress(Recording).ChosenBranch, "replay must not rewrite the live decision");
            Assert.IsNull(s.Cinematics.Next(new[] { Shop, Courts, Grandma }), "replays never re-trigger story scenes");

            Assert.AreEqual(money, s.Bank.PersonalTotal());
            Assert.AreEqual(respect, s.Reputation.Get(FaceCardAttribute.Respect));
            Assert.AreEqual(ledger, s.Bank.Ledger.Count);
            Assert.IsFalse(s.Story.Has("ch1.rell_fought"));
        }

        [Test]
        public void OptionalMissionChangesLaterDialogueAndCostsMoney()
        {
            var s = NewSession();
            PlayMission1(s);
            Assert.AreEqual(MissionStatus.Active, s.Missions.Status(Errand), "Grandma's Errand opens after Mission 1");
            long before = s.Bank.PersonalTotal();
            s.ReportTrigger("interact.corner_store.prescription");
            s.ReportTrigger("interact.grandma_house.deliver");
            Assert.AreEqual(MissionStatus.Completed, s.Missions.Status(Errand));
            Assert.AreEqual(before - 1500, s.Bank.PersonalTotal());
            var run = s.StartDialogue("dialogue.grandma.invitation"); run.Choose("tell");
            StringAssert.Contains("prescription", run.CurrentLine);

            var other = NewSession();
            var run2 = other.StartDialogue("dialogue.grandma.invitation"); run2.Choose("tell");
            StringAssert.DoesNotContain("prescription", run2.CurrentLine);
        }

        [Test]
        public void DialogueEffectsApplyOnceEvenWhenRepeated()
        {
            var s = NewSession();
            Talk(s, "dialogue.act1.nia_sidewalk", "sorry", "ok", "promise", "ok");
            int a = s.Social.Get("npc.nia", "player").Affection;
            Talk(s, "dialogue.act1.nia_sidewalk", "sorry", "ok", "promise", "ok");
            Assert.AreEqual(a, s.Social.Get("npc.nia", "player").Affection);
        }

        [Test]
        public void ConditionalOptionsHideUntilRequirementsMet()
        {
            var s = NewSession();
            var tone = s.StartDialogue("dialogue.tone.studio");
            Assert.IsFalse(tone.AvailableOptions().Any(o => o.Id == "record"));
            StringAssert.Contains("Rell", tone.CurrentLine);
            var lou = s.StartDialogue("dialogue.act1.lou_shop");
            Assert.IsFalse(lou.AvailableOptions().Any(o => o.Id == "marcus"), "Lou only brings Marcus up once you've asked");
            s.Story.TrySet("act1.lou.asked_about_marcus");
            Assert.IsTrue(s.StartDialogue("dialogue.act1.lou_shop").AvailableOptions().Any(o => o.Id == "marcus"));
        }

        [Test]
        public void SaveLoadPreservesMissionsBranchesMoneyRelationshipsAndDedupe()
        {
            var s = ToFirstRecording();
            Talk(s, "dialogue.rell.confrontation", "stand", "ok");
            s.Clock.Advance(125);
            s.Position.X = 12.5f; s.Player.StageName = "Lil Southside";

            var storage = new InMemorySaveStorage();
            var saves = GameSession.CreateSaveManager(storage);
            saves.Save("manual_0", s.Capture("test"));

            var loaded = saves.Load("manual_0");
            Assert.AreEqual(LoadOutcome.Loaded, loaded.Outcome, loaded.Message);
            var r = NewSession();
            r.Restore(loaded.Data);

            Assert.AreEqual(s.Bank.PersonalTotal(), r.Bank.PersonalTotal());
            Assert.AreEqual(s.Clock.TotalMinutes, r.Clock.TotalMinutes);
            Assert.AreEqual("stand_ground", r.Missions.Progress(Recording).ChosenBranch);
            Assert.AreEqual(MissionStatus.Active, r.Missions.Status(Recording));
            Assert.AreEqual(MissionStatus.Completed, r.Missions.Status(M2));
            Assert.AreEqual(s.Social.Get("npc.rell", "player").Respect, r.Social.Get("npc.rell", "player").Respect);
            Assert.AreEqual(s.Social.Get("npc.nia", "player").Affection, r.Social.Get("npc.nia", "player").Affection);
            Assert.AreEqual(s.Reputation.Get(FaceCardAttribute.Respect), r.Reputation.Get(FaceCardAttribute.Respect));
            Assert.AreEqual("Lil Southside", r.Player.StageName);
            Assert.AreEqual(12.5f, r.Position.X);
            Assert.AreEqual(s.Random.State, r.Random.State);

            // Rewards and scene effects already granted before the save stay granted (and are not granted twice) after it.
            long money = r.Bank.PersonalTotal();
            int friendship = r.Social.Get("npc.darius", "player").Friendship;
            r.Missions.Start(M2);
            Assert.AreEqual(money, r.Bank.PersonalTotal());
            Assert.AreEqual(friendship, r.Social.Get("npc.darius", "player").Friendship);
            Assert.AreEqual(MissionActionResult.AlreadyChosen, r.Missions.ChooseBranch(Recording, "talk"));

            Talk(r, "dialogue.tone.studio", "record", "thanks");
            Assert.AreEqual(MissionStatus.Completed, r.Missions.Status(Recording));
        }

        [Test]
        public void SessionSaveSurvivesCorruptionViaBackup()
        {
            var s = NewSession();
            var storage = new InMemorySaveStorage();
            var saves = GameSession.CreateSaveManager(storage);
            saves.Save("autosave_0", s.Capture());
            Scene(s, "cs.act1.m01_opening");
            saves.Save("autosave_0", s.Capture());
            storage.CorruptPrimary("autosave_0", storage.Read("autosave_0").Substring(0, 200));
            var r = saves.Load("autosave_0");
            Assert.AreEqual(LoadOutcome.RecoveredFromBackup, r.Outcome);
        }

        // ------------------------------------------------------------------ side content after Mission 3

        [Test]
        public void PorchLightsJuniorShakedownThenBladeLearnsXaviersName()
        {
            var s = NewSession();
            var rules = TestRules.Rules(s);
            Assert.AreEqual(MissionStatus.Locked, s.Missions.Status(Porch));
            PlayAct1Opening(s);
            Assert.AreEqual(MissionStatus.Active, s.Missions.Status(Porch), "Porch Lights opens after Mission 3");

            for (int i = 0; i < 1200 && !s.LivingWorld.IsAt("npc.junior", "location.southside.tate_house"); i++) s.TickWorld(1f, 0, 0);
            Assert.IsTrue(s.LivingWorld.IsAt("npc.junior", "location.southside.tate_house"));
            s.ReportTrigger("location.southside.tate_house");
            Assert.AreEqual("dialogue.junior.shakedown", rules.Choose(s, "npc.junior").DialogueId);
            Assert.AreEqual("fighter.junior", Talk(s, "dialogue.junior.shakedown", "respect", "refuse"));
            Assert.AreEqual("fighter.junior", rules.Choose(s, "npc.junior").FightId);

            s.OnFightCompleted(Lose("fighter.junior"), "fighter.junior", VenueType.Street, "location.southside.tate_house", new[] { "npc.tate" });
            Assert.AreEqual(MissionStatus.Active, s.Missions.Status(Porch));
            Assert.AreEqual("fighter.junior", rules.Choose(s, "npc.junior").FightId);
            s.OnFightCompleted(Win("fighter.junior"), "fighter.junior", VenueType.Street, "location.southside.tate_house", new[] { "npc.tate" });

            for (int i = 0; i < 1200 && !s.LivingWorld.IsAt("npc.blade", "location.southside.tate_house"); i++) s.TickWorld(1f, 0, 0);
            Assert.IsTrue(s.LivingWorld.IsAt("npc.blade", "location.southside.tate_house"), "Blade drives over from The Yard");
            Assert.AreEqual("dialogue.blade.porch", rules.Choose(s, "npc.blade").DialogueId);
            Talk(s, "dialogue.blade.porch", "who", "xavier", "ok");
            Assert.AreEqual(MissionStatus.Completed, s.Missions.Status(Porch));
            Assert.IsTrue(s.Story.Has("ch1.blade_met"));
            StringAssert.Contains("Tell Ruth I said thank you", rules.Choose(s, "npc.tate").Bark);
        }

        [Test]
        public void SparDayWithDreAfterMissionThree()
        {
            var s = NewSession();
            var rules = TestRules.Rules(s);
            Assert.IsNull(rules.Choose(s, "npc.dre").DialogueId, "Dre only says hello before Spar Day");
            PlayAct1Opening(s);
            Assert.AreEqual("dialogue.side.dre_spar", rules.Choose(s, "npc.dre").DialogueId);
            Talk(s, "dialogue.side.dre_spar", "darius", "go");
            s.ReportTrigger("location.southside.community_gym");
            Assert.AreEqual("fighter.dre", rules.Choose(s, "npc.dre").FightId);
            s.ReportTrigger("combat.tutorial.blocked");
            s.OnFightCompleted(Win("fighter.dre"), "fighter.dre", VenueType.Sanctioned, "location.southside.community_gym", null);
            Assert.AreEqual(MissionStatus.Completed, s.Missions.Status(SparDay));
            var after = rules.Choose(s, "npc.dre");
            Assert.IsNull(after.DialogueId, "no replaying the invitation (BUG-022)");
            StringAssert.Contains("Wings on me", after.Bark);
        }

        [Test]
        public void RetiredChapterOneStillPlaysBehindItsTestFlag()
        {
            var s = LegacySession();
            Assert.AreEqual(MissionStatus.Active, s.Missions.Status(LegacyHome));
            Assert.AreEqual(MissionStatus.Locked, s.Missions.Status(M1), "v1.0 Mission 1 stays off in the legacy start");
            Assert.IsNull(s.Cinematics.Next(new string[0]));
            s.ReportTrigger("location.southside.grandma_house");
            Talk(s, "dialogue.grandma.welcome", "respect", "photo", "ok");
            Assert.AreEqual(MissionStatus.Completed, s.Missions.Status(LegacyHome));
            Assert.AreEqual(MissionStatus.Active, s.Missions.Status("mission.ch1.southside_stories"));
        }
    }
}
