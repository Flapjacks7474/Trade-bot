# FIGHT FOR THE SOUTH

> *Nobody owns the South. Until somebody earns it.*

Open-world Southern hip-hop action RPG set in **Finess City**, combining street fighting, a music career,
racing, business ownership, crew politics and a branching family story. **Engine: Unity 6.3 LTS (URP). Platform: PC only (desktops and laptops).**
You play **Xavier Omari Hayes, "XOmeezie"**.

> **2026-11-28 — Unity is the one official project (TD-021).** `Unreal/` and `WebPrototype/` are reference-only: kept for
> their code, assets and ideas, no longer kept in sync. The current goal is a polished Unity vertical slice — XOmeezie,
> one neighborhood (Southside), one crew encounter, one complete story mission. The plan, audit, costs and the changes
> awaiting approval are in the Master Plan doc; the repo copy of the decisions is in `Documentation/TECHNICAL_DECISIONS.md`
> (TD-019 to TD-021) and `Documentation/LicensedContent.md`.

**Current state:** foundation milestone. The gameplay rules ship in an engine-independent C# assembly with
an automated test suite (134 tests, all passing — see `Documentation/TEST_RESULTS.md`). A Unity
vertical-slice layer builds a graybox Southside from data. **The Unity project has not yet been opened in a Unity
editor**, so nothing here has been verified at runtime inside Unity. Read `Documentation/PROJECT_STATUS.md` first.

## Play it now

`WebPrototype/` builds a browser-playable version of Chapter 1 from the same content (see `WebPrototype/README.md`).
It is a reference build now, not the product.

## Repository layout

| Path | What it is |
|---|---|
| `Assets/_Project/Scripts/Simulation/` | `FFTS.Simulation` — all gameplay rules, no `UnityEngine` references (`noEngineReferences`) |
| `Assets/_Project/Scripts/Runtime/` | `FFTS.Runtime` — MonoBehaviours: input, player, camera, interaction, fight presentation, HUD, slice builder |
| `Assets/_Project/Scripts/Editor/` | `FFTS.Editor` — scene builder, URP setup, content validation, batch build |
| `Assets/_Project/Data/` | JSON content: missions, dialogue, moves, fighters, world layout, districts, crews |
| `Assets/_Project/Tests/EditMode/` | NUnit tests (run by Unity Test Runner **and** by `dotnet test`) |
| `Tests/DotNet/` | .NET projects that compile the simulation as netstandard2.1 / C# 9 and run the tests outside Unity |
| `Tools/` | `run-tests.sh`, Unity runtime compile-check project |
| `Documentation/` | Design, architecture, status, test results, decisions, limitations |

## Running the tests (no Unity needed)

```bash
# requires the .NET 8 SDK
Tools/run-tests.sh
```

## Opening in Unity

Tested with **Unity 6.3 LTS (6000.3.29f1)** on Windows (2026-11-28). The scene, URP assets, `.meta` files, ProjectSettings
and `Packages/packages-lock.json` are committed, so a fresh checkout opens as-is.

1. Add the folder in Unity Hub and open it with 6000.3.29f1. Package Manager restores the locked package versions.
2. Open `Assets/_Project/Scenes/Southside_Slice.unity` and press **Play**. (If it's missing or broken: **FFTS > Build Southside Slice Scene**.)
3. **FFTS > Run EditMode Tests** runs the whole C# suite and writes `Logs/ffts_tests.txt` (or use Window > General > Test Runner).
4. **FFTS > Autoplay Chapter 1** plays Chapter 1 through the live scene and writes `Logs/ffts_autoplay.txt`
   (BUG and WAIT lines) plus screenshots in `Logs/autoplay/`.
5. Console warnings and errors are also copied to `Logs/ffts_console.log`; **FFTS > Capture Main Camera** saves `Logs/ffts_view.png`.

Batch Windows build: `Unity -batchmode -quit -projectPath . -executeMethod FFTS.EditorTools.BuildScripts.BuildWindows`

## Controls (PC)

WASD move · Mouse camera · Shift sprint/dodge · E interact · J light · K heavy · I kick · L grapple ·
Space block (tap just before impact = parry-counter) · O counter stance · U finisher · T taunt · F5/F9 quicksave/quickload · F1 help.

Driving: W/S throttle/brake (S reverses when stopped) · A/D steer · Space handbrake · Shift nitrous (with kit) · C camera · E get out / park / start race.

## Licensing and likeness notice

Crew leaders are cast in the design documents as fictionalized versions of real artists. **No participation or
approval by any real person is implied or has been obtained.** In-game data shows original placeholder names
unless `LikenessRightsCleared` is set, and that must only happen with a signed agreement on file.
All music, art and audio must be original or properly licensed (`Documentation/ASSET_REGISTER.md`).

**License: all rights reserved** (`LICENSE`, decided by the owner on 2026-11-28). The repository is private. It was
public under an inherited GPL-3.0 license until that date; the new notice applies from then on.

---

### Previous README content (preserved)

This repository started as `Trade-bot`. Its original README contained only:

```
# Clone the template
git clone https://github.com/ai-trader-prod/final-deployment.git
cd final-deployment

# Create your new repo
gh repo create ai-trading-bot-prod --private --push --source .
```
