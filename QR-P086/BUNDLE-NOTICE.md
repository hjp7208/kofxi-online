# KOF XI Online v0.6.0-beta.1 · QR v0.3.3 · Pre-release candidate, not published

Only package notices and their manifests changed for beta.1. The engine, 851 local references, 11 unequal indices and upstream grants remain unchanged. HOLD.md records the current status. Earlier package labels and file counts below are historical. The current manifest covers 22 files and INCLUDED.sha256 covers 23.

# P086 SPR01 local references · 2026-12-27

KOF XI Online / hjp7208 adapted the Japanese menu reconstruction. Version 3 of selective.json replaces 851 supplied indices with offset and length references into the user's unmodified SPR00, preserving 11 unequal direct indices in the seven samples. No upstream license change. The integrated adaptation retains CC BY-NC-SA 4.0 within applicable grants. See engine/NOTICE.md and engine/LICENSE-ATG.txt. The original game is not licensed by these grants.

The following note describes the earlier subset. For this revision the pinned SHA256SUMS.txt lists 22 supplied files, INCLUDED.sha256 lists those and SHA256SUMS.txt. The earlier 30-file list and old selection are not supplied. The editable engine is here. The assembly directory contains revision tools, not game data. No standalone GUI or second Node is needed.


# Independent P086 subset · 2026-12-27

This folder contains the editable engine and selected adaptation data used by Setup. Keep the files, history, attribution, warranty disclaimers and links in engine/NOTICE.md, engine/CHARACTERS.md, PROVENANCE-KO.md and the accompanying licenses. HOLD.md describes internal review status. VALIDATION.md records the reference identities.

- KOF XI Online / hjp7208. The 2026-12-27 packaging change selects the CLI path, omits the standalone GUI, its sources and duplicate Node binary, and does not edit engine files or data. Earlier references to patch.json or bundled tools concern earlier or complete packages. The 30-entry SHA256SUMS.txt is the unchanged upstream reference required by Setup. INCLUDED.sha256 describes this subset except itself.
- apply.cjs, io.cjs and mit-ops.cjs retain MIT terms (engine/LICENSE-MIT). Preserve PS2Native credits to Samir Nuri and exoteric33 (engine/LICENSE-PS2NATIVE-MIT.txt).
- [ATG, KOF XI Mad Gear Edition](https://github.com/ATG213/KOFXI-Mad-Gear-Edition), PS2 v1.7, including the Vans HIT BOX and odabugs credits described in engine/NOTICE.md. Selection and adaptation for Japanese practice, combo, Arcade Yuri and three menu pages by KOF XI Online / hjp7208. See engine/LICENSE, engine/LICENSE-ATG.txt and [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/legalcode.en). Within applicable grants, preserve attribution, source, changes and notices, share noncommercially under the same license, and impose no additional restrictions or effective technological measures. No endorsement or game rights are implied.
- The independent engine can be used with Node.js 26.13.0 under its own terms (engine/NODE-LICENSE.rtf). The installer uses a separate process with apply.cjs --apply <input> <new-output> from engine. No BIOS input to that process. Never distribute the generated game image. No Microsoft CRT acceptance is required to access these files. CRT terms apply only to the five identified DLLs. CC adaptation terms do not govern the separate GPL/LGPL programs.
