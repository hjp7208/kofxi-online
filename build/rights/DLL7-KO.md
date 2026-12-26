# rights/DLL7-KO.md · v0.6.0-beta.1 · Windows x64 (JP)

[English](#en) · [日本語](#ja) · [简体中文](#zh-cn) · [한국어](#ko)

<a name="en"></a>

## English

This guide covers the published pre-release. Names ending in `-KO` are retained for compatibility. Earlier labels and review notes record history. Original license texts and third-party notices govern their respective components.

Extract Source-Launcher.zip, Source-Core.zip and Source-Deps.zip together in a new short writable directory. Use the release ZIP’s Play/payload as read-only input. GitHub’s automatic source archive alone omits core and dependency inputs. Developer tools are listed below. Run builds serially. Keep PDBs, response files, objects, temporary files, logs and personal paths local. Review any hash mismatch before continuing. Rebuilding does not guarantee bit identity or online compatibility.

Windows x64 · Windows PowerShell · VS 2022 Build Tools · MSVC 14.44.35207 x64 · Windows SDK 10.0.26100.0 · Node.js 26 · Git for Windows · patch · tar · Ninja · CMake · Python 3.10+ · NASM

This SDK step is independent of core and SoundTouch relinking. Keep trusted Ninja files, generated headers, PCH, OBJ, RES and libraries in their original build tree with deps beside deps-inputs. Installed DLLs alone are insufficient. Use Ninja with compdb -x. The optional last argument specifies ninja.exe, otherwise use PATH. Review commands before building. The plan queries Ninja and writes local files. Build regenerates commands into a new short ASCII directory and never runs the plan folder.

~~~powershell
node rights\dll7.cjs --plan C:\KxiDeps\deps-inputs plan7
.\rights\dll7.cmd --build C:\KxiDeps\deps-inputs build7
node rights\verify-dll7.cjs Play\payload\KOFXI-v06-QR-Order\runtime build7
~~~

Check dll7.json and dll7.tsv. Recompile only the ten pinned inputs (Qt 6.9.0 Widgets 2, TIFF 1, SDL 3.2.14 7) with relative paths and /d1trimfile. Core, Gui, Network and Svg reuse objects. Check exports, imports, paths, /MANIFEST:EMBED and /PDBALTPATH. verify-dll7.cjs pins all seven references before comparing exact hashes, normalized metadata and .text separately. Investigate other differences. The historical 0/7 exact and 7/7 normalized result is not a new-machine guarantee.

Historical record in the original language. Earlier filenames, release status, package counts, hashes and proposed policies apply to those revisions only.

<a name="ja"></a>

## 日本語

公開中のプレリリースの手引きです。互換性のためファイル名の `-KO` を残しています。旧版名や審査記録は当時のものです。各構成要素には元のライセンス本文と第三者の告知が適用されます。

新しい短い書き込み可能なパスに Source-Launcher.zip、Source-Core.zip、Source-Deps.zip を一緒に展開します。配布 ZIP の Play/payload は読み取り専用入力です。GitHub 自動生成ソースだけではコアと依存入力が不足します。下記の開発ツールで直列にビルドし、PDB、応答ファイル、オブジェクト、一時ファイル、ログ、個人パスは配布しません。ハッシュ不一致は確認してから進めます。ビット一致とオンライン互換性は保証されません。

Windows x64 · Windows PowerShell · VS 2022 Build Tools · MSVC 14.44.35207 x64 · Windows SDK 10.0.26100.0 · Node.js 26 · Git for Windows · patch · tar · Ninja · CMake · Python 3.10+ · NASM

この SDK 工程はコアや SoundTouch の再リンクと独立しています。信頼できる Ninja ファイル、生成ヘッダー、PCH、OBJ、RES、ライブラリを元のツリーに保ち、deps と deps-inputs を並べます。インストール済み DLL だけでは足りません。compdb -x 対応の Ninja を使い、任意の末尾引数で ninja.exe を指定するか PATH を利用します。計画は Ninja の照会とローカル書き出しのみです。確認後のビルドは計画を実行せず、新規の短い ASCII パスで命令を再生成します。

~~~powershell
node rights\dll7.cjs --plan C:\KxiDeps\deps-inputs plan7
.\rights\dll7.cmd --build C:\KxiDeps\deps-inputs build7
node rights\verify-dll7.cjs Play\payload\KOFXI-v06-QR-Order\runtime build7
~~~

dll7.json と dll7.tsv を照合し、固定10入力（Qt 6.9.0 Widgets 2、TIFF 1、SDL 3.2.14 7）のみ相対パスと /d1trimfile で再コンパイルします。Core、Gui、Network、Svg はオブジェクト再利用です。入出力シンボル、パス、/MANIFEST:EMBED と /PDBALTPATH を確認します。verify-dll7.cjs は7参照を検証してから完全一致、メタデータ正規化、.text を別々に比較します。他の差異は調査します。過去の完全一致0/7、正規化7/7は別環境での保証ではありません。

以下は原語の履歴です。以前のファイル名、公開状況、構成数、ハッシュ、方針案は当時の版に限ります。

<a name="zh-cn"></a>

## 简体中文

本文适用于已发布的预发行版。为兼容原有路径，保留文件名中的 `-KO`。旧版本名称和审核记录反映当时的情况。各组件以原始许可条款和第三方声明为准。

将 Source-Launcher.zip、Source-Core.zip、Source-Deps.zip 一起解压到新的可写短路径。只读使用发布安装包中的 Play/payload。GitHub 自动源码包不含全部核心和依赖输入。用以下开发工具串行构建。PDB、响应文件、对象、临时文件、日志和个人路径只留本地。哈希不符时先查明原因。重新构建不能保证逐位一致或联机兼容。

Windows x64 · Windows PowerShell · VS 2022 Build Tools · MSVC 14.44.35207 x64 · Windows SDK 10.0.26100.0 · Node.js 26 · Git for Windows · patch · tar · Ninja · CMake · Python 3.10+ · NASM

该 SDK 步骤与核心和 SoundTouch 重新链接无关。保留可信的原构建树、Ninja 文件、生成头、PCH、OBJ、RES 和库，deps 与 deps-inputs 并列。只有已安装 DLL 不够。使用支持 compdb -x 的 Ninja。末尾可选参数指定 ninja.exe，省略时使用 PATH。计划阶段仅查询 Ninja 并写入本地文件。检查后在新 ASCII 短目录中重新生成命令构建，不执行计划目录。

~~~powershell
node rights\dll7.cjs --plan C:\KxiDeps\deps-inputs plan7
.\rights\dll7.cmd --build C:\KxiDeps\deps-inputs build7
node rights\verify-dll7.cjs Play\payload\KOFXI-v06-QR-Order\runtime build7
~~~

核对 dll7.json 和 dll7.tsv。仅对固定的十个输入（Qt 6.9.0 Widgets 2、TIFF 1、SDL 3.2.14 7）使用相对路径及 /d1trimfile 重编译。Core、Gui、Network、Svg 复用对象。检查导入导出、路径、/MANIFEST:EMBED 和 /PDBALTPATH。verify-dll7.cjs 先验证七个参考文件，再分别比较精确哈希、元数据归一化和 .text。其余差异需调查。历史精确 0/7、归一化 7/7 不保证新机器结果。

下方保留原文历史记录。旧文件名、发布状态、文件数、哈希值和政策草案仅对应当时的版本。

<a name="ko"></a>

## 한국어

현재 공개된 사전판 안내입니다. 호환성을 위해 파일명의 `-KO`를 유지합니다. 과거 판본명과 검토 기록은 당시 이력입니다. 각 구성 요소에는 해당 라이선스 원문과 제삼자 고지가 적용됩니다.

Source-Launcher.zip, Source-Core.zip, Source-Deps.zip을 쓰기 가능한 새 짧은 경로에 함께 푸세요. 배포 ZIP의 Play/payload는 읽기 전용 입력입니다. GitHub 자동 소스에는 코어·의존 입력이 빠집니다. 아래 개발 도구로 직렬 빌드하고 PDB·응답 파일·객체·임시 파일·로그·개인 경로는 로컬에만 두세요. 해시가 다르면 원인부터 확인하세요. 비트 동일성과 온라인 호환은 보장되지 않습니다.

Windows x64 · Windows PowerShell · VS 2022 Build Tools · MSVC 14.44.35207 x64 · Windows SDK 10.0.26100.0 · Node.js 26 · Git for Windows · patch · tar · Ninja · CMake · Python 3.10+ · NASM

코어·SoundTouch 재링크와 별도인 SDK 단계입니다. 신뢰하는 Ninja 파일, 생성 헤더, PCH, OBJ, RES와 라이브러리를 원 빌드 트리에 유지하고 deps와 deps-inputs를 나란히 둡니다. 설치 DLL만으로는 부족합니다. compdb -x 지원 Ninja를 사용하세요. 마지막 선택 인수는 ninja.exe이며 생략하면 PATH를 사용합니다. 계획은 Ninja 조회와 로컬 작성만 합니다. 명령 확인 후 빌드는 계획 폴더를 실행하지 않고 짧은 새 ASCII 경로에 명령을 다시 만듭니다.

~~~powershell
node rights\dll7.cjs --plan C:\KxiDeps\deps-inputs plan7
.\rights\dll7.cmd --build C:\KxiDeps\deps-inputs build7
node rights\verify-dll7.cjs Play\payload\KOFXI-v06-QR-Order\runtime build7
~~~

dll7.json과 dll7.tsv를 확인하세요. 고정 입력 10개(Qt 6.9.0 Widgets 2, TIFF 1, SDL 3.2.14 7)만 상대 경로와 /d1trimfile로 재컴파일합니다. Core·Gui·Network·Svg는 기존 객체를 사용합니다. 내보내기·가져오기·경로·/MANIFEST:EMBED와 /PDBALTPATH를 확인하세요. verify-dll7.cjs는 참조 7개를 먼저 검증한 뒤 전체 해시·메타데이터 정규화·.text를 따로 비교합니다. 나머지 차이는 조사하세요. 과거 전체 0/7·정규화 7/7은 새 환경의 보장이 아닙니다.

아래는 원문 이력입니다. 과거 파일명·공개 상태·구성 수량·해시·정책 초안은 당시 판본에만 해당합니다.

---

## Archive / rights/DLL7-KO.md

> VC26 로컬 빌드는 최상위 REBUILD-KO.md가 우선합니다. 아래 p9vc와 과거 해시 설명은 이력입니다. 현재 dll7.json과 TSV는 재빌드 기준입니다.

﻿# SDK 이후 DLL 7개 재링크 · 2026-12-26

이 절차는 PCSX2 코어와 SoundTouch를 다시 링크하는 절차와 독립적이다. 기존 설치본이나 원본 SDK의 DLL을 바꾸지 않는다. 세 소스 ZIP을 한 작업 폴더에 풀고 그 폴더에서 실행한다. 자체 추가한 스크립트는 GPL-3.0-or-later이며 외부 자료 조건은 그대로 유지한다.

## 입력과 사용

- 신뢰할 수 있는 sdk-recipe/BuildDeps.ps1의 해당 구성요소 빌드 결과(deps-inputs와 이웃한 deps)가 필요하다. 기존 빌드가 있으면 다시 빌드하지 않는다. 설치용 DLL이나 소스 압축 파일만으로는 부족하다. 기존 빌드의 Ninja 파일, 생성 헤더·PCH, OBJ·RES, 라이브러리와 호환되는 MSVC x64 환경을 유지한다. 이동해서 절대 참조가 끊긴 빌드 트리는 지원하지 않는다.
- Windows x64, Node 26, Ninja(compdb -x 지원), VS 2022 Build Tools 14.44 및 Windows SDK를 쓴다. 아래 예제의 마지막 인수는 선택 사항이며 생략하면 PATH에서 ninja.exe를 찾는다. 출력은 짧은 영문 경로의 미존재 폴더로 지정한다. 입력 경로는 빌드 도구의 문자 인코딩과 길이 제약을 따른다. 별도 드라이브 매핑은 필요 없다.
- 기존 소스와 SDK 명령을 신뢰할 수 있을 때만 실행한다. 빌드 파일 검토와 SDK 해시 확인을 선행한다. 계획 단계는 Ninja 조회와 로컬 명령 파일 작성만 수행한다. 빌드는 동일 규칙으로 명령을 새로 만들며 계획 폴더를 입력으로 실행하지 않는다.

~~~cmd
node rights\dll7.cjs --plan C:\KxiDeps\deps-inputs plan7
rights\dll7.cmd --build C:\KxiDeps\deps-inputs build7
node rights\verify-dll7.cjs Play\payload\KOFXI-v06-QR-Order\runtime build7
~~~

## 구성과 검사

1. dll7.json은 기존 SDK와 p9vc의 파일별 SHA-256 및 소스 10개의 상대 경로와 해시를 지정한다. dll7.tsv에 원 빌드와 작업 단위를 연결한다. 새 SDK의 출력 해시 일치 수는 참고 정보이며, 7개 미만이면 원 빌드와 구분한다. 소스 10개 중 하나라도 해시가 다르면 명령을 만들지 않는다.
2. Qt 6.9.0 Widgets 2개, TIFF 1개, SDL 3.2.14 7개를 원래 Ninja 옵션에서 상대 소스 경로와 /d1trimfile을 적용해 새로 컴파일한다. 과거 TIFF 임시 드라이브의 포함 경로 3개는 현재 빌드 경로로 대응한다. Qt Core·Gui·Network·Svg는 기존 객체만으로 링크한다. 각 DLL에 /MANIFEST:EMBED와 파일명 전용 /PDBALTPATH를 적용한다.
3. 새 폴더에서 DLL 7개와 빌드 중간 파일이 생성된다. DLL별 원 SDK와 export 순번·이름 및 참조 DLL을 대조하고 사용자 프로필 및 빌드 경로 노출을 검사한다. plan.json과 result.json은 생성 기록이며 .rsp, 로그, PDB, 객체 등은 로컬 전용이다. 결과 폴더를 배포하지 않는다.
4. verify-dll7.cjs는 릴리스 참조 DLL 7개의 전체 해시를 먼저 강제한다. 비교본의 전체 해시 일치 여부(exact)는 별도 표시한다. 메모리 사본에서 PE/내보내기/디버그 시각과 RSDS GUID·Age만 제외한 비교 및 .text 검사를 수행한다. 이외의 차이는 실패다. 다른 개발 환경 결과가 다르면 별도 검토가 필요하다. 이 검사는 설치 무결성 검사를 대신하지 않는다. 기존 배포 핀을 변경하거나 사본을 설치본에 덮어쓰지 않는다.
5. 2026-12-22 경로 정리 작업의 명령 17개와 최종 출력 7개를 대조했다. 기존 빌드 트리의 재링크 결과는 전체 해시 0/7, 제한된 메타데이터 제외 비교와 .text는 7/7 일치했다. 새 컴퓨터에서 SDK 전체를 재구축한 검증은 아니다.
