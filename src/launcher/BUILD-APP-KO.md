# launcher/BUILD-APP-KO.md · v0.6.0-beta.1 · Windows x64 (JP)

[English](#en) · [日本語](#ja) · [简体中文](#zh-cn) · [한국어](#ko)

<a name="en"></a>

## English

This guide covers the published pre-release. Names ending in `-KO` are retained for compatibility. Earlier labels and review notes record history. Original license texts and third-party notices govern their respective components.

Extract Source-Launcher.zip, Source-Core.zip and Source-Deps.zip together in a new short writable directory. Use the release ZIP’s Play/payload as read-only input. GitHub’s automatic source archive alone omits core and dependency inputs. Developer tools are listed below. Run builds serially. Keep PDBs, response files, objects, temporary files, logs and personal paths local. Review any hash mismatch before continuing. Rebuilding does not guarantee bit identity or online compatibility.

Windows x64 · Windows PowerShell · VS 2022 Build Tools · MSVC 14.44.35207 x64 · Windows SDK 10.0.26100.0 · Node.js 26 · Git for Windows · patch · tar · Ninja · CMake · Python 3.10+ · NASM

For the stock kit use Assembly/BUILD-KO.md in Build-Notices.zip. For an independently reviewed core use the commands below from launcher. Set INPUT_PAYLOAD to the extracted Play/payload, NEW_CORE to your executable, REVIEWED_SHA256 to its verified digest and NEW_OUTPUT to a nonexistent folder. Keep the original kit together with Play/Setup.exe and Play/payload in a fresh private copy. Include Play/QR-P086 and CRT-TERMS.txt. Use the verified Engine and runtime inputs. Do not disable catalog, GUI or QR checks.

~~~powershell
node assemble.cjs INPUT_PAYLOAD NEW_OUTPUT NEW_CORE REVIEWED_SHA256 INPUT_PAYLOAD/Engine VC_REDIST_X64_MICROSOFT.VC143.CRT
node verify-input.cjs NEW_OUTPUT REVIEWED_SHA256
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File compile.ps1 NEW_OUTPUT
~~~

For a normal install use only the Setup ZIP. For managed assembly use a fresh short Windows x64 path, Python 3.10+, Windows PowerShell and the .NET Framework 4.8 x64 compiler. Verify every ZIP against the current SHA256SUMS.txt. Extract Source-Launcher.zip to src, the installer to input and Build-Notices.zip to build. Leave QR-P086.zip intact beside them. Run the command below from their parent. The guide is the installer’s own README-KO.md. No game or personal installation is needed.

~~~powershell
python -B build/Assembly/assemble.py src/launcher input/Play/payload QR-P086.zip new input/README-KO.md
~~~

The output is new/Setup.zip. Use an unused destination. Review COMPONENTS.tsv, INSTALL-FILES.sha256, launcher/base.json, crt.json and the supplier terms first. Preserve Engine/NODE-LICENSE.rtf. The standard script rebuilds GUI and Setup. This documentation revision rebuilt only Setup against the original GUI hash and the new QR list. Build times, IDs and resulting pins may differ. Recheck every changed input, signature and update target. Never substitute a private build into an installed release.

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

標準構成は Build-Notices.zip の Assembly/BUILD-KO.md に従います。確認した別コアには launcher から下記を実行します。INPUT_PAYLOAD は展開した Play/payload、NEW_CORE は実行ファイル、REVIEWED_SHA256 は確認済みハッシュ、NEW_OUTPUT は未作成フォルダーです。新しい個人用コピーに Play/Setup.exe、Play/payload、Play/QR-P086、CRT-TERMS.txt を揃えます。確認済み Engine と runtime を使用し、一覧、GUI、QR の検査を無効化しないでください。

~~~powershell
node assemble.cjs INPUT_PAYLOAD NEW_OUTPUT NEW_CORE REVIEWED_SHA256 INPUT_PAYLOAD/Engine VC_REDIST_X64_MICROSOFT.VC143.CRT
node verify-input.cjs NEW_OUTPUT REVIEWED_SHA256
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File compile.ps1 NEW_OUTPUT
~~~

通常のインストールには Setup ZIP だけを使います。管理コードの組み立てには Windows x64 の短い新規パス、Python 3.10 以上、Windows PowerShell、.NET Framework 4.8 x64 コンパイラが必要です。現行 SHA256SUMS.txt と全 ZIP を照合し、Source-Launcher.zip は src、インストール ZIP は input、Build-Notices.zip は build に展開します。QR-P086.zip は同じ階層に未展開で置き、親から下記を実行します。インストール ZIP 内の README-KO.md を使います。ゲームや個人のインストール先は不要です。

~~~powershell
python -B build/Assembly/assemble.py src/launcher input/Play/payload QR-P086.zip new input/README-KO.md
~~~

出力は new/Setup.zip です。未使用の出力先を指定します。先に COMPONENTS.tsv、INSTALL-FILES.sha256、launcher/base.json、crt.json と提供条件を確認し、Engine/NODE-LICENSE.rtf を保持します。通常スクリプトは GUI と Setup を作り直します。今回は既存 GUI のハッシュと新しい QR 一覧で Setup のみを再構築しました。時刻、ID、結果のハッシュは変わり得ます。変更入力、署名、更新対象を確認し、インストール済みの版に個人ビルドを上書きしないでください。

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

标准组装见 Build-Notices.zip 的 Assembly/BUILD-KO.md。独立审查过的核心请在 launcher 中执行下列命令。INPUT_PAYLOAD 为解压后的 Play/payload，NEW_CORE 为可执行文件，REVIEWED_SHA256 为核实后的哈希，NEW_OUTPUT 为尚不存在的目录。新的个人副本应保留 Play/Setup.exe、Play/payload、Play/QR-P086 和 CRT-TERMS.txt。使用验证过的 Engine 和 runtime，不要关闭目录、GUI 或 QR 检查。

~~~powershell
node assemble.cjs INPUT_PAYLOAD NEW_OUTPUT NEW_CORE REVIEWED_SHA256 INPUT_PAYLOAD/Engine VC_REDIST_X64_MICROSOFT.VC143.CRT
node verify-input.cjs NEW_OUTPUT REVIEWED_SHA256
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File compile.ps1 NEW_OUTPUT
~~~

普通安装只需 Setup ZIP。托管程序组装需要新的 Windows x64 短路径、Python 3.10 以上、Windows PowerShell 和 .NET Framework 4.8 x64 编译器。用当前 SHA256SUMS.txt 校验各 ZIP。把 Source-Launcher.zip、安装包和 Build-Notices.zip 分别解压到 src、input、build。将 QR-P086.zip 原样放在同一层，在父目录执行下方命令。使用安装包内的 README-KO.md。不需要游戏或个人安装目录。

~~~powershell
python -B build/Assembly/assemble.py src/launcher input/Play/payload QR-P086.zip new input/README-KO.md
~~~

输出为 new/Setup.zip，须使用未占用的目标。先核对 COMPONENTS.tsv、INSTALL-FILES.sha256、launcher/base.json、crt.json 和供应方条款。保留 Engine/NODE-LICENSE.rtf。标准脚本重建 GUI 和 Setup。本次文档修订仅根据原 GUI 哈希和新 QR 清单重建 Setup。时间、ID 和校验值可能不同。请复核变更输入、签名和更新目标，不要用个人构建覆盖已安装版本。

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

표준 조립은 Build-Notices.zip의 Assembly/BUILD-KO.md를 따르세요. 별도로 검토한 코어는 launcher에서 아래 명령을 실행하세요. INPUT_PAYLOAD는 압축을 푼 Play/payload, NEW_CORE는 실행 파일, REVIEWED_SHA256은 검토한 해시, NEW_OUTPUT은 미존재 폴더입니다. 새 개인용 사본에 Play/Setup.exe, Play/payload, Play/QR-P086과 CRT-TERMS.txt를 함께 두세요. 검증한 Engine과 runtime을 사용하고 목록·GUI·QR 검증을 끄지 마세요.

~~~powershell
node assemble.cjs INPUT_PAYLOAD NEW_OUTPUT NEW_CORE REVIEWED_SHA256 INPUT_PAYLOAD/Engine VC_REDIST_X64_MICROSOFT.VC143.CRT
node verify-input.cjs NEW_OUTPUT REVIEWED_SHA256
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File compile.ps1 NEW_OUTPUT
~~~

일반 설치는 Setup ZIP 하나만 필요합니다. 관리형 조립에는 새 Windows x64 짧은 경로, Python 3.10 이상, Windows PowerShell, .NET Framework 4.8 x64 컴파일러를 사용하세요. 현재 SHA256SUMS.txt로 ZIP을 대조하세요. Source-Launcher.zip을 src, 설치 ZIP을 input, Build-Notices.zip을 build에 풀고 QR-P086.zip은 그대로 나란히 둡니다. 상위에서 아래 명령을 실행하세요. 안내는 설치 ZIP 안의 README-KO.md를 사용합니다. 게임이나 개인 설치본은 필요 없습니다.

~~~powershell
python -B build/Assembly/assemble.py src/launcher input/Play/payload QR-P086.zip new input/README-KO.md
~~~

출력은 new/Setup.zip입니다. 새 출력 위치를 지정하세요. COMPONENTS.tsv, INSTALL-FILES.sha256, launcher/base.json, crt.json과 공급 조건을 확인하고 Engine/NODE-LICENSE.rtf를 유지하세요. 표준 스크립트는 GUI와 Setup을 모두 빌드합니다. 이번 문서 개정은 기존 GUI 해시와 새 QR 목록으로 Setup만 다시 빌드했습니다. 시각·ID·핀은 달라질 수 있습니다. 변경 입력·서명·업데이트 대상을 다시 확인하고 개인 빌드를 설치본에 덮어쓰지 마세요.

[QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · [SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

- QR-P086/SHA256SUMS.txt SHA-256 5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98
- Play/Setup.exe SHA-256 7e25749334454c4bcaf35d61096d14a61795e64ddaaf9bf000037e2e50ebad65
- Engine/node.exe (26.13.0 x64) SHA-256 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5
- pcsx2-qt.exe SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa

아래는 원문 이력입니다. 과거 파일명·공개 상태·구성 수량·해시·정책 초안은 당시 판본에만 해당합니다.

---

## Archive / launcher/BUILD-APP-KO.md

> KOF XI Online v0.6.0-beta.1 · Windows x64 (JP) · 사전 공개용 게시 전 후보. 아래 과거 판본·내부 검토 표시는 기술 이력이다. 현재 공급 안내는 rights/DELIVERY-KO.md, 조립은 Build-Notices.zip의 Assembly/BUILD-KO.md를 따른다.

> VC26L · 아래는 이전 빌드 이력이다. 현행 판본·재결합 안내는 Source-Launcher.zip / rights/VC26L-KO.md를 따른다.

# p9vc 일반판 로컬 검증용 조립
Source-Core.zip과 RC2에서 내용이 그대로 유지된 Source-Deps.zip을 같은 위치에 풀고 BUILD-KO.md를 따른다. Source-Launcher.zip은 launcher와 sdk-recipe 폴더를 제공한다. 외부 SDK·Windows 개발 도구·.NET Framework·Node.js가 필요하다. 배포 승인 전 내부 대조용이다.

외부 의존 파일은 KOFXI-v0.6-min-Setup.zip의 Play/payload 구조를 입력으로 사용한다. base.json의 external 및 code를 검사한다. GameIndex는 app에서 생성하며 hold는 비어 있다. 사용자 설치본이나 개인 설정은 입력하지 않는다. 새 코어의 SHA-256을 검토한 후 launcher에서 실행한다.

    node assemble.cjs INPUT_PAYLOAD NEW_OUTPUT NEW_CORE REVIEWED_SHA256 INPUT_PAYLOAD/Engine VC_REDIST_X64_MICROSOFT.VC143.CRT
    node verify-input.cjs NEW_OUTPUT REVIEWED_SHA256
    powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File compile.ps1 NEW_OUTPUT

재빌드로 해시가 달라지면 원인을 검토해야 하며 기존 핀을 무단 갱신하면 안 된다. 결과는 NEW_OUTPUT/Play의 Setup.exe와 payload 전체다. 외부 아카이브, 정적 라이브러리와 재빌드 조건은 코어 자료 및 sdk-recipe를 참조한다.

QR 개작 이미지와 게임, BIOS는 포함하지 않는다. 사용자 보유 호환 이미지의 해시와 명령을 검사한 다음 메모리에서 프로브를 만든다. 로컬 생성만으로 개작 자료의 권리 문제가 해결되지는 않는다. 세부 조건은 LICENSE.md 및 app/KXI-NOTICES.txt에 있다.

전용 Node.js와 동봉 고지는 배포용 설치 사본의 Engine 폴더 입력으로 검증한다. 개발용 Node는 최종 사용자 설치 요건에 포함되지 않는다.
