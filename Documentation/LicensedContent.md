# Licensed Content Configuration

Decision (Omar, 2026-11-28): build and ship around **original characters**. Keep the real-artist version as a separate,
optional **licensed configuration** that stays off unless permission is signed. See TD-020.

## The two configurations

| | Commercial (default) | Licensed (optional) |
|---|---|---|
| Crew leaders | Goldie, Verde, Blade, Blueprint, Two Rings (original; profiles in `CharacterDatabase.md`) | Future, Young Thug, 21 Savage, Lil Baby, 2 Chainz (Omar's creative inspiration) |
| Names on screen | Original names | Artist names, per leader, only where rights are cleared |
| Faces, bodies, voices | Original models and voice actors | Approved likeness scans/models and the artist's own voice, only as the agreement allows |
| Music | Original or properly licensed tracks only | Artist tracks only with master + publishing licenses |
| Supporting roster | Original characters | The casting proposal in `CharacterDatabase.md` (design note only) |
| Status | **Active** | **Inactive.** All five `LikenessRightsCleared` flags are `false` |

## How it works today
- `crews.json` → each `Leader` has `CastingReference` (the artist), `PlaceholderName` (the original leader) and
  `LikenessRightsCleared`.
- `CastingInfo.DisplayName` (`Simulation/Crews/CrewData.cs`) shows the artist only when `LikenessRightsCleared` is true; otherwise the original name.
  A test fails the build if any shipped crew has the flag set (TD-013).
- The original leaders have their own fighter entries (`fighter.goldie` … `fighter.two_rings`) and looks
  (`look.goldie` … `look.two_rings`). These are the commercial characters, not stand-ins.

## Rules
1. Never ship, market or trailer a real artist's name, face, likeness, voice, signature, logo or music without a signed
   agreement on file (ASSET_REGISTER.md lists what is cleared).
2. Original leaders must not copy an inspiration artist's face, tattoos, hairstyle, signature jewelry, catchphrases,
   ad-libs or logos. Character artists work from the profiles in `CharacterDatabase.md`, never from photos of the artists.
3. One cleared artist does not clear another. Each leader switches independently.
4. Deceased artists need estate approval; anyone with sensitive legal history needs editorial review first.

## What switching a leader on would need
- A written agreement with the artist (and label/estate where relevant) covering name, likeness, voice, music,
  marketing use, platforms, territories, term and approvals. A games/entertainment lawyer should draft or review it.
- Likeness capture (photo scan or approved model), voice sessions, and the artist's approval of the final model.
- Then: set that leader's `LikenessRightsCleared` to `true`, log the agreement in ASSET_REGISTER.md, swap the model and
  voice set for that leader, and update the TD-013 test to list exactly which leaders are cleared.

## Proposed hardening (awaiting Omar's approval)
- **Keep artist names out of the commercial build entirely.** Today the artist names sit in `crews.json`, which ships
  inside the game data even though they never appear on screen; data-miners would find them. Proposal: move
  `CastingReference` into `Assets/_Project/Data/Licensed/crew_casting.json`, which only a licensed build includes.
- ~~**Original crew names for the commercial build.**~~ Settled 2026-11-30 by Omar's own story, South Side Stories v1.0:
  the Southside Syndicate, the East Ridge Collective, the West End Reapers, the Downtown Circle and the Heights
  Organization (CHG-002 in StoryBible.md). The old names that echoed the artists' labels are gone from the data.
