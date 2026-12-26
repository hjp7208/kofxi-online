2026-12-27 KOF XI Online / hjp7208: SPR01 local references (851), see ../BUNDLE-NOTICE.md. Existing grants retained.

# QR Patch v0.3.3 · P0-8 · Offline review

Copyright ATG, [KOF XI Mad Gear Edition](https://github.com/ATG213/KOFXI-Mad-Gear-Edition). The QR selection in selective.json and the adapted QR builder are covered, within the applicable grants, by [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/legalcode.en). Preserve credit, license and warranty notices, modification history and source links. Noncommercial sharing only under the same terms. See LICENSE-ATG.txt, LICENSE and ../PROVENANCE-KO.md. No endorsement or permission for game content is implied.

Changes by KOF XI Online / hjp7208 for the offline build. We selected the data needed by the QR practice, combo support and Arcade Yuri paths, including three menu pages. The selection is bound to the Japanese input. Comparison data comes from the local disc, checked against digests. Unrelated modes and the full upstream table are excluded. Upstream file SHA-256 df495c16bf73bd4fdc241db16fb130d28f35e91efc120cda6bc107b92290afac. The MIT Windows driver now takes a single disc input. Node.js is included under its own terms in NODE-LICENSE.rtf. All prior changes and third-party credits below remain relevant.

Earlier revision P0-7-7. VS references cover 29 more bytes, including 2 shared with 36 symbolic bytes in vs-hooks.cjs (same adaptation terms). The remaining 34 are generated from symbolic source. The standalone Windows UI is MIT. Node.js v26.13.0 has separate notices in NODE-LICENSE.rtf. See ../HOLD.md.

# Local reconstruction revision · 2026-12-26 · HOLD

This directory is an internal offline patch candidate. For release status see ../HOLD.md. Retain this notice, CHARACTERS.md and all license files. Earlier references below to patch.json and the Windows application describe earlier forms. This revision adds a new independent Windows GUI. No patch.json is included.

- The standalone driver, I/O and application engine (apply.cjs, io.cjs, mit-ops.cjs) retain their MIT notice in LICENSE-MIT. Copyright (c) 2026 hjp7208. Historical project grants remain in effect.
- The integrated adaptation including recipe.json, recipe.cjs, origin.cjs, atlas.cjs, composite.cjs and encode.cjs retains CC BY-NC-SA 4.0 to the extent of the applicable grants. Credit the creators, preserve notices and the license link, identify changes, restrict use to noncommercial purposes and share adaptations under the same terms. See LICENSE and LICENSE-ATG.txt. No endorsement is implied.
- This revision replaces 15 direct bytes with local disc references, 65 sprite helper bytes and 19 position bytes with ATG table references, and 9 relocated bytes with address calculations. It derives 83 directional mapping bytes and 72 tile coordinate bytes from rules. No new game behaviour is intended.
- [Character credits and traceability](CHARACTERS.md) include PS2Native/R7, project Japanese builders and LICENSE-PS2NATIVE-MIT.txt. The local reference tree is identified by hashes, without asserting an unverified upstream commit or authorship of local additions.
- The upstream PS2 v1.7 source for this selection is source/toolkit/gfx_hacks.json at commit 368f8d744b3efc8d362c41ad0bb7957aed78c465. The original table is not shipped or required by the end user. The Vans permission statement below is attributed to ATG in LICENSE-ATG.txt. No broader sublicense is asserted.
- No GPL launcher, PCSX2 runtime, third-party toolkit, original game image, BIOS or complete graphics pages are included.

## Retained historical notices

# Provenance and rights

## v0.3.3 private candidate

QUICK RESET adaptation by the KOF XI Online project, based on its personal Practice v3 mapping and ATG’s MGE PS2 v1.7 quick reset. We changed direction decoding, added swapped center and stored the last preset in volatile memory with an invalid-index fallback. The integrated adaptation remains under CC BY-NC-SA 4.0. The original credits and change notices below apply.

The TEAM VS rematch change belongs to the project menu and selects the existing in-game team portraits for leaderless teams.

The integrated patch (historical patch.json) is licensed under [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/legalcode.en). Independent applicators and original documentation remain [MIT](LICENSE-MIT), Copyright (c) 2026 hjp7208. See [LICENSE](LICENSE).

Copyright ATG, [KOF XI Mad Gear Edition](https://github.com/ATG213/KOFXI-Mad-Gear-Edition), PS2 v1.7, [upstream license](https://github.com/ATG213/KOFXI-Mad-Gear-Edition/blob/368f8d744b3efc8d362c41ad0bb7957aed78c465/LICENSE). We adapted the practice feature, required combo routines and Arcade Yuri records from source/toolkit/gfx_hacks.json. We chained the project rematch presentation to the practice drawer, omitted the global DISPLAY option, disabled extra match readouts, routed UKEMI saves to the original copy routine and ported the r2 INPUT loader and icon fixes. We relocated the practice order-reset helpers and their state to preserve VS menu text and team selection. Combo Trials, the MGE rematch shortcut, logos, theme and unlock changes are excluded.

The HIT BOX drawer uses [Vans’ work](https://github.com/vans1belmont/kofxi-international), modified by ATG with permission under CC BY-NC-SA 4.0. Colours and draw order follow [odabugs](https://github.com/odabugs). No endorsement is implied.

## Release history

The title format is **KOF XI Japanese PS2 Bugfix Patch v0.3.N**. The last number counts published builds from zero. Existing tags and download URLs stay the same.

| Version | Original title | Release tag |
| --- | --- | --- |
| v0.3.0 | Initial Release | [initial-release](https://github.com/hjp7208/kofxi-jp-bugfix-patch/releases/tag/initial-release) |
| v0.3.1 | REMATCH Order Update | [rematch-order-update](https://github.com/hjp7208/kofxi-jp-bugfix-patch/releases/tag/rematch-order-update) |
| v0.3.2 | REMATCH Order BGM Update | [rematch-order-bgm](https://github.com/hjp7208/kofxi-jp-bugfix-patch/releases/tag/rematch-order-bgm) |

The historical inventory lists the v0.3.3 test package. The previous public archives are unchanged.

## Distributed implementation

- apply.cjs is the project's narrow offline applicator, adapted from its rematch-credits and Japanese character builders. Its original provenance comment is retained. It uses Node.js built-in modules for hashing, exclusive copying and scoped transformations; no external toolkit is bundled.
- patch.json contains the project's Japanese adaptation of the existing PS2Native/R7 19 character fixes and the project's VS result-menu implementation. These origins are retained rather than claiming the work was newly created for this release.
- The VS menu combines the existing project UI and selection logic with the independently written original-Japanese transition/capture adapter. The MGE-dependent route wrapper, quick-rematch records and MGE rematch code are excluded. Original game addresses and transition contracts are observations of SNK's game, not newly invented game behavior.
- Required original records for EX Kyo relocation are read from the user's own ISO. A complete UNI resource or original game image is not bundled. The MIT grant does not confer ownership of original game data or rights to redistribute it.

## References and development tools

Development also used KOF XI Mad Gear Edition as a reference and its ISO-reading tooling in the build chain: https://github.com/ATG213/KOFXI-Mad-Gear-Edition (ps2-v1.6.1, commit 60fdad4e6b33f0b2f919f7c0144012e397d2ec1c). Those development tools are not distributed in this package.

This revision bundles Node.js v26.13.0 for Windows x64. PCSX2 is separate. Their respective rights and licenses remain with their authors.

## Game rights and validation

THE KING OF FIGHTERS XI and its original data, graphics and music belong to SNK. This is an unofficial fan project, not affiliated with SNK. No game, BIOS, complete ISO, extracted game assets, emulator or save files are distributed. The project MIT license grants no rights to those materials.

See [VALIDATION.md](../VALIDATION.md) for the existing verification scope and limitations. The project rematch code and Windows Forms applicator are retained from the earlier private build.

The order-music fade uses a short routine copied locally from the verified original disc and modified during application. The distribution describes that transformation and contains no music recording.
