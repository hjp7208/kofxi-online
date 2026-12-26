# rights/VC26L-KO.md · v0.6.0-beta.1 · Windows x64 (JP)

[English](#en) · [日本語](#ja) · [简体中文](#zh-cn) · [한국어](#ko)

<a name="en"></a>

## English

This guide covers the published pre-release. Names ending in `-KO` are retained for compatibility. Earlier labels and review notes record history. Original license texts and third-party notices govern their respective components.

Extract Source-Launcher.zip, Source-Core.zip and Source-Deps.zip together in a new short writable directory. Use the release ZIP’s Play/payload as read-only input. GitHub’s automatic source archive alone omits core and dependency inputs. Developer tools are listed below. Run builds serially. Keep PDBs, response files, objects, temporary files, logs and personal paths local. Review any hash mismatch before continuing. Rebuilding does not guarantee bit identity or online compatibility.

For this distribution the project selected LGPL 3 under permitted later-version options for SoundTouch 2.3.3 and eligible GCC 13.2.0 libiberty inputs only. This does not convert them to ordinary GPL or remove earlier grants, exceptions or copyrights. See rights/inputs-v3.tsv, core/recipe.json and core/inputs.json. The three free source archives provide the library and application materials for rebuilding and relinking under GPL 3 §6 and LGPL 3 §4(d)(0). Personal modification and reverse engineering for debugging such modifications are permitted. Read KXI-NOTICES.txt or View all notices.

Build the unmodified core first. For an ABI-compatible SoundTouch implementation change, use the command below in a separate working copy. Replace b123 with the original build directory and choose an unused relink01. This recompiles 14 units (470–483) and links relink01/pcsx2-qt.exe. For libiberty or ABI changes use a full private rebuild. Review changes, update only affected core/inputs.json hashes and adjust core/recipe.json and dependent code as needed. Run core\build.cmd and pass the reviewed executable and hash to launcher/BUILD-APP-KO.md. Preserve original evidence. No publisher key is needed.

~~~powershell
.\rights\relink.cmd core b123 relink01
~~~

For the stock kit use Assembly/BUILD-KO.md in Build-Notices.zip. For an independently reviewed core use the commands below from launcher. Set INPUT_PAYLOAD to the extracted Play/payload, NEW_CORE to your executable, REVIEWED_SHA256 to its verified digest and NEW_OUTPUT to a nonexistent folder. Keep the original kit together with Play/Setup.exe and Play/payload in a fresh private copy. Include Play/QR-P086 and CRT-TERMS.txt. Use the verified Engine and runtime inputs. Do not disable catalog, GUI or QR checks.

~~~powershell
node assemble.cjs INPUT_PAYLOAD NEW_OUTPUT NEW_CORE REVIEWED_SHA256 INPUT_PAYLOAD/Engine VC_REDIST_X64_MICROSOFT.VC143.CRT
node verify-input.cjs NEW_OUTPUT REVIEWED_SHA256
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File compile.ps1 NEW_OUTPUT
~~~

Version 1.2 applies only to these five Microsoft Visual C++ x64 14.44.35211.0 files.

msvcp140.dll · msvcp140_1.dll · msvcp140_2.dll · vcruntime140.dll · vcruntime140_1.dll

There is no pre-download acceptance step. Downloading or using GitHub does not constitute consent. Setup requests explicit consent before writing files during installation, update or repair. Select **Decline** or close the dialog to cancel. Maintenance without changes and game launches do not prompt again. Acceptance alone grants no right to redistribute the DLLs.

The launcher and installer use GPL-3.0-or-later for project-authored code. Existing MIT and third-party licenses remain in effect. The independent `Play/QR-P086` matches `QR-P086.zip`. The patcher uses MIT. ATG adaptations retain CC BY-NC-SA 4.0. Keep the credits, change history and original terms in `BUNDLE-NOTICE.md` and `engine/NOTICE.md`. The free distribution policy and CRT terms do not restrict commercial use, modification, redistribution or relinking of GPL, LGPL or MIT code.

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

今回の配布では後続版を選べる SoundTouch 2.3.3 と対象 GCC 13.2.0 libiberty 入力だけに LGPL 3 を選択しました。通常 GPL への変更や旧許諾、例外、著作権の削除ではありません。rights/inputs-v3.tsv、core/recipe.json、core/inputs.json を参照してください。GPL 3 第6条と LGPL 3 第4条(d)(0) に沿い、無料のソース3点にライブラリとアプリの再構築・再リンク資料を用意しています。個人用改変とそのデバッグのためのリバースエンジニアリングを認めます。KXI-NOTICES.txt または View all notices を参照してください。

先に未変更コアをビルドします。ABI 互換の SoundTouch 実装変更には別コピーで下記を使い、b123 を元のビルド先、relink01 を未使用の場所にします。14単位（470–483）を再コンパイルし relink01/pcsx2-qt.exe をリンクします。libiberty や ABI の変更は個人用の全体再構築が必要です。確認後 core/inputs.json の対象ハッシュのみ、必要に応じ core/recipe.json と依存コードを調整し、core\build.cmd を実行します。確認済み実行ファイルとハッシュを launcher/BUILD-APP-KO.md で使います。元の記録を保持します。発行者の鍵は不要です。

~~~powershell
.\rights\relink.cmd core b123 relink01
~~~

標準構成は Build-Notices.zip の Assembly/BUILD-KO.md に従います。確認した別コアには launcher から下記を実行します。INPUT_PAYLOAD は展開した Play/payload、NEW_CORE は実行ファイル、REVIEWED_SHA256 は確認済みハッシュ、NEW_OUTPUT は未作成フォルダーです。新しい個人用コピーに Play/Setup.exe、Play/payload、Play/QR-P086、CRT-TERMS.txt を揃えます。確認済み Engine と runtime を使用し、一覧、GUI、QR の検査を無効化しないでください。

~~~powershell
node assemble.cjs INPUT_PAYLOAD NEW_OUTPUT NEW_CORE REVIEWED_SHA256 INPUT_PAYLOAD/Engine VC_REDIST_X64_MICROSOFT.VC143.CRT
node verify-input.cjs NEW_OUTPUT REVIEWED_SHA256
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File compile.ps1 NEW_OUTPUT
~~~

条件 1.2 は以下の Microsoft Visual C++ x64 14.44.35211.0 の 5 ファイルだけに適用されます。

msvcp140.dll · msvcp140_1.dll · msvcp140_2.dll · vcruntime140.dll · vcruntime140_1.dll

ダウンロード前の同意手続きはなく、ダウンロードや GitHub の利用を同意とはみなしません。インストール、更新、修復でファイルを書き込む前に Setup が明示的な同意を求めます。**Decline** またはダイアログを閉じる操作で中止できます。変更のない保守やゲーム起動時には再確認しません。同意だけで DLL の再配布権は得られません。

ランチャーとインストーラーの独自コードは GPL-3.0-or-later です。既存の MIT および第三者のライセンスは維持されます。独立した `Play/QR-P086` は `QR-P086.zip` と同一です。適用ツールは MIT、ATG 改変部分は CC BY-NC-SA 4.0 です。`BUNDLE-NOTICE.md` と `engine/NOTICE.md` の出典、変更履歴、原文を保持してください。無料運営方針と CRT 条件は GPL、LGPL、MIT コードの商用利用、変更、再配布、再リンクを制限しません。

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

此次仅对允许选择后续版本的 SoundTouch 2.3.3 和适用的 GCC 13.2.0 libiberty 输入选择 LGPL 3。未改用普通 GPL，也不撤销旧许可、例外或版权。见 rights/inputs-v3.tsv、core/recipe.json 和 core/inputs.json。按 GPL 3 第6条及 LGPL 3 第4条(d)(0)，三个免费源码包提供重新构建和链接所需的库及应用程序材料。允许个人修改和为调试这些修改进行逆向工程。请阅读 KXI-NOTICES.txt 或 View all notices。

先构建原始核心。仅修改 ABI 兼容的 SoundTouch 实现时在另一个副本运行下方命令，用原构建目录替换 b123，relink01 须未占用。重编译 14 个单元（470–483），链接 relink01/pcsx2-qt.exe。修改 libiberty 或 ABI 须私人完整重建。审查后仅更新 core/inputs.json 对应哈希，按需调整 core/recipe.json 和依赖代码，执行 core\build.cmd。按 launcher/BUILD-APP-KO.md 使用核实后的程序和哈希。保留原记录。无需发布者密钥。

~~~powershell
.\rights\relink.cmd core b123 relink01
~~~

标准组装见 Build-Notices.zip 的 Assembly/BUILD-KO.md。独立审查过的核心请在 launcher 中执行下列命令。INPUT_PAYLOAD 为解压后的 Play/payload，NEW_CORE 为可执行文件，REVIEWED_SHA256 为核实后的哈希，NEW_OUTPUT 为尚不存在的目录。新的个人副本应保留 Play/Setup.exe、Play/payload、Play/QR-P086 和 CRT-TERMS.txt。使用验证过的 Engine 和 runtime，不要关闭目录、GUI 或 QR 检查。

~~~powershell
node assemble.cjs INPUT_PAYLOAD NEW_OUTPUT NEW_CORE REVIEWED_SHA256 INPUT_PAYLOAD/Engine VC_REDIST_X64_MICROSOFT.VC143.CRT
node verify-input.cjs NEW_OUTPUT REVIEWED_SHA256
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File compile.ps1 NEW_OUTPUT
~~~

1.2 版条款仅适用于以下五个 Microsoft Visual C++ x64 14.44.35211.0 文件。

msvcp140.dll · msvcp140_1.dll · msvcp140_2.dll · vcruntime140.dll · vcruntime140_1.dll

下载前无需同意，下载或使用 GitHub 均不视为同意。安装、更新或修复写入文件前，Setup 会要求明确同意。点击 **Decline** 或关闭对话框可取消。没有改动的维护操作和启动游戏时不会再次询问。仅接受条款不会获得 DLL 再分发权。

启动器和安装程序的自有代码采用 GPL-3.0-or-later。现有 MIT 和第三方许可证继续有效。独立补丁 `Play/QR-P086` 与 `QR-P086.zip` 相同。补丁应用工具采用 MIT，ATG 改编部分保留 CC BY-NC-SA 4.0。请保留 `BUNDLE-NOTICE.md` 和 `engine/NOTICE.md` 中的来源、修改记录和许可原文。免费运营方针及 CRT 条款不限制 GPL、LGPL、MIT 代码的商用、修改、再分发或重新链接。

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

이번 제공에는 후속 판본 선택이 허용된 SoundTouch 2.3.3과 GCC 13.2.0 libiberty 해당 입력에만 LGPL 3을 선택했습니다. 일반 GPL로 전환하거나 기존 허가·예외·저작권을 없애지 않습니다. rights/inputs-v3.tsv, core/recipe.json, core/inputs.json을 참조하세요. GPL 3 제6조 및 LGPL 3 제4조(d)(0)에 따라 무료 소스 3개에 라이브러리와 응용 코드의 재빌드·재결합 자료를 제공합니다. 개인 수정과 그 디버깅을 위한 역공학을 허용합니다. KXI-NOTICES.txt 또는 View all notices를 확인하세요.

먼저 원래 코어를 빌드하세요. ABI를 유지한 SoundTouch 구현 변경은 별도 사본에서 아래 명령을 사용하세요. b123은 원 빌드 폴더, relink01은 새 경로입니다. 14단위(470–483)를 다시 컴파일하고 relink01/pcsx2-qt.exe를 링크합니다. libiberty 또는 ABI 변경은 개인용 전체 재빌드가 필요합니다. 검토 후 core/inputs.json의 해당 해시만 갱신하고 필요시 core/recipe.json과 의존 코드를 맞추세요. core\build.cmd 실행 후 검토한 실행 파일과 해시를 launcher/BUILD-APP-KO.md 절차에 사용하세요. 원 기록을 유지하세요. 배포자 키는 필요 없습니다.

~~~powershell
.\rights\relink.cmd core b123 relink01
~~~

표준 조립은 Build-Notices.zip의 Assembly/BUILD-KO.md를 따르세요. 별도로 검토한 코어는 launcher에서 아래 명령을 실행하세요. INPUT_PAYLOAD는 압축을 푼 Play/payload, NEW_CORE는 실행 파일, REVIEWED_SHA256은 검토한 해시, NEW_OUTPUT은 미존재 폴더입니다. 새 개인용 사본에 Play/Setup.exe, Play/payload, Play/QR-P086과 CRT-TERMS.txt를 함께 두세요. 검증한 Engine과 runtime을 사용하고 목록·GUI·QR 검증을 끄지 마세요.

~~~powershell
node assemble.cjs INPUT_PAYLOAD NEW_OUTPUT NEW_CORE REVIEWED_SHA256 INPUT_PAYLOAD/Engine VC_REDIST_X64_MICROSOFT.VC143.CRT
node verify-input.cjs NEW_OUTPUT REVIEWED_SHA256
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File compile.ps1 NEW_OUTPUT
~~~

1.2 조건은 다음 Microsoft Visual C++ x64 14.44.35211.0 파일 5개에만 적용됩니다.

msvcp140.dll · msvcp140_1.dll · msvcp140_2.dll · vcruntime140.dll · vcruntime140_1.dll

다운로드 전 동의 절차가 없으며 다운로드나 GitHub 이용을 동의로 간주하지 않습니다. 설치·업데이트·복구에서 파일을 쓰기 전에 Setup이 명시적으로 동의를 요청합니다. **Decline** 또는 닫기로 취소할 수 있습니다. 변경 없는 정비와 게임 실행 때는 다시 묻지 않습니다. 수락만으로 DLL 재유통 권한이 생기지 않습니다.

런처·설치기 자체 코드는 GPL-3.0-or-later이며 기존 MIT 및 외부 라이선스는 유지됩니다. 독립 패치 `Play/QR-P086`은 `QR-P086.zip`과 같습니다. 적용기는 MIT, ATG 개작 범위는 CC BY-NC-SA 4.0입니다. `BUNDLE-NOTICE.md`와 `engine/NOTICE.md`의 출처·변경 이력과 원문을 보존하세요. 무료 운영 방침과 CRT 조건은 GPL·LGPL·MIT 코드의 상업 이용·수정·재배포·재결합 권리를 제한하지 않습니다.

[QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · [SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

- QR-P086/SHA256SUMS.txt SHA-256 5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98
- Play/Setup.exe SHA-256 219ed60bd6a54314261dfdf8bbcf12a8f7fabb596b334b8051a7cea09378a3cb
- Engine/node.exe (26.13.0 x64) SHA-256 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5
- pcsx2-qt.exe SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa

아래는 원문 이력입니다. 과거 파일명·공개 상태·구성 수량·해시·정책 초안은 당시 판본에만 해당합니다.

---

## Archive / rights/VC26L-KO.md

> KOF XI Online v0.6.0-beta.1 · Windows x64 (JP) · 사전 공개용 게시 전 후보. 아래 과거 판본·내부 검토 표시는 기술 이력이다. 현재 공급 안내는 rights/DELIVERY-KO.md, 조립은 Build-Notices.zip의 Assembly/BUILD-KO.md를 따른다.

# VC26L · 2026-12-26 · 로컬 검증 후보

이 문서가 종전 p9vc·VC26·VC26W 재현 기록의 판본과 패키지명 안내보다 우선한다. 공개 보류. 원래 권리와 예외는 그대로다.

## 정적 결합과 제공 자료

SoundTouch 2.3.3의 2.1 이상 허가 및 GCC 13.2.0 libiberty 일부의 GNU Library GPL 2 이상 허가에서 이번 제공에 LGPL 3을 선택했다. 원문 제13조 및 후속 판본 관계를 적용한다. 일반 GPL 전환이나 LGPL 3 전용 재허가가 아니다. rights/inputs-v3.tsv에서 core/recipe.json의 소스·객체·정적 라이브러리와 core/inputs.json의 해시를 대조할 수 있다. 헤더는 CMake 또는 include 관계다. 최종 기계어 잔존량을 표시하지 않는다. 별도 링크 허가와 저작권은 원문대로 적용한다. 빌드 밖 argv.c 등은 선택 대상에 넣지 않았다.

GPL 3 제6조 및 LGPL 3 제4조 (d)(0)에 따라 실행물과 함께 아래 세 ZIP을 같은 접근 조건으로 제공한다. 공개한다면 다운로드 시 같은 장소에서 무상으로 함께 받을 수 있도록 안내한다. 전체 소스 제공 방식이며 개인 수정과 수정 디버깅을 위한 역공학, 재결합을 허용한다. 설치본 KXI-NOTICES.txt 앞부분과 본문에 사용 고지·저작권·GPL 3 및 LGPL 3 전문이 있다. Setup의 View all notices에서도 볼 수 있다.

- Source-Core.zip의 core/v05-av-test-core/3rdparty/soundtouch와 demangler 및 해당 라이브러리 기반 수정 부분을 포함한 최소 대응 소스, 나머지 코어 전체와 빌드 자료를 사용한다. 정적 라이브러리는 소스로 제공한다.
- Source-Deps.zip의 deps-sources와 Source-Launcher.zip의 SDK 레시피, rights, launcher의 소스 및 조립 도구가 코어와 함께 재결합 가능한 대응 응용 코드와 의존 자료를 이룬다. 세 ZIP을 별도 깨끗한 작업 위치에 함께 푼다. 원 배포의 Play/payload를 외부 공급 입력으로 사용한다. 외부 구성품은 각자 허가를 따른다. Microsoft 개발 도구 및 Windows SDK는 별도 설치한다.
- 먼저 BUILD-KO.md와 REBUILD-KO.md에 따라 원본을 확인한다. 동일 ABI의 SoundTouch 구현만 수정할 때 별도 작업본에서 rights\relink.cmd core b123 relink01 을 실행한다. b123은 실제 원본 빌드 폴더로, relink01은 미존재 폴더로 지정한다. 이 도구는 libiberty에 적용하지 않는다.
- libiberty 또는 ABI 변경 시 원본과 분리한 개인 소스 사본에서 수정한 입력을 검토한다. core/inputs.json의 해당 경로 SHA-256만 새 값으로 기록하고 새 파일·옵션 변경 시 core/recipe.json과 의존 코드도 맞춘다. 원본 검증 자료는 별도 보존한다. core\build.cmd로 새 b숫자 폴더에 전체 코어를 빌드한다. 원본과의 일치 판정은 개인 변경물에 사용하지 않는다.
- 결과 pcsx2-qt.exe를 검토하고 SHA-256을 구한다. launcher 폴더에서 BUILD-APP-KO.md의 assemble.cjs → verify-input.cjs → compile.ps1 순서로 NEW_CORE 및 REVIEWED_SHA256을 지정한다. INPUT_PAYLOAD는 KXI-VC26L-Setup.zip의 Play/payload다. NEW_OUTPUT은 미존재 폴더로 지정한다. 원 배포의 검증을 해제하거나 설치 폴더에 임의 교체하지 않는다. 새 Play에서 개인용 새 설치를 사용한다. 이 과정에 배포자 개인 키는 필요하지 않으며 다른 빌드와의 온라인 호환은 보장하지 않는다.

## Microsoft 원본 5개만 적용

Visual Studio Community 2022 제4조와 REDIST 목록을 참조한다. x64 VC143 14.44.35211.0 핀은 launcher/crt.json과 COMPONENTS.tsv에 있다. 기존 공급·로드 대조를 재사용한다.

|파일|역할과 관측 근거|
|---|---|
|msvcp140.dll|C++ 표준 라이브러리, 코어 참조|
|msvcp140_1.dll|표준 라이브러리 ABI 확장, Qt6Gui 참조|
|msvcp140_2.dll|표준 라이브러리 ABI 확장, Qt6Gui 참조|
|vcruntime140.dll|컴파일러 런타임과 형식·예외 지원, 코어 참조|
|vcruntime140_1.dll|x64 예외 처리 확장, 코어 참조|

각 DLL을 MSVC와 통상 공급되며 컴파일러 자체와 구별되는 실행 지원으로 보는 GPL 3 제1조 System Libraries 경로를 검토했다. 앱 동봉만으로 탈락시키거나 전용 ABI를 무조건 표준이라고 가정하지 않는다. 각 파일의 통상 패키징·전용 기능 및 보호 문구의 충분성은 공개 전 판단 대상이다. 구판 FAQ만으로 결론 내리지 않는다.

KXI-NOTICES.txt 첫 부분은 배포자 제안 조건이다. 별도 권한 없는 DLL 단독 재배포를 허용하지 않는다. 설치·변경 적용 전에 Setup이 검증된 문구를 보여주고 명시적 동의를 받는다. 창 닫기와 거절은 중단한다. 사용자 식별·영수증 저장이나 매 실행 재동의는 없다. 재실행 시 설치 상태를 유지하며 무변경 정비는 생략한다. 조건이 바뀌면 고지 해시와 GUI·설치기 핀을 갱신하고 다음 변경 작업에서 새 문구에 동의받는다. 기존 설치나 다른 사람의 동의를 추정하지 않는다.

아래 문단은 이전 배포안이다. 현재 개발자 제공 정책은 CRT 1.2 및 DELIVERY-KO.md를 따른다.

> ZIP을 열면 이미 DLL에 접근 가능하다. 따라서 실제 배포 전에는 공급자가 재배포 자격 및 주된 실질 기능·보호·제한 요건을 확인하고 재배포자와 외부 사용자에게 전달 전에 같은 문안에 명시적 동의를 받는 경로를 마련한다. 재배포자에게도 같은 의무를 전달한다. 설치 동의는 선전달이나 재배포 자격을 증명하지 않는다. DLL 조건 없이 자유 소프트웨어의 소스·수정·재배포 권리를 보장한다. 문안이 부족하면 해당 조건만 보완하거나 별도 공식 런타임 공급을 검토한다. 독립 QR 패치는 별도다.

- https://visualstudio.microsoft.com/license-terms/vs2022-ga-community/
- https://learn.microsoft.com/en-us/visualstudio/releases/2022/redistribution
- https://www.gnu.org/licenses/gpl-3.0.html
- https://www.gnu.org/licenses/lgpl-3.0.html
