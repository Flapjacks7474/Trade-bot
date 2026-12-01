# Test Results

## Run 2026-12-01: opening + Missions 1-3 (South Side Stories v1.0) in Unity

| Item | Value |
|---|---|
| Editor | Unity 6000.3.29f1 (6.3 LTS), Windows, DX11, opened as a second editor next to Chris's project |
| Compile | 0 errors, 0 new warnings: the cinematic system (`Cinematics.cs`, `CinematicPlayer.cs`) compiled first time |
| EditMode suite | First run **124 passed, 43 failed**: 42 from one data error (BUG-029) and 1 from BUG-030. Second run 165/167: BUG-031, plus one test that expected the wrong refusal (after paying Malik the mission is over, so a second choice is "not active", not "already chosen"; the test now checks the choice can't change). Final: **167 passed, 0 failed, 0 skipped** |
| Act 1 autoplay | FFTS > Autoplay Chapter 1 plays the opening and Missions 1-3 in the live scene: 13 scenes at 4x speed (96 frames saved, one per shot), dialogue choices, the Malik fight, the side missions unlocking and Goldie's free-roam line. First run: 1 bug (BUG-032). Final runs: **PASS, no bugs, 0 Console warnings** |
| Frame review | Every shot's frame checked by eye; framing problems fixed in the player (BUG-033); a few close-ups left for the character pass (BUG-034) |
| Not covered | Hand play (controls, fight feel, reading speed of subtitles), the Malik rematch scene in the live scene (covered by EditMode test only), the "pay" and "let Lou handle it" standoff outcomes in the live scene (EditMode only) |

## Run 2026-11-28 — first runs inside Unity 6.3 LTS (Omar's PC)

| Item | Value |
|---|---|
| Editor | Unity 6000.3.29f1 (6.3 LTS), Windows, DX11 |
| Compile | 0 errors after BUG-019 (Input System 1.20.1 parameter rename) |
| EditMode suite | FFTS > Run EditMode Tests → **156 passed, 0 failed, 0 skipped** (`Logs/ffts_tests.txt`). First Unity run of all C# tests, including `StyleTests`, `AppearanceTests` and the Porch Lights test; 3 new tests added from playthrough bugs |
| Chapter 1 autoplay | FFTS > Autoplay Chapter 1 (`ChapterAutopilot`) → second run: 8/8 missions completed (6 main, Porch Lights, Grandma's Errand), story reaches Chapter 2, 0 Console errors. Third run, after the last fixes: no bugs and no Console errors through First Recording, then the AI lost to Brick three times. Bugs found over three runs: 8 fixed (BUG-019 to BUG-026). Open: BUG-027 (waiting for story NPCs), BUG-028 (third run: the Expert AI lost to Brick three times, so Prove Yourself and The Invitation did not finish that run) |
| JS rule suite | `node --test tests/*.test.mjs` → 29 passed, 0 failed (data changes checked against the reference build) |
| Not covered | Hand play (controls, camera, fight feel), driving and racing in the editor, a Windows player build |

## Run 2026-11-11 — fighting styles, hybrids, customisation, art pipeline

| Item | Value |
|---|---|
| JS rule suite | `cd WebPrototype && node --test tests/*.test.mjs` → **28 passed, 0 failed** (9 existing + 11 style + 8 appearance) |
| C# simulation suite | **Not run.** This session had no .NET SDK and no network for installing one. 17 new EditMode tests (`StyleTests`, `AppearanceTests`) are written but **not compiled**; the previous 134 were not re-run. **Run `Tools/run-tests.sh` first.** |
| Unity editor | **Not available. Not run inside Unity.** `FighterAnimator.cs` and the `FightDirector` changes are uncompiled. |
| Blender 5.2.3 (owner's PC) | `ffts_fight_rig.py` ran: 16 styles, 252 actions, 0 missing templates. Export verified by parsing the GLB: 252 uniquely named clips, 22 joints, durations match frame data (e.g. `anim.street.jab` 17 frames = 5+2+10). |
| Storyboard Pro 27.1 (owner's PC) | `ffts_build_fight_boards.js` ran: **191 scenes in 16 sequences, 0 issues**, images confirmed in panels. |

Balance (AI round robin, `styles.test.mjs`): Street 0.35 · Boxing 0.41 · Judo 0.35 · Karate 0.56 · Kickboxing 0.69 · Kung Fu 0.52 ·
MMA 0.46 · Muay Thai 0.57 · Taekwondo 0.69 · Wrestling 0.41 (bounds 0.25-0.75).

## Run 2026-11-07 (later) — simulation suite, Milestone 5 added

| Item | Value |
|---|---|
| Command | `Tools/run-tests.sh` |
| Environment | Linux container, .NET SDK 8.0.133, NUnit 3.14 |
| Simulation compiled as | netstandard2.1, C# 9, warnings as errors (0/0) |
| Result | **134 passed, 0 failed, 0 skipped** (14 new for NPC schedules, travel, tiers, personalities, time-aware dialogue) |
| Unity runtime compile check | 0 errors, 1 expected warning (CS0649) |
| Unity editor | **Not available — not run inside Unity** |

| Test | Result |
|---|---|
| AcceleratesTowardButNotPastTopSpeed | Passed |
| AiAdaptsToRepeatedHeavySpam | Passed |
| AiCannotReactFasterThanItsReactionTime | Passed |
| AiDefeatsPassiveOpponent("fighter.brick") | Passed |
| AiDefeatsPassiveOpponent("fighter.rell") | Passed |
| AiNeverExceedsItsCarsRealTopSpeed | Passed |
| AiRacersFinishTheCourseWithinTheLimit | Passed |
| AiVersusAiFightsAlwaysResolve | Passed |
| AllShippedContentValidatesAndCrossReferences | Passed |
| AutosaveRotatesSlots | Passed |
| BankStateRoundTripsAndKeepsDedupe | Passed |
| BlockingDrainsStaminaUntilGuardBreak | Passed |
| BrakeHeldWhenStoppedReversesWithLimit | Passed |
| BrakingStopsFasterThanCoasting | Passed |
| BranchChoiceIsLockedAndOnlyItsObjectivesCount | Passed |
| BreakawayEscapesLongCombo | Passed |
| BuyDriveRaceSaveLoadThroughTheSession | Passed |
| BuyingChargesOnceAndParksAtHome | Passed |
| CannotBuyWithoutMoneyOrSpaceOrWhereNotSold | Passed |
| CannotEnterBrokeOrWreckedOrWithoutACar | Passed |
| ChairmanRevealIsBlockedBeforeChapterSevenMission | Passed |
| ChapterOneStoryNpcsReachTheirPinsFromAnyHour | Passed |
| ChaptersOnlyMoveForward | Passed |
| CheckpointsOnlyCountInOrder | Passed |
| ClassesFeelDifferent | Passed |
| ClockSegmentsAndEvents | Passed |
| ConditionalOptionsHideUntilRequirementsMet | Passed |
| ContentCrossCheckCoversRacesAndGarages | Passed |
| CorruptPrimaryFallsBackToBackup | Passed |
| CorruptWithoutBackupIsReportedNotLoaded | Passed |
| CountdownHoldsEveryoneThenGo | Passed |
| CounterStanceBeatsHeavyThenCounterHeavySignatureRoute | Passed |
| CrossCheckCatchesUnreachableTriggers | Passed |
| DeniedFinisherReportsReason | Passed |
| DialogueEffectsApplyOnceEvenWhenRepeated | Passed |
| DodgeAvoidsAttackDuringInvulnerability | Passed |
| DreMovesFromCourtsToGymAfterAgreeingToSpar | Passed |
| DriversAreFasterThanWalkers | Passed |
| DrivingIsDeterministic | Passed |
| DuplicateIdempotencyKeyNeverPostsTwice | Passed |
| EightDistrictsFiveCrewsAndCastingGateDefaultsClosed | Passed |
| EntryFeePurseAndFirstWinBonusPayCorrectlyOnce | Passed |
| EnvironmentalThrowNearWallDealsMoreDamage | Passed |
| EventBusDeliversUnsubscribesAndIsolatesFailures | Passed |
| EventBusDetectsEventLoops | Passed |
| EveryButtonActionHasAMask | Passed |
| EveryRaceCheckpointSitsOnAsphalt | Passed |
| FarAwayNpcsUpdateLessOftenButCoverTheSameGround | Passed |
| FileStorageWritesAtomicallyWithBackup | Passed |
| FinisherDefeatsWeakenedOpponent | Passed |
| FinisherRequiresMomentumVulnerabilityAndRange | Passed |
| FullChapterOnePlaythroughReachesChapterTwo | Passed |
| GarageStateRoundTripsThroughJson | Passed |
| GrappleBeatsBlockAndThrowKnocksDown | Passed |
| GroundAttackOnlyHitsDownedOpponent | Passed |
| HandbrakeCreatesMoreDriftThanSteeringAlone | Passed |
| HeldBlockBlocksStrikeAndTakesOnlyChip | Passed |
| HeldNpcsStopUntilReleased | Passed |
| HigherDifficultyWinsMoreOften | Passed |
| HitstunDecayPreventsInfiniteLightSpam | Passed |
| IdRulesRejectBadIdsAndRegistryCatchesDuplicates | Passed |
| ImpactsDamageAndHeavyDamageSlowsTheCar | Passed |
| InputEdgesAndRebinding | Passed |
| InputMapperPrioritisesAndOrientsMovement | Passed |
| InsufficientFundsAndInvalidRequestsAreRejectedWithoutSideEffects | Passed |
| InteractionSelectorPrefersInFrontPriorityAndRange | Passed |
| KeyboardAndPadMapToDriveControls | Passed |
| KnockdownRecoversAndQuickRiseIsFaster | Passed |
| KnockoutEndsFightAndTimeDecisionWorks | Passed |
| LightAttackHitsAndDealsDamage | Passed |
| LightHeavyKickRouteEndsInKnockdown | Passed |
| LightLightHeavyComboLandsThreeHitsWithDamageScaling | Passed |
| LosingAFightFailsThenRetriesFromCheckpoint | Passed |
| LowGripSurfaceSlidesMore | Passed |
| MashingEscapesTheClinch | Passed |
| MemoryChangesAttitudeUntilResolved | Passed |
| MigrationsUpgradeOldSaves | Passed |
| MissionOneStartsAutomaticallyAndOthersAreLocked | Passed |
| MovesetCombinesUpToThreeStyles | Passed |
| NewerSaveVersionIsRefused | Passed |
| NitrousExceedsNormalTopSpeedThenRunsOutAndBleedsDown | Passed |
| NoNitrousWithoutTheKit | Passed |
| NpcPositionsSurviveSaveAndLoadMidTrip | Passed |
| NpcsTravelContinuouslyAndNeverTeleport | Passed |
| OnlyWitnessesKnowAnEvent | Passed |
| OpponentsHaveDistinctFightingBehaviour | Passed |
| OptionalMissionChangesLaterDialogueAndCostsMoney | Passed |
| PayUsesCashThenCheckingAndIsIdempotent | Passed |
| PersonalitiesAreLoadedAndShapeReactions | Passed |
| PersonalityChangesReactionToTheSameThreat | Passed |
| PresetsChangeAssistsNotTopSpeed | Passed |
| ProfilesCoverEveryHourOfTheWeek | Passed |
| RacingStateRoundTripsAndStillBlocksDoublePay | Passed |
| RandomIsDeterministicAndRestorable | Passed |
| RankRisesWithPoints | Passed |
| ReplayNeverDuplicatesRewardsOrRewritesChoices | Passed |
| RetrieveDriveStoreRepairCycle | Passed |
| ReversalRequiresMomentumAndSwapsRoles | Passed |
| RoadGraphConnectsTheDistrictAndRoutesStayOnRoads | Passed |
| RoadsAreAsphaltAndGrassIsNot | Passed |
| RoundTripInMemory | Passed |
| RoutinesFollowTheClock | Passed |
| RulesFileValidates | Passed |
| RumorsNeedASourceAndDegrade | Passed |
| SameFightMovesFaceCardAndPublicImageDifferently | Passed |
| SaveLoadPreservesMissionsBranchesMoneyRelationshipsAndDedupe | Passed |
| SellingPaysResaleOnceAndRemovesTheCar | Passed |
| SessionSaveSurvivesCorruptionViaBackup | Passed |
| ShippedCombatDataIsValid | Passed |
| ShippedRaceDataIsValid | Passed |
| ShippedVehicleDataIsValid | Passed |
| SimulationIsDeterministic | Passed |
| SkillMatters | Passed |
| SleepingGrandmaBarksButStoryStillWorks | Passed |
| SocialStateRoundTrips | Passed |
| SouthsideHasEveryRequiredSliceLocation | Passed |
| StaminaPreventsEndlessHeavies | Passed |
| SteeringNeedsSpeedAndTurnsTheCar | Passed |
| StoryPinsOutrankRoutines | Passed |
| StrikeBeatsGrappleOnSameTick | Passed |
| TalkingToNpcsFollowsMissionState | Passed |
| TemperAmplifiesResentment | Passed |
| TimeLimitDnfRanksPlayerLast | Passed |
| TimedBlockParriesIntoCounter | Passed |
| TransfersAndBusinessMoneyStaySeparate | Passed |
| UpgradesChangeEffectiveStats | Passed |
| UpgradesRespectSlotsAndPayOnce | Passed |
| ValidationCatchesDuplicatesBadStatsAndMissingPrefabs | Passed |
| ValidationCatchesScheduleGapsAndUnknownPlaces | Passed |
| ValidationRejectsDuplicateIdsBadStatsAndCycles | Passed |
| ValuesClampTo0To100 | Passed |
| WantsTriggerOnlyForUnfinishedLiveObjectives | Passed |
| WitnessesComeFromWhoIsActuallyNearby | Passed |
| WreckedCarsMustBeRecoveredAndRepaired | Passed |

## Earlier run 2026-11-07 — Milestone 4: 120 passed, 0 failed (superseded above)

## Run 2026-11-07 — Unity runtime layer compile check (outside Unity)

| Item | Value |
|---|---|
| Command | `dotnet build Tools/UnityCompileCheck -p:UnityManagedDir=<UnityEngine.Modules 2021.3.33 lib/net45>` |
| Scope | `Assets/_Project/Scripts/Runtime/**/*.cs` incl. new `Runtime/Driving/*` |
| Result | **0 errors, 1 warning** (CS0649 on a serialized field; expected). One error (missing `using System.Linq`) was caught and fixed before this run |
| Not covered | Input System code, Editor scripts, Unity 6.3-only APIs |

## Earlier run 2026-11-03
82 passed, 0 failed (foundation). Superseded by the run above.

## Race behaviour probe (diagnostic, not a kept test)
Pecan Street Sprint, 3 seeds, test driver at skill 0.8 in the Magnolia Cruiser: Rell (Kudzu RS, skill 0.7) won in 19.2 s
with top speed 136 km/h; test driver 21.5 s / 126 km/h; Deuce (skill 0.45) still on course. Course ≈520 m.

## Builds
No player build has been made. No build is claimed.
