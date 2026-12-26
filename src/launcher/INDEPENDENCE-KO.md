# launcher/INDEPENDENCE-KO.md · v0.6.0-beta.1 · Windows x64 (JP)

[English](#en) · [日本語](#ja) · [简体中文](#zh-cn) · [한국어](#ko)

<a name="en"></a>

## English

This guide covers the published pre-release. Names ending in `-KO` are retained for compatibility. Earlier labels and review notes record history. Original license texts and third-party notices govern their respective components.

The independent QR v0.3.3 kit works locally with your original Japanese SLPS-25660 VER1.03 ISO. Do not share the game, BIOS, generated image or development tables. Reading from your own image does not confer rights to SNK’s code, art, sound or marks. This unofficial release does not establish permission from other rightsholders.

Setup can install settings alone. Link your ISO and BIOS during New install for automatic QR creation or reuse. To attach later, select an existing QR in ISO SETTINGS. The launcher does not fetch a patch. It honours manual selection, checks configured files and searches beside the original, in the installation directory and in its parent. Correct a wrong manual choice. Online entry requires the exact image below. The probe is built locally and checked by full ELF and combined instruction digests before boot and play.

KXI-QR/KOFXI-JP-v0.3.3-qr.iso · SHA-256 61ee07c2e43b9fa9c31a6c922f4edba3fe486f0cc41ea6acc03322aa20cfe6c8

For a normal installation use the complete Setup ZIP and run `Play/Setup.exe`. Setup launches the editable engine separately with its bundled Node.js 26.13.0 x64. The engine receives no BIOS. The independent ZIP contains neither a second runtime nor a GUI. For manual use run the commands from `engine` with trusted Node.js, replacing the paths and choosing an unused output. Verify first. Do not use partial output.

Keep the original credits, prior and new modifications, source links, license and warranty notices. Within the grants, the integrated adaptation and selected ATG material use CC BY-NC-SA 4.0. Share noncommercially under the same terms without added restrictions or effective technological measures. MIT covers the independent driver, I/O and application code. These conditions do not relicense the separate GPL/LGPL programs.

[QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · [SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

- QR-P086/SHA256SUMS.txt SHA-256 5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98
- Play/Setup.exe SHA-256 219ed60bd6a54314261dfdf8bbcf12a8f7fabb596b334b8051a7cea09378a3cb
- Engine/node.exe (26.13.0 x64) SHA-256 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5
- pcsx2-qt.exe SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa

Historical record in the original language. Earlier filenames, release status, package counts, hashes and proposed policies apply to those revisions only.

<a name="ja"></a>

## 日本語

公開中のプレリリースの手引きです。互換性のためファイル名の `-KO` を残しています。旧版名や審査記録は当時のものです。各構成要素には元のライセンス本文と第三者の告知が適用されます。

独立した QR v0.3.3 はお手持ちの日本版 SLPS-25660 VER1.03 原本 ISO をローカルで処理します。ゲーム、BIOS、作成したイメージ、開発用テーブルを共有しないでください。原本を読み込んでも SNK のコード、画像、音声、商標の権利は得られません。この非公式版の公開は第三者からの許諾を証明しません。

設定だけのインストールも可能です。New install で ISO と BIOS を指定すると QR を自動作成または再利用します。後からの場合は ISO SETTINGS で既存 QR を選びます。ランチャーはパッチをダウンロードしません。手動指定を優先し、設定先、原本の隣、インストール先とその親を確認します。手動指定が誤っていれば指定し直します。オンラインには下記イメージが必要です。プローブをローカルで作り、起動前と対戦前に ELF 全体と命令の結合ハッシュを検査します。

KXI-QR/KOFXI-JP-v0.3.3-qr.iso · SHA-256 61ee07c2e43b9fa9c31a6c922f4edba3fe486f0cc41ea6acc03322aa20cfe6c8

通常はインストール ZIP 全体を展開して `Play/Setup.exe` を起動します。Setup は同梱の Node.js 26.13.0 x64 で編集可能なエンジンを別プロセスとして実行します。BIOS は渡しません。独立 ZIP に別のランタイムや GUI はありません。手動の場合は信頼できる Node.js を使い、`engine` でパスを置き換えて実行します。先に検証し、未使用の出力先を選び、未完成のファイルは使用しないでください。

原著者、従来と今回の変更点、出典リンク、ライセンス、免責の表示を保持してください。許諾範囲内で統合改変部分と ATG 選択資料は CC BY-NC-SA 4.0 です。非営利で同じ条件の下で共有し、追加制限や有効な技術的制限を課さないでください。独立したドライバー、入出力、適用コードは MIT です。別の GPL/LGPL プログラムの許諾は変わりません。

[QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · [SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

- QR-P086/SHA256SUMS.txt SHA-256 5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98
- Play/Setup.exe SHA-256 219ed60bd6a54314261dfdf8bbcf12a8f7fabb596b334b8051a7cea09378a3cb
- Engine/node.exe (26.13.0 x64) SHA-256 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5
- pcsx2-qt.exe SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa

以下は原語の履歴です。以前のファイル名、公開状況、構成数、ハッシュ、方針案は当時の版に限ります。

<a name="zh-cn"></a>

## 简体中文

本文适用于已发布的预发行版。为兼容原有路径，保留文件名中的 `-KO`。旧版本名称和审核记录反映当时的情况。各组件以原始许可条款和第三方声明为准。

独立 QR v0.3.3 工具在本地处理用户自备的日版 SLPS-25660 VER1.03 原始 ISO。请勿分享游戏、BIOS、生成的镜像或开发用数据表。读取自有镜像并不授予使用 SNK 代码、美术、声音或商标的权利。此非官方版本的发布不能证明已获其他权利人的许可。

可只安装设置。在 New install 关联 ISO 和 BIOS 即可自动生成或复用 QR。稍后关联时在 ISO SETTINGS 选择已有 QR。启动器不下载补丁，优先手动指定，检查配置路径、原盘旁、安装目录及其上一级。手动指定有误时请重新选择。联机要求下方镜像。探针在本地生成，在启动和对战前验证完整 ELF 和指令组合哈希。

KXI-QR/KOFXI-JP-v0.3.3-qr.iso · SHA-256 61ee07c2e43b9fa9c31a6c922f4edba3fe486f0cc41ea6acc03322aa20cfe6c8

一般安装请完整解压安装包并运行 `Play/Setup.exe`。Setup 使用内置 Node.js 26.13.0 x64 单独启动可编辑的引擎，不向引擎传入 BIOS。独立 ZIP 不含另一份运行时或 GUI。手动使用时请在 `engine` 目录用可信的 Node.js 执行以下命令，替换路径并选择未占用的输出位置。先验证，不要使用未完成的文件。

保留原作者署名、历次及本次修改说明、来源链接、许可和免责声明。在授权范围内，整合改编部分和选用的 ATG 资料适用 CC BY-NC-SA 4.0。仅限非商业用途，以相同条件共享，不附加限制或有效技术措施。独立驱动、输入输出及应用代码适用 MIT。这不改变独立 GPL/LGPL 程序的许可。

[QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · [SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

- QR-P086/SHA256SUMS.txt SHA-256 5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98
- Play/Setup.exe SHA-256 219ed60bd6a54314261dfdf8bbcf12a8f7fabb596b334b8051a7cea09378a3cb
- Engine/node.exe (26.13.0 x64) SHA-256 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5
- pcsx2-qt.exe SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa

下方保留原文历史记录。旧文件名、发布状态、文件数、哈希值和政策草案仅对应当时的版本。

<a name="ko"></a>

## 한국어

현재 공개된 사전판 안내입니다. 호환성을 위해 파일명의 `-KO`를 유지합니다. 과거 판본명과 검토 기록은 당시 이력입니다. 각 구성 요소에는 해당 라이선스 원문과 제삼자 고지가 적용됩니다.

독립 QR v0.3.3 도구는 사용자가 보유한 일본판 SLPS-25660 VER1.03 원본 ISO를 로컬에서 처리합니다. 게임·BIOS·생성 이미지·개발용 표를 공유하지 마세요. 원본을 읽는 것으로 SNK 코드·그래픽·음향·상표에 대한 권리를 얻지는 않습니다. 비공식 사전판 공개가 다른 권리자의 허가를 입증하지 않습니다.

설정만 설치할 수도 있습니다. New install에서 ISO와 BIOS를 연결하면 QR을 자동 생성하거나 재사용합니다. 나중에 연결할 때는 ISO SETTINGS에서 기존 QR을 선택합니다. 런처는 패치를 다운로드하지 않습니다. 수동 선택을 우선하고 설정 경로, 원본 옆, 설치 폴더와 상위 폴더를 확인합니다. 잘못된 수동 선택은 다시 지정하세요. 온라인에는 아래 이미지가 필요합니다. 프로브는 로컬 생성하고 부팅과 대전 전 전체 ELF와 명령 결합 해시를 확인합니다.

KXI-QR/KOFXI-JP-v0.3.3-qr.iso · SHA-256 61ee07c2e43b9fa9c31a6c922f4edba3fe486f0cc41ea6acc03322aa20cfe6c8

일반 설치는 설치 ZIP 전체를 풀고 `Play/Setup.exe`를 실행하세요. Setup은 내장 Node.js 26.13.0 x64로 편집 가능한 엔진을 별도 실행하며 BIOS는 전달하지 않습니다. 독립 ZIP에는 별도 런타임이나 GUI가 없습니다. 수동 사용 시 신뢰할 수 있는 Node.js로 `engine`에서 경로를 바꿔 실행하세요. 먼저 검증하고 새 출력 위치를 고르세요. 미완성 파일은 사용하지 마세요.

원저자와 이전·신규 변경 사항, 출처 링크, 라이선스와 면책 고지를 유지하세요. 허가 범위 안에서 통합 개작 부분과 선별 ATG 자료는 CC BY-NC-SA 4.0입니다. 비상업적으로 동일 조건으로 공유하고 추가 제한이나 기술적 잠금을 부과하지 마세요. 독립 실행부·입출력·적용 코드는 MIT입니다. 별도 GPL/LGPL 프로그램의 허가는 변경되지 않습니다.

[QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · [SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt)

- QR-P086/SHA256SUMS.txt SHA-256 5772df6529888c9f10f6d37f4a36d7b68c89c7cef2686ff68caee0e42602ee98
- Play/Setup.exe SHA-256 219ed60bd6a54314261dfdf8bbcf12a8f7fabb596b334b8051a7cea09378a3cb
- Engine/node.exe (26.13.0 x64) SHA-256 14319838b3f355e0398c13569a90270bce4fc68f25189f58c59b03dadae0e6d5
- pcsx2-qt.exe SHA-256 dc7353a3598d0fa9202d80ea702ad88e231398f2698ea4ff54212b28f36191fa

아래는 원문 이력입니다. 과거 파일명·공개 상태·구성 수량·해시·정책 초안은 당시 판본에만 해당합니다.

---

## Archive / launcher/INDEPENDENCE-KO.md

# 로컬 이미지와 배포 경계

이 버전은 RC3 다국어 후보의 후속입니다. BUILD-APP-KO.md의 조립 절차와 LICENSE.md의 개별 고지를 유지합니다.

* Setup.exe와 payload를 함께 둡니다. 게임 자료 없이 설치하면 설정부터 열 수 있습니다. 일반 메뉴에는 사용자 보유 일본판, 지정 BIOS가 필요합니다. 기본 실행 환경은 동봉됩니다.
* 온라인용 v0.3.3 QR 이미지는 별도 준비합니다. 런처는 패치 레시피, 패치 적용기 또는 외부 테이블을 내려받거나 실행하지 않습니다. 설치 당시의 경로 또는 직접 선택한 파일을 우선 확인합니다. 자동 검색 이름은 KOFXI-JP-v0.3.3-qr.iso이며 일본판 옆, 설치 폴더, 그 상위 폴더를 확인합니다. 직접 선택한 파일이 틀리면 다시 지정합니다.
* 온라인 허용 기준은 SHA-256 61ee07c2e43b9fa9c31a6c922f4edba3fe486f0cc41ea6acc03322aa20cfe6c8입니다. 검증된 로컬 파일에서 프로브를 만들고 부팅과 대전 직전에 전체 ELF 및 세 명령의 결합 해시를 확인합니다.
* GPL-3.0-or-later 적용 부분과 동봉한 제3자 저작물의 고지는 구별됩니다. 별도 개작물의 권리나 배포 허가를 제공하지 않습니다. 호환 버전의 주소, 검사값, 로컬 프로브 생성 로직과 네이티브 패치 검증부는 남아 있습니다. 공개 전 권리 검토가 필요합니다.

