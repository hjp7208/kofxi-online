# rights/BUILD-RIGHTS-KO.md · v0.6.0-beta.1 · Windows x64 (JP)

[English](#en) · [日本語](#ja) · [简体中文](#zh-cn) · [한국어](#ko)

<a name="en"></a>

## English

This guide covers the published pre-release. Names ending in `-KO` are retained for compatibility. Earlier labels and review notes record history. Original license texts and third-party notices govern their respective components.

Extract Source-Launcher.zip, Source-Core.zip and Source-Deps.zip together in a new short writable directory. Use the release ZIP’s Play/payload as read-only input. GitHub’s automatic source archive alone omits core and dependency inputs. Developer tools are listed below. Run builds serially. Keep PDBs, response files, objects, temporary files, logs and personal paths local. Review any hash mismatch before continuing. Rebuilding does not guarantee bit identity or online compatibility.

Windows x64 · Windows PowerShell · VS 2022 Build Tools · MSVC 14.44.35207 x64 · Windows SDK 10.0.26100.0 · Node.js 26 · Git for Windows · patch · tar · Ninja · CMake · Python 3.10+ · NASM

Check archives.json, 21 archives, four patches and 19 stages with InspectOnly. For a fresh SDK the build step uses an unused short drive-root subdirectory without spaces. Choose either the SDK script or the controlled sdk.ps1 workflow in REBUILD-KO.md. Do not run both in the same directory. Restore once to an empty location. Subsequent checks use --check. All 14 import hashes must match. Check options, compiler, exports and import records if they differ. Then follow the core BUILD-KO.md.

~~~powershell
.\sdk-recipe\BuildDeps.ps1 -Sources .\deps-sources -InspectOnly
.\sdk-recipe\BuildDeps.ps1 -Sources .\deps-sources -NewRoot C:\KxiDeps
node rights/restore-sdk.cjs core C:\KxiDeps\deps-inputs --restore
node rights/restore-sdk.cjs core C:\KxiDeps\deps-inputs --check
.\rights\qt.ps1 -Deps .\deps-sources -Runtime .\Play\payload\KOFXI-v06-QR-Order\runtime
~~~

Use qt.ps1 and qt.tsv for the five Qt DLLs and 16 plugins. GPL-3.0-only applies where offered and selected. Retain separate codec, font, compression and patent notices. A notice alone does not prove linkage. DLL7-KO.md covers the later seven-library relink. For the current SoundTouch and libiberty selection use VC26L-KO.md instead of the older LGPL 2.1 procedure.

For this distribution the project selected LGPL 3 under permitted later-version options for SoundTouch 2.3.3 and eligible GCC 13.2.0 libiberty inputs only. This does not convert them to ordinary GPL or remove earlier grants, exceptions or copyrights. See rights/inputs-v3.tsv, core/recipe.json and core/inputs.json. The three free source archives provide the library and application materials for rebuilding and relinking under GPL 3 §6 and LGPL 3 §4(d)(0). Personal modification and reverse engineering for debugging such modifications are permitted. Read KXI-NOTICES.txt or View all notices.

Build the unmodified core first. For an ABI-compatible SoundTouch implementation change, use the command below in a separate working copy. Replace b123 with the original build directory and choose an unused relink01. This recompiles 14 units (470–483) and links relink01/pcsx2-qt.exe. For libiberty or ABI changes use a full private rebuild. Review changes, update only affected core/inputs.json hashes and adjust core/recipe.json and dependent code as needed. Run core\build.cmd and pass the reviewed executable and hash to launcher/BUILD-APP-KO.md. Preserve original evidence. No publisher key is needed.

~~~powershell
.\rights\relink.cmd core b123 relink01
~~~

[QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · [SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

- QR-P086/SHA256SUMS.txt SHA-256 5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98
- Play/Setup.exe SHA-256 7e25749334454c4bcaf35d61096d14a61795e64ddaaf9bf000037e2e50ebad65
- Engine/node.exe (26.13.0 x64) SHA-256 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5
- pcsx2-qt.exe SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa

Historical record in the original language. Earlier filenames, release status, package counts, hashes and proposed policies apply to those revisions only.

<a name="ja"></a>

## 日本語

公開中のプレリリースの手引きです。互換性のためファイル名の `-KO` を残しています。旧版名や審査記録は当時のものです。各構成要素には元のライセンス本文と第三者の告知が適用されます。

新しい短い書き込み可能なパスに Source-Launcher.zip、Source-Core.zip、Source-Deps.zip を一緒に展開します。配布 ZIP の Play/payload は読み取り専用入力です。GitHub 自動生成ソースだけではコアと依存入力が不足します。下記の開発ツールで直列にビルドし、PDB、応答ファイル、オブジェクト、一時ファイル、ログ、個人パスは配布しません。ハッシュ不一致は確認してから進めます。ビット一致とオンライン互換性は保証されません。

Windows x64 · Windows PowerShell · VS 2022 Build Tools · MSVC 14.44.35207 x64 · Windows SDK 10.0.26100.0 · Node.js 26 · Git for Windows · patch · tar · Ninja · CMake · Python 3.10+ · NASM

InspectOnly で archives.json、21アーカイブ、4パッチ、19段階を確認します。SDK の新規構築にはドライブ直下の未使用で空白のない短いフォルダーを使います。SDK スクリプトか REBUILD-KO.md の sdk.ps1 経路の一方を選び、同じ場所で両方を実行しないでください。空の場所へ一度復元し、以降は --check で14個のハッシュを照合します。不一致ならオプション、コンパイラ、エクスポート、インポート記録を確認し、コアの BUILD-KO.md に進みます。

~~~powershell
.\sdk-recipe\BuildDeps.ps1 -Sources .\deps-sources -InspectOnly
.\sdk-recipe\BuildDeps.ps1 -Sources .\deps-sources -NewRoot C:\KxiDeps
node rights/restore-sdk.cjs core C:\KxiDeps\deps-inputs --restore
node rights/restore-sdk.cjs core C:\KxiDeps\deps-inputs --check
.\rights\qt.ps1 -Deps .\deps-sources -Runtime .\Play\payload\KOFXI-v06-QR-Order\runtime
~~~

Qt DLL 5個とプラグイン16個は qt.ps1 と qt.tsv で確認します。GPL-3.0-only は選択可能で採用した部分に限ります。コーデック、フォント、圧縮、特許の告知は独立して保持します。告知だけではリンクの証明になりません。後続の7ライブラリ再リンクは DLL7-KO.md、現行 SoundTouch と libiberty は旧 LGPL 2.1 手順に代えて VC26L-KO.md を参照してください。

今回の配布では後続版を選べる SoundTouch 2.3.3 と対象 GCC 13.2.0 libiberty 入力だけに LGPL 3 を選択しました。通常 GPL への変更や旧許諾、例外、著作権の削除ではありません。rights/inputs-v3.tsv、core/recipe.json、core/inputs.json を参照してください。GPL 3 第6条と LGPL 3 第4条(d)(0) に沿い、無料のソース3点にライブラリとアプリの再構築・再リンク資料を用意しています。個人用改変とそのデバッグのためのリバースエンジニアリングを認めます。KXI-NOTICES.txt または View all notices を参照してください。

先に未変更コアをビルドします。ABI 互換の SoundTouch 実装変更には別コピーで下記を使い、b123 を元のビルド先、relink01 を未使用の場所にします。14単位（470–483）を再コンパイルし relink01/pcsx2-qt.exe をリンクします。libiberty や ABI の変更は個人用の全体再構築が必要です。確認後 core/inputs.json の対象ハッシュのみ、必要に応じ core/recipe.json と依存コードを調整し、core\build.cmd を実行します。確認済み実行ファイルとハッシュを launcher/BUILD-APP-KO.md で使います。元の記録を保持します。発行者の鍵は不要です。

~~~powershell
.\rights\relink.cmd core b123 relink01
~~~

[QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · [SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

- QR-P086/SHA256SUMS.txt SHA-256 5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98
- Play/Setup.exe SHA-256 7e25749334454c4bcaf35d61096d14a61795e64ddaaf9bf000037e2e50ebad65
- Engine/node.exe (26.13.0 x64) SHA-256 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5
- pcsx2-qt.exe SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa

以下は原語の履歴です。以前のファイル名、公開状況、構成数、ハッシュ、方針案は当時の版に限ります。

<a name="zh-cn"></a>

## 简体中文

本文适用于已发布的预发行版。为兼容原有路径，保留文件名中的 `-KO`。旧版本名称和审核记录反映当时的情况。各组件以原始许可条款和第三方声明为准。

将 Source-Launcher.zip、Source-Core.zip、Source-Deps.zip 一起解压到新的可写短路径。只读使用发布安装包中的 Play/payload。GitHub 自动源码包不含全部核心和依赖输入。用以下开发工具串行构建。PDB、响应文件、对象、临时文件、日志和个人路径只留本地。哈希不符时先查明原因。重新构建不能保证逐位一致或联机兼容。

Windows x64 · Windows PowerShell · VS 2022 Build Tools · MSVC 14.44.35207 x64 · Windows SDK 10.0.26100.0 · Node.js 26 · Git for Windows · patch · tar · Ninja · CMake · Python 3.10+ · NASM

用 InspectOnly 检查 archives.json、21 个归档、4 个补丁和 19 个阶段。全新 SDK 构建使用盘符根目录下未占用且无空格的短目录。选择 SDK 脚本或 REBUILD-KO.md 中受控的 sdk.ps1 流程，不要在同一位置运行两者。首次恢复到空目录，以后用 --check 核对全部 14 个导入库哈希。不符时先检查选项、编译器、导出和导入记录。再按核心 BUILD-KO.md 操作。

~~~powershell
.\sdk-recipe\BuildDeps.ps1 -Sources .\deps-sources -InspectOnly
.\sdk-recipe\BuildDeps.ps1 -Sources .\deps-sources -NewRoot C:\KxiDeps
node rights/restore-sdk.cjs core C:\KxiDeps\deps-inputs --restore
node rights/restore-sdk.cjs core C:\KxiDeps\deps-inputs --check
.\rights\qt.ps1 -Deps .\deps-sources -Runtime .\Play\payload\KOFXI-v06-QR-Order\runtime
~~~

用 qt.ps1 和 qt.tsv 核对 5 个 Qt DLL 与 16 个插件。GPL-3.0-only 只适用于提供并选择此选项的部分。单独保留编解码器、字体、压缩和专利声明。声明本身不能证明已链接。后续七库重新链接见 DLL7-KO.md。SoundTouch 与 libiberty 现行选择请按 VC26L-KO.md，旧 LGPL 2.1 流程仅供追溯。

此次仅对允许选择后续版本的 SoundTouch 2.3.3 和适用的 GCC 13.2.0 libiberty 输入选择 LGPL 3。未改用普通 GPL，也不撤销旧许可、例外或版权。见 rights/inputs-v3.tsv、core/recipe.json 和 core/inputs.json。按 GPL 3 第6条及 LGPL 3 第4条(d)(0)，三个免费源码包提供重新构建和链接所需的库及应用程序材料。允许个人修改和为调试这些修改进行逆向工程。请阅读 KXI-NOTICES.txt 或 View all notices。

先构建原始核心。仅修改 ABI 兼容的 SoundTouch 实现时在另一个副本运行下方命令，用原构建目录替换 b123，relink01 须未占用。重编译 14 个单元（470–483），链接 relink01/pcsx2-qt.exe。修改 libiberty 或 ABI 须私人完整重建。审查后仅更新 core/inputs.json 对应哈希，按需调整 core/recipe.json 和依赖代码，执行 core\build.cmd。按 launcher/BUILD-APP-KO.md 使用核实后的程序和哈希。保留原记录。无需发布者密钥。

~~~powershell
.\rights\relink.cmd core b123 relink01
~~~

[QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · [SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

- QR-P086/SHA256SUMS.txt SHA-256 5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98
- Play/Setup.exe SHA-256 7e25749334454c4bcaf35d61096d14a61795e64ddaaf9bf000037e2e50ebad65
- Engine/node.exe (26.13.0 x64) SHA-256 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5
- pcsx2-qt.exe SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa

下方保留原文历史记录。旧文件名、发布状态、文件数、哈希值和政策草案仅对应当时的版本。

<a name="ko"></a>

## 한국어

현재 공개된 사전판 안내입니다. 호환성을 위해 파일명의 `-KO`를 유지합니다. 과거 판본명과 검토 기록은 당시 이력입니다. 각 구성 요소에는 해당 라이선스 원문과 제삼자 고지가 적용됩니다.

Source-Launcher.zip, Source-Core.zip, Source-Deps.zip을 쓰기 가능한 새 짧은 경로에 함께 푸세요. 배포 ZIP의 Play/payload는 읽기 전용 입력입니다. GitHub 자동 소스에는 코어·의존 입력이 빠집니다. 아래 개발 도구로 직렬 빌드하고 PDB·응답 파일·객체·임시 파일·로그·개인 경로는 로컬에만 두세요. 해시가 다르면 원인부터 확인하세요. 비트 동일성과 온라인 호환은 보장되지 않습니다.

Windows x64 · Windows PowerShell · VS 2022 Build Tools · MSVC 14.44.35207 x64 · Windows SDK 10.0.26100.0 · Node.js 26 · Git for Windows · patch · tar · Ninja · CMake · Python 3.10+ · NASM

InspectOnly로 archives.json, 아카이브 21개·패치 4개·19단계를 확인하세요. 새 SDK는 드라이브 루트 아래 짧고 공백 없는 미사용 폴더에 만듭니다. SDK 스크립트 또는 REBUILD-KO.md의 sdk.ps1 경로 중 하나를 고르고 같은 위치에 둘 다 실행하지 마세요. 빈 위치에 한 번만 복원하고 이후 --check로 임포트 14개 해시를 확인합니다. 다르면 옵션·컴파일러·내보내기·임포트 기록을 확인한 뒤 코어 BUILD-KO.md를 따르세요.

~~~powershell
.\sdk-recipe\BuildDeps.ps1 -Sources .\deps-sources -InspectOnly
.\sdk-recipe\BuildDeps.ps1 -Sources .\deps-sources -NewRoot C:\KxiDeps
node rights/restore-sdk.cjs core C:\KxiDeps\deps-inputs --restore
node rights/restore-sdk.cjs core C:\KxiDeps\deps-inputs --check
.\rights\qt.ps1 -Deps .\deps-sources -Runtime .\Play\payload\KOFXI-v06-QR-Order\runtime
~~~

Qt DLL 5개와 플러그인 16개는 qt.ps1과 qt.tsv로 확인하세요. GPL-3.0-only는 해당 선택지를 제공하고 채택한 부분에만 적용합니다. 코덱·폰트·압축·특허 고지를 별도로 유지하세요. 고지만으로 링크를 입증하지 않습니다. 후속 7개 재링크는 DLL7-KO.md, 현행 SoundTouch와 libiberty는 과거 LGPL 2.1 절차 대신 VC26L-KO.md를 따르세요.

이번 제공에는 후속 판본 선택이 허용된 SoundTouch 2.3.3과 GCC 13.2.0 libiberty 해당 입력에만 LGPL 3을 선택했습니다. 일반 GPL로 전환하거나 기존 허가·예외·저작권을 없애지 않습니다. rights/inputs-v3.tsv, core/recipe.json, core/inputs.json을 참조하세요. GPL 3 제6조 및 LGPL 3 제4조(d)(0)에 따라 무료 소스 3개에 라이브러리와 응용 코드의 재빌드·재결합 자료를 제공합니다. 개인 수정과 그 디버깅을 위한 역공학을 허용합니다. KXI-NOTICES.txt 또는 View all notices를 확인하세요.

먼저 원래 코어를 빌드하세요. ABI를 유지한 SoundTouch 구현 변경은 별도 사본에서 아래 명령을 사용하세요. b123은 원 빌드 폴더, relink01은 새 경로입니다. 14단위(470–483)를 다시 컴파일하고 relink01/pcsx2-qt.exe를 링크합니다. libiberty 또는 ABI 변경은 개인용 전체 재빌드가 필요합니다. 검토 후 core/inputs.json의 해당 해시만 갱신하고 필요시 core/recipe.json과 의존 코드를 맞추세요. core\build.cmd 실행 후 검토한 실행 파일과 해시를 launcher/BUILD-APP-KO.md 절차에 사용하세요. 원 기록을 유지하세요. 배포자 키는 필요 없습니다.

~~~powershell
.\rights\relink.cmd core b123 relink01
~~~

[QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · [SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

- QR-P086/SHA256SUMS.txt SHA-256 5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98
- Play/Setup.exe SHA-256 7e25749334454c4bcaf35d61096d14a61795e64ddaaf9bf000037e2e50ebad65
- Engine/node.exe (26.13.0 x64) SHA-256 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5
- pcsx2-qt.exe SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa

아래는 원문 이력입니다. 과거 파일명·공개 상태·구성 수량·해시·정책 초안은 당시 판본에만 해당합니다.

---

## Archive / rights/BUILD-RIGHTS-KO.md

> VC26L · 아래는 이전 빌드 이력이다. 현행 판본·재결합 안내는 Source-Launcher.zip / rights/VC26L-KO.md를 따른다.

> VC26 로컬 빌드는 최상위 REBUILD-KO.md가 우선합니다. 아래 p9vc와 과거 해시 설명은 이력입니다. 현재 dll7.json과 TSV는 재빌드 기준입니다.

﻿# v0.6 KOF XI 전용 후보 · 소스 복원과 재링크

2026-12-26. 로컬 검증 전용. p9vc 원본을 변경하지 않는다. 이 문서가 이전 빌드 일지보다 우선한다. 공개 승인은 별도다.

## 준비

세 Source ZIP을 새 짧은 경로에 함께 푼다. 공식 설치 ZIP의 Play/payload는 읽기 전용 입력이다. 사용자 설치본을 복사하지 않는다. Windows x64, Node 26, VS 2022 Build Tools 기본 설치의 MSVC 14.44.35207 x64, Windows SDK 10.0.26100.0, Git for Windows와 patch, tar, CMake, Ninja, Python 3, NASM 등 각 상류 빌드 도구가 필요하다. SDK를 처음부터 만들 때만 새 드라이브 루트 경로가 필요하다. 공백 없는 짧은 이름을 쓴다. 경로를 이미 사용하면 다른 새 경로를 고른다. 절차는 로컬 개발용이다. 실제 제품 설치에는 개발 도구가 필요하지 않다.

## SDK와 Qt

1. sdk-recipe/BuildDeps.ps1 -Sources .\deps-sources -InspectOnly 로 21개 아카이브와 패치 4개, 순차 명령 파일 19개를 확인한다. archives.json에 URL과 SHA-256이 있다. SDL과 zlib의 별칭은 파일명만 다르다.
2. 개발자가 직접 재생성할 때 같은 스크립트에 -InspectOnly 대신 -NewRoot C:\KxiDeps 를 지정한다. 기존 SDK의 사전 빌드 .lib는 이 소스 ZIP에서 제외했다. dep-01~10은 zlib, PNG, JPEG, LZ4, FreeType, HarfBuzz, FreeType 재구성, zstd, WebP, SDL3 순이다. 11은 qtbase 6.9.0에 PCRE2 JIT 비활성화와 아이콘 확대 수정 패치를 적용한다. 12~15는 SVG, imageformats, tools, translations다. 16~19는 KDDockWidgets, PlutoVG, PlutoSVG, shaderc와 하위 3개 소스다. KDDockWidgets 및 shaderc에도 각 1개 패치를 적용한다. 설정은 각 cmd가 기준이다.
3. node rights/restore-sdk.cjs core C:\KxiDeps\deps-inputs --restore 로 sdk.tsv의 14개 임포트 라이브러리 전부를 대조한 뒤 새 빈 위치에 복사한다. 다음에는 --check 만 쓴다. 14개에 Windows SDK 시스템 라이브러리는 포함하지 않는다. 크기나 DLL 이름만 맞춰서 교체하지 않는다. 해시가 다르면 여기서 멈추고 빌드 옵션, 컴파일러, exports와 import records를 별도 대조한다.
4. node proof.cjs 와 core\build.cmd 를 순서대로 실행한다. 새 b숫자 폴더와 각 .proof를 보존한다. node proof.cjs b숫자 로 확인한다. core/LINKS.json, inputs.json, recipe.json에 814개 입력과 24개 내부 라이브러리가 대응한다. Qt 진입점은 core/qt-entry의 BSD-3-Clause 선택 가능 소스에서 빌드한다.
5. rights/qt.ps1 -Deps .\deps-sources -Runtime .\Play\payload\KOFXI-v06-QR-Order\runtime 으로 실제 Qt 5 DLL 및 플러그인 16개와 대표 소스 SPDX를 확인하고 qt.tsv와 비교한다. GPL-3.0-only 선택은 해당 선택지가 있는 Qt 코드에 한한다. 외부 코덱의 독립 조건은 유지한다. QtBase의 GIF·ICO·JPEG, QtSvg의 SVG·SVG 아이콘, QtImageFormats의 ICNS·TGA·TIFF·WBMP·WebP를 구분한다. JPEG는 libjpeg-turbo, TIFF는 libtiff, WebP는 libwebp 및 PATENTS, 글꼴·압축·텍스트 처리는 FreeType, HarfBuzz, PNG, zlib 및 내장 제삼자 고지를 함께 본다. KXI-NOTICES.txt에 선택 구성요소도 포함되므로 수록 자체가 실제 연결 증거는 아니다. https://doc.qt.io/archives/qt-6.9/licensing.html

## SoundTouch 2.3.3

현재 LGPL-2.1-or-later 유지. GPL로 전환하지 않는다. 원문은 core/v05-av-test-core/3rdparty/soundtouch/COPYING.TXT 및 KXI-NOTICES.txt에 있다. 개인 사용을 위한 수정과 수정 디버깅을 위한 역공학을 허용한다. LGPL 2.1 제6조 (a) 방식으로 라이브러리와 연결 대상의 전체 소스, 빌드 및 재링크 수단을 함께 제공하는 구성이다. https://opensource.org/license/lgpl-2-1

- 위 절차로 먼저 원본을 빌드한다. 새 복사본의 SoundTouch 구현만 수정하고 동일 공개 헤더와 ABI를 유지한다. 예를 들어 별도 작업 트리의 core와 원본 빌드 b123을 나란히 둔다. 그 상위에서 rights\relink.cmd core b123 relink01 을 실행한다. 지정하는 출력 폴더는 없어야 한다. 원본 구성의 인증서명이나 해시를 수정하지 않는다.
- relink.cjs는 SoundTouch 외 해시와 원본 객체 증명을 확인하고 407개 직접 링크 입력과 23개 라이브러리를 새 폴더로 복사한다. 470~483번 14개를 원래 옵션으로 다시 컴파일해 pcsx2-soundtouch.lib를 만든 뒤 동일한 MSVC 직렬 LTCG 링크를 수행한다. inputs-st.json은 기존 핀 대상의 변경을, relink.log는 명령과 결과를 기록한다. 새 파일 편입이나 ABI 변경 시에는 의존 코드까지 포함한 별도 전체 빌드가 필요하다.
- 결과는 relink01/pcsx2-qt.exe다. 자신의 재빌드 결과를 검토한 뒤 launcher/BUILD-APP-KO.md의 NEW_CORE와 REVIEWED_SHA256으로 지정한다. 새 폴더로만 조립한다. v0.6 기존 배포판의 검증을 비활성화하거나 기존 설치 폴더의 EXE만 교체하지 않는다. 새 개인 빌드는 원본과의 온라인 호환성을 보장하지 않는다.

## 경로 정리 후속 빌드

SDK 생성 후 실행 DLL 7개에 적용한 별도 절차는 Source-Launcher.zip의 rights/DLL7-KO.md와 rights/dll7.tsv에 있다. 2026-12-22 재링크 산출물 7개의 SHA-256이 p9vc와 일치한다. SDK 최초 출력과 재링크 결과를 구분한다. 기존 작업의 소스와 명령 대응은 확인했으며 신규 환경에서 SDK 전체 재생성은 미검증이다. Microsoft CRT 재배포 자격과 GPL 결합 검토, QR 관련 권리와 공개 승인은 여전히 별도다.
