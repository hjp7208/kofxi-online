# Assembly/BUILD-KO.md · v0.6.0-beta.1 · Windows x64 (JP)

[English](#en) · [日本語](#ja) · [简体中文](#zh-cn) · [한국어](#ko)

<a name="en"></a>

## English

This guide covers the published pre-release. Names ending in `-KO` are retained for compatibility. Earlier labels and review notes record history. Original license texts and third-party notices govern their respective components.

For a normal install use only the Setup ZIP. For managed assembly use a fresh short Windows x64 path, Python 3.10+, Windows PowerShell and the .NET Framework 4.8 x64 compiler. Verify every ZIP against the current SHA256SUMS.txt. Extract Source-Launcher.zip to src, the installer to input and Build-Notices.zip to build. Leave QR-P086.zip intact beside them. Run the command below from their parent. The guide is the installer’s own README-KO.md. No game or personal installation is needed.

~~~powershell
python -B build/Assembly/assemble.py src/launcher input/Play/payload QR-P086.zip new input/README-KO.md
~~~

The output is new/Setup.zip. Use an unused destination. Review COMPONENTS.tsv, INSTALL-FILES.sha256, launcher/base.json, crt.json and the supplier terms first. Preserve Engine/NODE-LICENSE.rtf. The standard script rebuilds GUI and Setup. This documentation revision rebuilt only Setup against the original GUI hash and the new QR list. Build times, IDs and resulting pins may differ. Recheck every changed input, signature and update target. Never substitute a private build into an installed release.

Extract Source-Launcher.zip, Source-Core.zip and Source-Deps.zip together in a new short writable directory. Use the release ZIP’s Play/payload as read-only input. GitHub’s automatic source archive alone omits core and dependency inputs. Developer tools are listed below. Run builds serially. Keep PDBs, response files, objects, temporary files, logs and personal paths local. Review any hash mismatch before continuing. Rebuilding does not guarantee bit identity or online compatibility.

For this distribution the project selected LGPL 3 under permitted later-version options for SoundTouch 2.3.3 and eligible GCC 13.2.0 libiberty inputs only. This does not convert them to ordinary GPL or remove earlier grants, exceptions or copyrights. See rights/inputs-v3.tsv, core/recipe.json and core/inputs.json. The three free source archives provide the library and application materials for rebuilding and relinking under GPL 3 §6 and LGPL 3 §4(d)(0). Personal modification and reverse engineering for debugging such modifications are permitted. Read KXI-NOTICES.txt or View all notices.

[QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · [SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

- QR-P086/SHA256SUMS.txt SHA-256 5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98
- Play/Setup.exe SHA-256 7e25749334454c4bcaf35d61096d14a61795e64ddaaf9bf000037e2e50ebad65
- Engine/node.exe (26.13.0 x64) SHA-256 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5
- pcsx2-qt.exe SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa

Historical record in the original language. Earlier filenames, release status, package counts, hashes and proposed policies apply to those revisions only.

<a name="ja"></a>

## 日本語

公開中のプレリリースの手引きです。互換性のためファイル名の `-KO` を残しています。旧版名や審査記録は当時のものです。各構成要素には元のライセンス本文と第三者の告知が適用されます。

通常のインストールには Setup ZIP だけを使います。管理コードの組み立てには Windows x64 の短い新規パス、Python 3.10 以上、Windows PowerShell、.NET Framework 4.8 x64 コンパイラが必要です。現行 SHA256SUMS.txt と全 ZIP を照合し、Source-Launcher.zip は src、インストール ZIP は input、Build-Notices.zip は build に展開します。QR-P086.zip は同じ階層に未展開で置き、親から下記を実行します。インストール ZIP 内の README-KO.md を使います。ゲームや個人のインストール先は不要です。

~~~powershell
python -B build/Assembly/assemble.py src/launcher input/Play/payload QR-P086.zip new input/README-KO.md
~~~

出力は new/Setup.zip です。未使用の出力先を指定します。先に COMPONENTS.tsv、INSTALL-FILES.sha256、launcher/base.json、crt.json と提供条件を確認し、Engine/NODE-LICENSE.rtf を保持します。通常スクリプトは GUI と Setup を作り直します。今回は既存 GUI のハッシュと新しい QR 一覧で Setup のみを再構築しました。時刻、ID、結果のハッシュは変わり得ます。変更入力、署名、更新対象を確認し、インストール済みの版に個人ビルドを上書きしないでください。

新しい短い書き込み可能なパスに Source-Launcher.zip、Source-Core.zip、Source-Deps.zip を一緒に展開します。配布 ZIP の Play/payload は読み取り専用入力です。GitHub 自動生成ソースだけではコアと依存入力が不足します。下記の開発ツールで直列にビルドし、PDB、応答ファイル、オブジェクト、一時ファイル、ログ、個人パスは配布しません。ハッシュ不一致は確認してから進めます。ビット一致とオンライン互換性は保証されません。

今回の配布では後続版を選べる SoundTouch 2.3.3 と対象 GCC 13.2.0 libiberty 入力だけに LGPL 3 を選択しました。通常 GPL への変更や旧許諾、例外、著作権の削除ではありません。rights/inputs-v3.tsv、core/recipe.json、core/inputs.json を参照してください。GPL 3 第6条と LGPL 3 第4条(d)(0) に沿い、無料のソース3点にライブラリとアプリの再構築・再リンク資料を用意しています。個人用改変とそのデバッグのためのリバースエンジニアリングを認めます。KXI-NOTICES.txt または View all notices を参照してください。

[QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · [SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

- QR-P086/SHA256SUMS.txt SHA-256 5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98
- Play/Setup.exe SHA-256 7e25749334454c4bcaf35d61096d14a61795e64ddaaf9bf000037e2e50ebad65
- Engine/node.exe (26.13.0 x64) SHA-256 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5
- pcsx2-qt.exe SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa

以下は原語の履歴です。以前のファイル名、公開状況、構成数、ハッシュ、方針案は当時の版に限ります。

<a name="zh-cn"></a>

## 简体中文

本文适用于已发布的预发行版。为兼容原有路径，保留文件名中的 `-KO`。旧版本名称和审核记录反映当时的情况。各组件以原始许可条款和第三方声明为准。

普通安装只需 Setup ZIP。托管程序组装需要新的 Windows x64 短路径、Python 3.10 以上、Windows PowerShell 和 .NET Framework 4.8 x64 编译器。用当前 SHA256SUMS.txt 校验各 ZIP。把 Source-Launcher.zip、安装包和 Build-Notices.zip 分别解压到 src、input、build。将 QR-P086.zip 原样放在同一层，在父目录执行下方命令。使用安装包内的 README-KO.md。不需要游戏或个人安装目录。

~~~powershell
python -B build/Assembly/assemble.py src/launcher input/Play/payload QR-P086.zip new input/README-KO.md
~~~

输出为 new/Setup.zip，须使用未占用的目标。先核对 COMPONENTS.tsv、INSTALL-FILES.sha256、launcher/base.json、crt.json 和供应方条款。保留 Engine/NODE-LICENSE.rtf。标准脚本重建 GUI 和 Setup。本次文档修订仅根据原 GUI 哈希和新 QR 清单重建 Setup。时间、ID 和校验值可能不同。请复核变更输入、签名和更新目标，不要用个人构建覆盖已安装版本。

将 Source-Launcher.zip、Source-Core.zip、Source-Deps.zip 一起解压到新的可写短路径。只读使用发布安装包中的 Play/payload。GitHub 自动源码包不含全部核心和依赖输入。用以下开发工具串行构建。PDB、响应文件、对象、临时文件、日志和个人路径只留本地。哈希不符时先查明原因。重新构建不能保证逐位一致或联机兼容。

此次仅对允许选择后续版本的 SoundTouch 2.3.3 和适用的 GCC 13.2.0 libiberty 输入选择 LGPL 3。未改用普通 GPL，也不撤销旧许可、例外或版权。见 rights/inputs-v3.tsv、core/recipe.json 和 core/inputs.json。按 GPL 3 第6条及 LGPL 3 第4条(d)(0)，三个免费源码包提供重新构建和链接所需的库及应用程序材料。允许个人修改和为调试这些修改进行逆向工程。请阅读 KXI-NOTICES.txt 或 View all notices。

[QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · [SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

- QR-P086/SHA256SUMS.txt SHA-256 5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98
- Play/Setup.exe SHA-256 7e25749334454c4bcaf35d61096d14a61795e64ddaaf9bf000037e2e50ebad65
- Engine/node.exe (26.13.0 x64) SHA-256 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5
- pcsx2-qt.exe SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa

下方保留原文历史记录。旧文件名、发布状态、文件数、哈希值和政策草案仅对应当时的版本。

<a name="ko"></a>

## 한국어

현재 공개된 사전판 안내입니다. 호환성을 위해 파일명의 `-KO`를 유지합니다. 과거 판본명과 검토 기록은 당시 이력입니다. 각 구성 요소에는 해당 라이선스 원문과 제삼자 고지가 적용됩니다.

일반 설치는 Setup ZIP 하나만 필요합니다. 관리형 조립에는 새 Windows x64 짧은 경로, Python 3.10 이상, Windows PowerShell, .NET Framework 4.8 x64 컴파일러를 사용하세요. 현재 SHA256SUMS.txt로 ZIP을 대조하세요. Source-Launcher.zip을 src, 설치 ZIP을 input, Build-Notices.zip을 build에 풀고 QR-P086.zip은 그대로 나란히 둡니다. 상위에서 아래 명령을 실행하세요. 안내는 설치 ZIP 안의 README-KO.md를 사용합니다. 게임이나 개인 설치본은 필요 없습니다.

~~~powershell
python -B build/Assembly/assemble.py src/launcher input/Play/payload QR-P086.zip new input/README-KO.md
~~~

출력은 new/Setup.zip입니다. 새 출력 위치를 지정하세요. COMPONENTS.tsv, INSTALL-FILES.sha256, launcher/base.json, crt.json과 공급 조건을 확인하고 Engine/NODE-LICENSE.rtf를 유지하세요. 표준 스크립트는 GUI와 Setup을 모두 빌드합니다. 이번 문서 개정은 기존 GUI 해시와 새 QR 목록으로 Setup만 다시 빌드했습니다. 시각·ID·핀은 달라질 수 있습니다. 변경 입력·서명·업데이트 대상을 다시 확인하고 개인 빌드를 설치본에 덮어쓰지 마세요.

Source-Launcher.zip, Source-Core.zip, Source-Deps.zip을 쓰기 가능한 새 짧은 경로에 함께 푸세요. 배포 ZIP의 Play/payload는 읽기 전용 입력입니다. GitHub 자동 소스에는 코어·의존 입력이 빠집니다. 아래 개발 도구로 직렬 빌드하고 PDB·응답 파일·객체·임시 파일·로그·개인 경로는 로컬에만 두세요. 해시가 다르면 원인부터 확인하세요. 비트 동일성과 온라인 호환은 보장되지 않습니다.

이번 제공에는 후속 판본 선택이 허용된 SoundTouch 2.3.3과 GCC 13.2.0 libiberty 해당 입력에만 LGPL 3을 선택했습니다. 일반 GPL로 전환하거나 기존 허가·예외·저작권을 없애지 않습니다. rights/inputs-v3.tsv, core/recipe.json, core/inputs.json을 참조하세요. GPL 3 제6조 및 LGPL 3 제4조(d)(0)에 따라 무료 소스 3개에 라이브러리와 응용 코드의 재빌드·재결합 자료를 제공합니다. 개인 수정과 그 디버깅을 위한 역공학을 허용합니다. KXI-NOTICES.txt 또는 View all notices를 확인하세요.

[QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · [SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

- QR-P086/SHA256SUMS.txt SHA-256 5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98
- Play/Setup.exe SHA-256 7e25749334454c4bcaf35d61096d14a61795e64ddaaf9bf000037e2e50ebad65
- Engine/node.exe (26.13.0 x64) SHA-256 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5
- pcsx2-qt.exe SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa

아래는 원문 이력입니다. 과거 파일명·공개 상태·구성 수량·해시·정책 초안은 당시 판본에만 해당합니다.

---

## Archive / Assembly/BUILD-KO.md

# KOF XI Online v0.6.0-beta.1 · 현행 조립 및 재결합

2026-12-27 사전 공개용 게시 전 후보. 이 안내와 rights/DELIVERY-KO.md가 VC26 계열의 과거 조립·공급 순서보다 우선한다. 이전 변환기와 이전 selective.json, 이관 전 후보, 개발자 개인 폴더, 게임 이미지가 필요 없다.

1. Windows x64의 새 짧은 로컬 폴더에 자산 SHA256SUMS.txt와 각 ZIP을 대조한다. Source-Launcher.zip을 src, 설치 ZIP을 input, Build-Notices.zip을 build에 각각 전체 해제한다. 같은 위치에 QR-P086.zip을 그대로 둔다. 설치 ZIP 루트의 README-KO.md를 사용한다.
2. Python 3.10 이상, Windows PowerShell, .NET Framework 4.8 x64 컴파일러와 신뢰하는 현행 입력을 사용한다. 아래 명령은 이 폴더에서 실행한다.

    python -B build/Assembly/assemble.py src/launcher input/Play/payload QR-P086.zip new input/README-KO.md

3. new/Setup.zip이 결과다. 입력 파일은 수정하지 않는다. 컴파일 시각·어셈블리 ID 및 GUI/Setup 핀과 ZIP 해시는 달라질 수 있다. 실제 배포에는 각 빌드별 목록·서명 여부·해시 및 업데이트 대상 검증을 별도로 맞춘다. 임의 로컬 빌드를 기존 설치의 공인 업데이트로 간주하지 않는다.

배포 원형 재조립은 input/Play/payload에서 외부 파일과 네이티브 파일만 참조한다. 개별 해시와 공급처는 COMPONENTS.tsv, INSTALL-FILES.sha256, launcher/base.json, crt.json을 따른다. Engine/node.exe는 Node.js 26.13.0 Windows x64 원본 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5이며 같은 위치의 NODE-LICENSE.rtf를 유지한다. CRT 5개는 runtime과 CRT-TERMS.txt 참조. 원형 조립에서 입력 ZIP 전체의 무결성과 각 공급 파일의 사용 권한을 먼저 확인한다. Microsoft DLL 권한은 다른 소스의 취득 조건이 아니다.

Source-Core와 Source-Deps는 별도 개발 경로에 함께 풀고 Source-Launcher의 SDK 레시피·rights와 함께 사용한다. REBUILD-KO.md의 기술 이력, BUILD-KO.md, rights/BUILD-RIGHTS-KO.md, rights/VC26L-KO.md의 정적 재결합 및 rights/relink.cmd, dll7.cmd 절차를 유지한다. 수정 코어는 직접 검토한 새 SHA-256과 함께 launcher/BUILD-APP-KO.md의 assemble.cjs 인수로 전달하고 compile.ps1로 해당 핀을 반영한다. 자체 수정판은 이 원형 재조립 스크립트의 고정 핀 검사를 그대로 통과하는 대상이 아니다. 별도 허가로 준비한 런타임 사용 가능. GitHub 자동 Source code만으로는 전체 자료를 대체하지 않는다.

QR-P086은 현재 편집본이 최초 입력이다. 소스의 이전 VC26L·VC26W·RC3 표기와 과거 빌드 명칭은 원문·이력 보존용이다. 기존 최초 이관 도구는 내부 이력에만 남긴다.
