# REBUILD-KO.md · v0.6.0-beta.1 · Windows x64 (JP)

[English](#en) · [日本語](#ja) · [简体中文](#zh-cn) · [한국어](#ko)

<a name="en"></a>

## English

This guide covers the published pre-release. Names ending in `-KO` are retained for compatibility. Earlier labels and review notes record history. Original license texts and third-party notices govern their respective components.

Extract Source-Launcher.zip, Source-Core.zip and Source-Deps.zip together in a new short writable directory. Use the release ZIP’s Play/payload as read-only input. GitHub’s automatic source archive alone omits core and dependency inputs. Developer tools are listed below. Run builds serially. Keep PDBs, response files, objects, temporary files, logs and personal paths local. Review any hash mismatch before continuing. Rebuilding does not guarantee bit identity or online compatibility.

Windows x64 · Windows PowerShell · VS 2022 Build Tools · MSVC 14.44.35207 x64 · Windows SDK 10.0.26100.0 · Node.js 26 · Git for Windows · patch · tar · Ninja · CMake · Python 3.10+ · NASM

Use the serial sequence below. ROOT is a new short directory directly under a drive root, TOOLS is an absolute path without spaces containing ninja/ninja.exe, cmake/bin/cmake.exe and python/python.exe. Replace b123 with the new build directory. Only if stage 11 was interrupted in that same tree use resume11.cmd ROOT TOOLS and continue sdk.ps1 with -First 12. Do not run recovery on a successful build.

~~~powershell
.\sdk.ps1 -NewRoot ROOT -Tools TOOLS
node rights/restore-sdk.cjs core ROOT/deps-inputs --restore
node proof.cjs
.\fresh-core.cmd
node proof.cjs b123
.\seven.cmd ROOT/deps-inputs seven TOOLS/ninja/ninja.exe
.\blend.cmd LLVM_MINGW_CLANG_EXE
~~~

Prefer the seven relinked outputs. Select remaining middleware from ROOT/deps/bin and ROOT/deps/plugins by COMPONENTS.tsv. Check ABI, provenance and function before changing affected external and files entries in a private launcher/base.json copy. Never replace all pins blindly. VC26W corrected UTF-16 allocation in VCRuntimeChecker.cpp, recompiling 404.obj and reusing 813 objects, 24 libraries and one resource. See delta-vc26w.json. Earlier proof-vc26 and fixture2.ps1 are excluded. This packaging revision changes no native output.

For the stock kit use Assembly/BUILD-KO.md in Build-Notices.zip. For an independently reviewed core use the commands below from launcher. Set INPUT_PAYLOAD to the extracted Play/payload, NEW_CORE to your executable, REVIEWED_SHA256 to its verified digest and NEW_OUTPUT to a nonexistent folder. Keep the original kit together with Play/Setup.exe and Play/payload in a fresh private copy. Include Play/QR-P086 and CRT-TERMS.txt. Use the verified Engine and runtime inputs. Do not disable catalog, GUI or QR checks.

~~~powershell
node assemble.cjs INPUT_PAYLOAD NEW_OUTPUT NEW_CORE REVIEWED_SHA256 INPUT_PAYLOAD/Engine VC_REDIST_X64_MICROSOFT.VC143.CRT
node verify-input.cjs NEW_OUTPUT REVIEWED_SHA256
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File compile.ps1 NEW_OUTPUT
~~~

For this distribution the project selected LGPL 3 under permitted later-version options for SoundTouch 2.3.3 and eligible GCC 13.2.0 libiberty inputs only. This does not convert them to ordinary GPL or remove earlier grants, exceptions or copyrights. See rights/inputs-v3.tsv, core/recipe.json and core/inputs.json. The three free source archives provide the library and application materials for rebuilding and relinking under GPL 3 §6 and LGPL 3 §4(d)(0). Personal modification and reverse engineering for debugging such modifications are permitted. Read KXI-NOTICES.txt or View all notices.

[QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · [SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

- QR-P086/SHA256SUMS.txt SHA-256 5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98
- Play/Setup.exe SHA-256 219ed60bd6a54314261dfdf8bbcf12a8f7fabb596b334b8051a7cea09378a3cb
- Engine/node.exe (26.13.0 x64) SHA-256 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5
- pcsx2-qt.exe SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa

Historical record in the original language. Earlier filenames, release status, package counts, hashes and proposed policies apply to those revisions only.

<a name="ja"></a>

## 日本語

公開中のプレリリースの手引きです。互換性のためファイル名の `-KO` を残しています。旧版名や審査記録は当時のものです。各構成要素には元のライセンス本文と第三者の告知が適用されます。

新しい短い書き込み可能なパスに Source-Launcher.zip、Source-Core.zip、Source-Deps.zip を一緒に展開します。配布 ZIP の Play/payload は読み取り専用入力です。GitHub 自動生成ソースだけではコアと依存入力が不足します。下記の開発ツールで直列にビルドし、PDB、応答ファイル、オブジェクト、一時ファイル、ログ、個人パスは配布しません。ハッシュ不一致は確認してから進めます。ビット一致とオンライン互換性は保証されません。

Windows x64 · Windows PowerShell · VS 2022 Build Tools · MSVC 14.44.35207 x64 · Windows SDK 10.0.26100.0 · Node.js 26 · Git for Windows · patch · tar · Ninja · CMake · Python 3.10+ · NASM

下記を順番に実行します。ROOT はドライブ直下の新規短縮パス、TOOLS は ninja/ninja.exe、cmake/bin/cmake.exe、python/python.exe を含む空白なし絶対パスです。b123 を生成先に置き換えます。同じツリーの第11段階が中断した場合のみ resume11.cmd ROOT TOOLS の後 sdk.ps1 を -First 12 で続けます。成功時は再開処理を行いません。

~~~powershell
.\sdk.ps1 -NewRoot ROOT -Tools TOOLS
node rights/restore-sdk.cjs core ROOT/deps-inputs --restore
node proof.cjs
.\fresh-core.cmd
node proof.cjs b123
.\seven.cmd ROOT/deps-inputs seven TOOLS/ninja/ninja.exe
.\blend.cmd LLVM_MINGW_CLANG_EXE
~~~

再リンクした7出力を優先し、残りは COMPONENTS.tsv に従い ROOT/deps/bin と ROOT/deps/plugins から選びます。ABI、由来、機能を確認後に個人用 launcher/base.json の該当 external と files だけを更新します。ピンの一括置換は禁止です。VC26W では VCRuntimeChecker.cpp の UTF-16 確保を修正し、404.obj のみ再コンパイル、813オブジェクト、24ライブラリ、1リソースを再利用しました。delta-vc26w.json を参照してください。旧 proof-vc26 と fixture2.ps1 は含みません。今回ネイティブ出力は不変です。

標準構成は Build-Notices.zip の Assembly/BUILD-KO.md に従います。確認した別コアには launcher から下記を実行します。INPUT_PAYLOAD は展開した Play/payload、NEW_CORE は実行ファイル、REVIEWED_SHA256 は確認済みハッシュ、NEW_OUTPUT は未作成フォルダーです。新しい個人用コピーに Play/Setup.exe、Play/payload、Play/QR-P086、CRT-TERMS.txt を揃えます。確認済み Engine と runtime を使用し、一覧、GUI、QR の検査を無効化しないでください。

~~~powershell
node assemble.cjs INPUT_PAYLOAD NEW_OUTPUT NEW_CORE REVIEWED_SHA256 INPUT_PAYLOAD/Engine VC_REDIST_X64_MICROSOFT.VC143.CRT
node verify-input.cjs NEW_OUTPUT REVIEWED_SHA256
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File compile.ps1 NEW_OUTPUT
~~~

今回の配布では後続版を選べる SoundTouch 2.3.3 と対象 GCC 13.2.0 libiberty 入力だけに LGPL 3 を選択しました。通常 GPL への変更や旧許諾、例外、著作権の削除ではありません。rights/inputs-v3.tsv、core/recipe.json、core/inputs.json を参照してください。GPL 3 第6条と LGPL 3 第4条(d)(0) に沿い、無料のソース3点にライブラリとアプリの再構築・再リンク資料を用意しています。個人用改変とそのデバッグのためのリバースエンジニアリングを認めます。KXI-NOTICES.txt または View all notices を参照してください。

[QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · [SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

- QR-P086/SHA256SUMS.txt SHA-256 5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98
- Play/Setup.exe SHA-256 219ed60bd6a54314261dfdf8bbcf12a8f7fabb596b334b8051a7cea09378a3cb
- Engine/node.exe (26.13.0 x64) SHA-256 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5
- pcsx2-qt.exe SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa

以下は原語の履歴です。以前のファイル名、公開状況、構成数、ハッシュ、方針案は当時の版に限ります。

<a name="zh-cn"></a>

## 简体中文

本文适用于已发布的预发行版。为兼容原有路径，保留文件名中的 `-KO`。旧版本名称和审核记录反映当时的情况。各组件以原始许可条款和第三方声明为准。

将 Source-Launcher.zip、Source-Core.zip、Source-Deps.zip 一起解压到新的可写短路径。只读使用发布安装包中的 Play/payload。GitHub 自动源码包不含全部核心和依赖输入。用以下开发工具串行构建。PDB、响应文件、对象、临时文件、日志和个人路径只留本地。哈希不符时先查明原因。重新构建不能保证逐位一致或联机兼容。

Windows x64 · Windows PowerShell · VS 2022 Build Tools · MSVC 14.44.35207 x64 · Windows SDK 10.0.26100.0 · Node.js 26 · Git for Windows · patch · tar · Ninja · CMake · Python 3.10+ · NASM

按以下顺序串行执行。ROOT 是盘符根目录下的新短路径，TOOLS 是包含 ninja/ninja.exe、cmake/bin/cmake.exe、python/python.exe 的无空格绝对路径。用新生成的目录替换 b123。仅在同一树的第 11 阶段中断时使用 resume11.cmd ROOT TOOLS，然后以 -First 12 继续 sdk.ps1。成功时不执行恢复。

~~~powershell
.\sdk.ps1 -NewRoot ROOT -Tools TOOLS
node rights/restore-sdk.cjs core ROOT/deps-inputs --restore
node proof.cjs
.\fresh-core.cmd
node proof.cjs b123
.\seven.cmd ROOT/deps-inputs seven TOOLS/ninja/ninja.exe
.\blend.cmd LLVM_MINGW_CLANG_EXE
~~~

优先使用七个重链接输出，其余按 COMPONENTS.tsv 从 ROOT/deps/bin 和 ROOT/deps/plugins 选择。检查 ABI、来源及功能后仅修改私人副本 launcher/base.json 对应的 external 和 files，切勿批量替换固定值。VC26W 修正 VCRuntimeChecker.cpp 的 UTF-16 分配，仅重编译 404.obj，复用 813 个对象、24 个库和 1 个资源。见 delta-vc26w.json。未附旧 proof-vc26 或 fixture2.ps1。本次打包未改变原生程序。

标准组装见 Build-Notices.zip 的 Assembly/BUILD-KO.md。独立审查过的核心请在 launcher 中执行下列命令。INPUT_PAYLOAD 为解压后的 Play/payload，NEW_CORE 为可执行文件，REVIEWED_SHA256 为核实后的哈希，NEW_OUTPUT 为尚不存在的目录。新的个人副本应保留 Play/Setup.exe、Play/payload、Play/QR-P086 和 CRT-TERMS.txt。使用验证过的 Engine 和 runtime，不要关闭目录、GUI 或 QR 检查。

~~~powershell
node assemble.cjs INPUT_PAYLOAD NEW_OUTPUT NEW_CORE REVIEWED_SHA256 INPUT_PAYLOAD/Engine VC_REDIST_X64_MICROSOFT.VC143.CRT
node verify-input.cjs NEW_OUTPUT REVIEWED_SHA256
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File compile.ps1 NEW_OUTPUT
~~~

此次仅对允许选择后续版本的 SoundTouch 2.3.3 和适用的 GCC 13.2.0 libiberty 输入选择 LGPL 3。未改用普通 GPL，也不撤销旧许可、例外或版权。见 rights/inputs-v3.tsv、core/recipe.json 和 core/inputs.json。按 GPL 3 第6条及 LGPL 3 第4条(d)(0)，三个免费源码包提供重新构建和链接所需的库及应用程序材料。允许个人修改和为调试这些修改进行逆向工程。请阅读 KXI-NOTICES.txt 或 View all notices。

[QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · [SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

- QR-P086/SHA256SUMS.txt SHA-256 5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98
- Play/Setup.exe SHA-256 219ed60bd6a54314261dfdf8bbcf12a8f7fabb596b334b8051a7cea09378a3cb
- Engine/node.exe (26.13.0 x64) SHA-256 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5
- pcsx2-qt.exe SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa

下方保留原文历史记录。旧文件名、发布状态、文件数、哈希值和政策草案仅对应当时的版本。

<a name="ko"></a>

## 한국어

현재 공개된 사전판 안내입니다. 호환성을 위해 파일명의 `-KO`를 유지합니다. 과거 판본명과 검토 기록은 당시 이력입니다. 각 구성 요소에는 해당 라이선스 원문과 제삼자 고지가 적용됩니다.

Source-Launcher.zip, Source-Core.zip, Source-Deps.zip을 쓰기 가능한 새 짧은 경로에 함께 푸세요. 배포 ZIP의 Play/payload는 읽기 전용 입력입니다. GitHub 자동 소스에는 코어·의존 입력이 빠집니다. 아래 개발 도구로 직렬 빌드하고 PDB·응답 파일·객체·임시 파일·로그·개인 경로는 로컬에만 두세요. 해시가 다르면 원인부터 확인하세요. 비트 동일성과 온라인 호환은 보장되지 않습니다.

Windows x64 · Windows PowerShell · VS 2022 Build Tools · MSVC 14.44.35207 x64 · Windows SDK 10.0.26100.0 · Node.js 26 · Git for Windows · patch · tar · Ninja · CMake · Python 3.10+ · NASM

아래 순서로 직렬 실행하세요. ROOT는 드라이브 루트 바로 아래 새 짧은 경로, TOOLS는 ninja/ninja.exe, cmake/bin/cmake.exe, python/python.exe를 포함하는 공백 없는 절대 경로입니다. b123은 실제 생성 위치로 바꿉니다. 같은 트리 11단계가 중단된 경우에만 resume11.cmd ROOT TOOLS 후 sdk.ps1에 -First 12를 사용하세요. 정상 완료 시 재개 절차는 생략합니다.

~~~powershell
.\sdk.ps1 -NewRoot ROOT -Tools TOOLS
node rights/restore-sdk.cjs core ROOT/deps-inputs --restore
node proof.cjs
.\fresh-core.cmd
node proof.cjs b123
.\seven.cmd ROOT/deps-inputs seven TOOLS/ninja/ninja.exe
.\blend.cmd LLVM_MINGW_CLANG_EXE
~~~

재링크한 7개를 우선하고 나머지는 COMPONENTS.tsv에 따라 ROOT/deps/bin과 ROOT/deps/plugins에서 고르세요. ABI·출처·기능을 확인한 뒤 개인용 launcher/base.json의 해당 external과 files만 바꾸세요. 핀 일괄 치환은 피하세요. VC26W는 VCRuntimeChecker.cpp의 UTF-16 할당을 고쳐 404.obj만 재컴파일하고 객체 813개·라이브러리 24개·리소스 1개를 재사용했습니다. delta-vc26w.json을 참조하세요. 과거 proof-vc26과 fixture2.ps1은 제외했습니다. 이번 포장은 네이티브 출력에 영향이 없습니다.

표준 조립은 Build-Notices.zip의 Assembly/BUILD-KO.md를 따르세요. 별도로 검토한 코어는 launcher에서 아래 명령을 실행하세요. INPUT_PAYLOAD는 압축을 푼 Play/payload, NEW_CORE는 실행 파일, REVIEWED_SHA256은 검토한 해시, NEW_OUTPUT은 미존재 폴더입니다. 새 개인용 사본에 Play/Setup.exe, Play/payload, Play/QR-P086과 CRT-TERMS.txt를 함께 두세요. 검증한 Engine과 runtime을 사용하고 목록·GUI·QR 검증을 끄지 마세요.

~~~powershell
node assemble.cjs INPUT_PAYLOAD NEW_OUTPUT NEW_CORE REVIEWED_SHA256 INPUT_PAYLOAD/Engine VC_REDIST_X64_MICROSOFT.VC143.CRT
node verify-input.cjs NEW_OUTPUT REVIEWED_SHA256
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File compile.ps1 NEW_OUTPUT
~~~

이번 제공에는 후속 판본 선택이 허용된 SoundTouch 2.3.3과 GCC 13.2.0 libiberty 해당 입력에만 LGPL 3을 선택했습니다. 일반 GPL로 전환하거나 기존 허가·예외·저작권을 없애지 않습니다. rights/inputs-v3.tsv, core/recipe.json, core/inputs.json을 참조하세요. GPL 3 제6조 및 LGPL 3 제4조(d)(0)에 따라 무료 소스 3개에 라이브러리와 응용 코드의 재빌드·재결합 자료를 제공합니다. 개인 수정과 그 디버깅을 위한 역공학을 허용합니다. KXI-NOTICES.txt 또는 View all notices를 확인하세요.

[QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · [SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

- QR-P086/SHA256SUMS.txt SHA-256 5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98
- Play/Setup.exe SHA-256 219ed60bd6a54314261dfdf8bbcf12a8f7fabb596b334b8051a7cea09378a3cb
- Engine/node.exe (26.13.0 x64) SHA-256 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5
- pcsx2-qt.exe SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa

아래는 원문 이력입니다. 과거 파일명·공개 상태·구성 수량·해시·정책 초안은 당시 판본에만 해당합니다.

---

## Archive / REBUILD-KO.md

> 이 사전판에는 과거 분석 결과 proof-vc26 및 시험용 fixture2.ps1을 포함하지 않는다. 아래 과거 판본의 구성 기록은 이력이다.

> KOF XI Online v0.6.0-beta.1 · Windows x64 (JP) · 사전 공개용 게시 전 후보. 아래 과거 판본·내부 검토 표시는 기술 이력이다. 현재 공급 안내는 rights/DELIVERY-KO.md, 조립은 Build-Notices.zip의 Assembly/BUILD-KO.md를 따른다.

> VC26L · 아래는 이전 빌드 이력이다. 현행 판본·재결합 안내는 Source-Launcher.zip / rights/VC26L-KO.md를 따른다.

VC26W · 2026-12-26 · 내부 검증 후보 · 공개 보류 · p9vc 유지

VC26 대비 시작 전 검사 VCRuntimeChecker.cpp 단일 수정. 파일 이름 문자 수와 할당 바이트 수를 분리했다. 실패와 길이 상한에서 버퍼를 해제한다. 게임 및 롤백 코드와 SDK DLL은 그대로다.

KXI-VC26W-Setup.zip · Source-Core.zip · Source-Launcher.zip · Source-Deps.zip. 새 코어 SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa. 직전 VC26 빌드 입력에서 813개 오브젝트와 24개 정적 라이브러리 및 리소스 1개를 해시 확인 후 재사용했다. 404.obj만 컴파일하고 같은 링크 옵션으로 재링크했다. MSVC 14.44.35207, SDK 10.0.26100.0. 아래 VC26 재현 절차는 새 Source-Core.zip과 이 해시를 사용한다. proof-vc26은 종전 빌드 자료다. 현행 차이는 delta-vc26w.json에 있다. SoundTouch LGPL 유지. 권리 판단 및 공개는 보류한다.

## 종전 VC26 기록

# VC26 · 2026-12-26 · 내부 검증용 · 공개 보류

검증 기준판 p9vc의 원본을 보존했다. 실행 리소스와 소스 조립의 출발점은 기존 일본판 전용 GameIndex 및 고지 정비판이다. p9vc에서 달라졌던 GameIndex.yaml, KXI-NOTICES.txt, manifest.json, order-pin.json 중 앞 두 파일을 해당 정비판 그대로 유지했다. 제품 기능과 게임 코드는 동결했다. 기존 README와 BUILD 문서의 과거 검증 및 고지 내용과 다른 경우에는 이 기록을 우선한다. 일반판 설치에는 Play 전체가 필요하다. 독립 QR 패치 및 개인 자료는 동봉하지 않는다.

## 실행물과 대응 소스

- KXI-VC26-Setup.zip은 실험용이다. 현재 릴리스 대상 48개 PE와 SHA-256은 COMPONENTS.tsv를 따른다. 재빌드 코어 de66e1d1716ea95c016d0b4d61c3b0214052221e29db038612dc6ec17b06ba25와 신규 네이티브 DLL 38개, 해시 연동용 C# GUI 및 Setup 2개, 유지한 외부 Node.js·SDL2·Microsoft CRT 5개다.
- Source-Core.zip과 Source-Deps.zip은 직전 정비판과 바이트가 같다. Source-Launcher.zip에 launcher, sdk-recipe, rights, 새 도구 및 proof-vc26 결과가 있다. 기존 DLL7 문서의 p9vc 표기는 이전 기준이며 이 패키지에서 dll7.json·dll7.tsv·qt.tsv는 새 산출물 기준이다. 설치기에는 이전 판본의 파일 해시와 새 해시를 연결했다. 제품 내 기존 판본별 검사를 먼저 수행한다. 최종 배포 허가와 과거 사용권은 이 기록만으로 확정하지 않는다.
- SoundTouch 2.3.3은 LGPL-2.1-or-later 유지. GPL 전환 없음. 원문, 14개 입력, 변경용 rights/relink.cmd 및 relink.cjs는 기존 절차를 유지한다. 재링크 시 ABI와 원본 입력을 확인한다.

## 재생성 순서

새 짧은 Windows x64 작업 경로에 세 소스 ZIP을 함께 푼다. 개발용 Node 26, Build Tools 2022 x64 MSVC 14.44.35207 및 SDK 10.0.26100.0, Git for Windows patch, tar, 그리고 ninja/ninja.exe, cmake/bin/cmake.exe, python/python.exe를 포함한 로컬 도구 묶음이 필요하다. 모든 작업은 순차로 수행한다. 아래의 ROOT는 미사용 드라이브 루트 하위 짧은 영숫자 폴더, TOOLS는 공백 없는 도구 묶음 절대 경로, PAYLOAD는 이번 설치 ZIP의 Play/payload를 뜻한다.

1. PowerShell에서 ./sdk.ps1 -NewRoot ROOT -Tools TOOLS 로 고정 아카이브 21개와 패치 4개를 사용해 19단계로 빌드한다. 도구 경로는 프로세스 안에서만 지정한다. 이번 작업은 dep-11의 Ninja 중단 후 같은 새 트리에서 resume11.cmd ROOT TOOLS로 잔여 작업을 완료하고 sdk.ps1의 -First 12로 계속했다. 재개가 불필요하면 추가 명령을 실행하지 않는다.
2. node rights/restore-sdk.cjs core ROOT/deps-inputs --restore 후 node proof.cjs, fresh-core.cmd, node proof.cjs b생성번호를 실행한다. 실제 빌드 순서는 기존 SDK 임포트 라이브러리 14개를 먼저 해시 확인 후 사용하고 새 SDK로 --check 전량 일치시켰다. 이전 OBJ·PCH·RES·정적 라이브러리 산출물은 재사용하지 않았다. 813개 컴파일 단위와 1개 어셈블리, 리소스 1개, 내부 라이브러리 24개를 새로 만들었다. 코어의 이미 생성된 소스 및 헤더는 봉인된 소스 ZIP에서 읽는다.
3. seven.cmd ROOT/deps-inputs seven TOOLS/ninja/ninja.exe 로 새 SDK 빌드에서 7개를 재링크한다. 7개 링크의 명시적 OBJ 참조 1045건 중 10개는 경로 정리용 재컴파일, 나머지는 이번 SDK에서 새로 만든 입력이다. 미들웨어 DLL은 ROOT/deps/bin 및 ROOT/deps/plugins에서 COMPONENTS.tsv의 대상만 고른다. 7개는 seven 결과를 우선한다. blend.cmd LLVM_MINGW_CLANG_EXE 로 MenuBlend.c를 빌드한다. 이번 LLVM-MinGW는 23.1.1이다.
4. launcher/BUILD-APP-KO.md의 순서대로 이번 PAYLOAD를 입력으로 launcher/assemble.cjs와 verify-input.cjs, compile.ps1을 실행한다. MenuBlend와 SDK DLL은 launcher/base.json에 이번 해시로 고정했다. 코어는 별도 검토된 SHA-256을 인수로 쓴다. 새 빌드에서 달라진 DLL을 사용하려면 해당 입력의 출처·기능·ABI를 다시 확인한 뒤 별도 소스 사본에서 external과 files 및 배포 목록을 갱신한다. 과거 핀을 현재 해시로 일괄 치환하지 않는다. 재생성 시 완성 파일의 비트 동일성을 보장하지 않는다.

## 증거와 한계

Build Tools 제품 등록은 코어와 dep-01~11 시작 시 17.14.45, 중간에 별도 설치 이력이 생겨 Qt 재개 시점부터 17.14.47이었다. 주체와 중단 인과는 미확정이다. BuildTools 경로를 고정하고 컴파일러와 SDK를 명시했다. 최초 26개 항목 기준 중 Community 설치 관리자 변경 외에는 주요 파일 해시·존재 상태가 유지됐다. 사용권 소급 판정이나 전체 환경 불변을 의미하지 않는다.

네이티브 39개 모두 기존 PE의 imports·exports·delay·아키텍처·서브시스템·DLL 특성·PDB 이름이 일치했다. 37개는 .text 동일. 빌드 메타데이터만 제외하면 31개 일치. Qt 4개와 shaderc는 익명 네임스페이스 식별자가 달라질 수 있다. p9vc의 DLL7 엄격 비교는 3개만 통과하며 Qt 4개는 메타데이터와 해당 RTTI 식별자를 함께 제외한 진단에서만 일치한다. JPEG는 빌드 날짜 차이가 있다. 코어는 공개 코드 심볼 16722개 주소가 같고 선형 디스어셈블 결과의 참조 주소 차이를 조사했다. text3.json에서 분리한 두 줄은 데이터 직후 0x14037dd60 및 0x140518dd0에서 재판독해 둘 다 RIP 상대 주소 차이를 확인했다. shaderc는 셰이더 3개 생성 결과와 오류 1개가 일치했다. 전체 의미 동일성을 증명하지 않는다.

격리 Setup의 실제 Install/Maintain 메서드로 신규 설치·p9vc 사본 업데이트·누락 DLL 복구 및 합성 설정 보존, 연결된 별도 사본의 QR 검사와 내장 코어 -portable -testconfig를 확인했다. 게임·실전·클린 Windows 재검증·기타 보류 시험은 하지 않았다. 릴리스나 실전 기준판으로 승격하지 않는다.