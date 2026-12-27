# KOF XI Online v0.6.0-beta.1 · Windows x64 (JP) · Pre-release

[English](#en) · [日本語](#ja) · [简体中文](#zh-cn) · [한국어](#ko) · [v0.6.0-beta.1 Pre-release](https://github.com/hjp7208/kofxi-online/releases/tag/v0.6.0-beta.1)

<a name="en"></a>

## English

**[Download the installer](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/KOFXI-Online-v0.6.0-beta.1-win-x64-Setup.zip)** · `KOFXI-Online-v0.6.0-beta.1-win-x64-Setup.zip`

SHA-256 `4a0357d93794a3e257b168e90a13b28ae20b1b41ea468554a970a7fd2f201fdc`

This unofficial tool adds online play to the Japanese PS2 edition of KOF XI. The launcher is v0.6.0-beta.1. The QR game patch is v0.3.3. An individual developer provides it free of charge, without ads, project sponsorships or paid perks. Microsoft, ATG, SNK and PCSX2 do not endorse this project and are not affiliated with it.

### Install and play

Use Windows 10 or 11 x64 with Windows PowerShell, .NET Framework 4.8 and compatible graphics. Supply your own original Japanese disc image (SLPS-25660 VER1.03) and a supported BIOS. No game, completed ISO or BIOS is included. Allow about 2.54 GB for a new QR image in addition to the original and installation space.

1. Download only the Setup ZIP above. Extract the entire archive to a new local folder with a short path. Run `Play/Setup.exe`. Do not start files inside `payload` directly. Node.js, PCSX2 and the patch are included.
2. Choose **Message Language**, then **New install**. If you have no previous settings, answer **No** when asked to select a settings file. Choose **Yes** to link game files and select your original ISO and BIOS. Setup skips prompts for files and settings it recognizes.
3. Read the CRT terms below. Select **I agree** only if you accept them. Setup reuses a valid QR image when available. Otherwise, check the destination and press **Continue** once. Leave the window open until verification finishes. The new image is saved under the installation folder’s parent at

   `KXI-QR/KOFXI-JP-v0.3.3-qr.iso`
4. Run `KOF XI Direct Menu.exe` from the location shown on completion. A fresh offline profile uses the original ISO and bundled core. Online play uses the verified QR image and **Normal** loading. Change the message language under **SETTINGS → Message Language**.

You can install and configure the launcher without game files. Automatic QR creation is available when linking files during **New install**. To link later, select an existing QR image in **ISO SETTINGS**. Back up an existing installation before using **Update installation** or **Repair files**.

### Troubleshooting and limits

Check the file versions for `QR-JP`, `BIOS` or `VERIFY`, extraction and tool integrity for `KIT`, and free space for `SPACE`. For `COLLISION`, keep the existing file and choose an empty destination. `QR-TIMEOUT` means the 15-minute limit elapsed. Waiting for the child process to exit may take longer. Never use partial output after a timeout or an `APPLY`, `RECEIPT` or `OUTPUT` error. A verified copy may remain if a later installation step fails.

The startup path check fix is included. Boot was verified with a 146-character path. Lengths of 259 and 260 remain unverified. In Windows Sandbox 26100, **Auto** selected an incompatible Vulkan configuration. A separate D3D11 profile booted successfully. Two-PC play, physical controllers and bit-for-bit reproducibility remain unverified for this beta.

### Terms and source

[CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · Version 1.2 applies only to these five Microsoft Visual C++ x64 14.44.35211.0 files.

`msvcp140.dll`, `msvcp140_1.dll`, `msvcp140_2.dll`, `vcruntime140.dll`, `vcruntime140_1.dll`

CRT-TERMS.txt SHA-256 `4c46f4e8a20d5497e3c0100cdeda7f08cafa1b59f5e6949c431d59d0a5bb3420`

There is no pre-download acceptance step. Downloading or using GitHub does not constitute consent. Setup requests explicit consent before writing files during installation, update or repair. Select **Decline** or close the dialog to cancel. Maintenance without changes and game launches do not prompt again. Acceptance alone grants no right to redistribute the DLLs.

Sources and notices are available without CRT acceptance, an account or personal details. For rebuilding, use all three source archives and `Assembly/BUILD-KO.md` in `Build-Notices.zip`. GitHub’s automatic source archive alone is insufficient.

[Source-Launcher.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Source-Launcher.zip) · [Source-Core.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Source-Core.zip) · [Source-Deps.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Source-Deps.zip)

[Build-Notices.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Build-Notices.zip) · [QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [COMPONENTS.tsv](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/COMPONENTS.tsv) · [INSTALL-FILES.sha256](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/INSTALL-FILES.sha256)

The launcher and installer use GPL-3.0-or-later for project-authored code. Existing MIT and third-party licenses remain in effect. The independent `Play/QR-P086` matches `QR-P086.zip`. The patcher uses MIT. ATG adaptations retain CC BY-NC-SA 4.0. Keep the credits, change history and original terms in `BUNDLE-NOTICE.md` and `engine/NOTICE.md`. The free distribution policy and CRT terms do not restrict commercial use, modification, redistribution or relinking of GPL, LGPL or MIT code.

RC3, pre-publication labels and `HOLD.md` in frozen files reflect build history. Publication does not imply additional permission from third parties.

[Initial source 49c69d9ce339b7a70fe1c45a9fc8b3bebf7a3ee9](https://github.com/hjp7208/kofxi-online/commit/49c69d9ce339b7a70fe1c45a9fc8b3bebf7a3ee9) · [License map](https://github.com/hjp7208/kofxi-online/blob/91a380af4987a9a86bbbd4024f421a249e0e75f5/LICENSE-MAP.md)

[SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt) · SHA-256 `bf224a0f522ec9d52d3783134a3930d564fc12437d9a07ae1cd8f427a207a973`

**Local diagnostics update** · Close the game and launcher, extract the new ZIP separately, run Setup and choose the update option for your existing installation. The update keeps settings and game paths. The GUI now saves a local cancellation summary in `Diagnostics` only when the final report is missing. Unknown values stay null. A late report can coexist with the summary and takes priority. Writing can fail. No personal paths, invitation codes, input data or images are collected by these diagnostics.

Texture errors now record the SDL call, menu, slot, resource counters, thread and up to 24 managed stack frames, with at most 4 logging attempts per application domain. No per-frame disk logging. Rendering order is unchanged. This adds diagnostics only. The original error did not recur, and only a simulated fault verified logging. Testing covered a single-PC cancellation, simulated boundaries and an isolated update. No new full match or two-PC test.

Current NETPLAY update · The launcher GUI and Setup were rebuilt. The core and QR kit are unchanged. Use the release source ZIPs and the packaging commit on the release page. The tag and its automatic source archive describe the initial release. The -KO guides remain multilingual.

To reduce NETPLAY menu re-entry time, each window remembers only the last successful QR check in memory. The first check reads the full image. A changed file is checked again. Reuse requires the same path, size, volume, file ID, timestamps, attributes and USN. Without reliable markers the full check runs again. Reuse is not a new SHA-256 check. Setup and online session checks remain separate. Other filesystems were simulated only. Low-level changes may escape detection.

[Current packaging 91a380af4987a9a86bbbd4024f421a249e0e75f5](https://github.com/hjp7208/kofxi-online/commit/91a380af4987a9a86bbbd4024f421a249e0e75f5)

[README-KO.md](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/README-KO.md) · [RELEASE-KO.md](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/RELEASE-KO.md)

---

<a name="ja"></a>

## 日本語

**[インストール用 ZIP をダウンロード](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/KOFXI-Online-v0.6.0-beta.1-win-x64-Setup.zip)** · `KOFXI-Online-v0.6.0-beta.1-win-x64-Setup.zip`

SHA-256 `4a0357d93794a3e257b168e90a13b28ae20b1b41ea468554a970a7fd2f201fdc`

日本版 PS2『KOF XI』でオンライン対戦を行うための非公式ツールです。ランチャーは v0.6.0-beta.1、ゲーム用 QR パッチは v0.3.3 です。個人開発者が完全無料で提供し、広告、プロジェクトに紐づく支援金、有料特典はありません。Microsoft、ATG、SNK、PCSX2 との提携や各社・団体による公認、保証はありません。

### インストールと起動

Windows 10/11 x64、Windows PowerShell、.NET Framework 4.8、対応するグラフィックス環境が必要です。お手持ちの日本版オリジナル ISO（SLPS-25660 VER1.03）と対応 BIOS をご用意ください。ゲーム本体、作成済み ISO、BIOS は含まれません。新しい QR イメージには、原本とインストール用の容量に加えて約 2.54 GB が必要です。

1. 上の Setup ZIP だけをダウンロードし、パスの短い新しいローカルフォルダーにすべて展開します。`Play/Setup.exe` を実行してください。`payload` 内のファイルは直接起動しないでください。Node.js、PCSX2、パッチは同梱されています。
2. **Message Language** を選び、**New install** を押します。以前の設定がない場合は設定ファイルの選択に **No** と答えます。ゲームファイルの関連付けで **Yes** を選び、原本 ISO と BIOS を指定します。自動認識されたファイルや設定については質問が省略されます。
3. 下記の CRT 条件を読み、同意する場合のみ **I agree** を押します。有効な QR イメージが見つかれば再利用されます。なければ保存先を確認し、**Continue** を一度だけ押してください。検証が終わるまでウィンドウを閉じないでください。新しいイメージはインストール先の親フォルダーを基準に次の場所に保存されます。

   `KXI-QR/KOFXI-JP-v0.3.3-qr.iso`
4. 完了画面に表示された場所の `KOF XI Direct Menu.exe` を起動します。新規設定ではオフラインは原本 ISO と内蔵コア、オンラインは検証済み QR と **Normal** ロードを使います。表示メッセージの言語は **SETTINGS → Message Language** で変更できます。

ゲームファイルがなくてもランチャーのインストールと設定は可能です。QR の自動生成は **New install** でファイルを関連付ける際に行います。後から関連付ける場合は **ISO SETTINGS** で作成済み QR を指定します。既存環境はバックアップしてから更新に **Update installation**、修復に **Repair files** を使います。

### エラーと確認範囲

`QR-JP`、`BIOS`、`VERIFY` ではファイルの版、`KIT` では全ファイルの展開とツールの整合性、`SPACE` では空き容量を確認します。`COLLISION` では既存ファイルを残し、空の保存先を選びます。`QR-TIMEOUT` は 15 分の制限を超えた場合に表示されます。子プロセスの終了を待つため、さらに時間がかかる場合があります。タイムアウトまたは `APPLY`、`RECEIPT`、`OUTPUT` エラー後の未完成ファイルは使用しないでください。後続のインストールに失敗しても検証済みのコピーが残る場合があります。

起動前のパス検査は修正済みです。146 文字のパスで起動を確認しました。259 文字と 260 文字は未確認です。Windows Sandbox 26100 では **Auto** が選んだ Vulkan 構成に互換性の問題があり、別の D3D11 プロファイルで起動できました。このベータ版の PC 2 台での実戦、実機コントローラー、ビット単位のビルド再現性は未確認です。

### 利用条件とソース

[CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · 条件 1.2 は以下の Microsoft Visual C++ x64 14.44.35211.0 の 5 ファイルだけに適用されます。

`msvcp140.dll`, `msvcp140_1.dll`, `msvcp140_2.dll`, `vcruntime140.dll`, `vcruntime140_1.dll`

CRT-TERMS.txt SHA-256 `4c46f4e8a20d5497e3c0100cdeda7f08cafa1b59f5e6949c431d59d0a5bb3420`

ダウンロード前の同意手続きはなく、ダウンロードや GitHub の利用を同意とはみなしません。インストール、更新、修復でファイルを書き込む前に Setup が明示的な同意を求めます。**Decline** またはダイアログを閉じる操作で中止できます。変更のない保守やゲーム起動時には再確認しません。同意だけで DLL の再配布権は得られません。

ソースと告知は CRT への同意、アカウント、個人情報の提出なしで取得できます。再構築にはソース ZIP 3 点と `Build-Notices.zip` 内の `Assembly/BUILD-KO.md`を使用してください。GitHub の自動生成ソースだけでは不足します。

[Source-Launcher.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Source-Launcher.zip) · [Source-Core.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Source-Core.zip) · [Source-Deps.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Source-Deps.zip)

[Build-Notices.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Build-Notices.zip) · [QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [COMPONENTS.tsv](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/COMPONENTS.tsv) · [INSTALL-FILES.sha256](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/INSTALL-FILES.sha256)

ランチャーとインストーラーの独自コードは GPL-3.0-or-later です。既存の MIT および第三者のライセンスは維持されます。独立した `Play/QR-P086` は `QR-P086.zip` と同一です。適用ツールは MIT、ATG 改変部分は CC BY-NC-SA 4.0 です。`BUNDLE-NOTICE.md` と `engine/NOTICE.md` の出典、変更履歴、原文を保持してください。無料運営方針と CRT 条件は GPL、LGPL、MIT コードの商用利用、変更、再配布、再リンクを制限しません。

保存された RC3 や公開前の表記、`HOLD.md` は作成当時の記録です。公開によって第三者から追加の許可を得たことにはなりません。

[初回ソース 49c69d9ce339b7a70fe1c45a9fc8b3bebf7a3ee9](https://github.com/hjp7208/kofxi-online/commit/49c69d9ce339b7a70fe1c45a9fc8b3bebf7a3ee9) · [ライセンス一覧](https://github.com/hjp7208/kofxi-online/blob/91a380af4987a9a86bbbd4024f421a249e0e75f5/LICENSE-MAP.md)

[SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt) · SHA-256 `bf224a0f522ec9d52d3783134a3930d564fc12437d9a07ae1cd8f427a207a973`

**ローカル診断の更新** · ゲームとランチャーを終了し、新しい ZIP を別の場所に展開して Setup で既存のインストール先の更新を選んでください。設定とゲームのパスは保持されます。最終レポートがない場合に限り、キャンセルの要約をローカルの `Diagnostics` に保存します。未確認の値は null です。後から届いたレポートは要約と共存でき、優先されます。書き込みに失敗する場合があります。この診断は個人のパス、招待コード、入力データ、画像を収集しません。

テクスチャエラー時は SDL 関数、メニュー、スロット、リソースのカウンター、スレッド、最大 24 フレームの管理スタックを記録します。記録の試行はアプリケーションドメインごとに最大 4 回です。毎フレームのディスク書き込みはなく、描画順序も変わりません。診断のみの追加で、原因の修正ではありません。元のエラーは再発せず、記録は模擬エラーでのみ確認しました。単一 PC でのキャンセル、境界条件の模擬試験、隔離環境での更新を確認し、試合完走や 2 台の PC での再試験は行っていません。

NETPLAY 更新 · ランチャー GUI と Setup を再ビルドしました。コアと QR キットは変更していません。リリースのソース ZIP と掲載のパッケージ用コミットをご利用ください。タグと自動生成ソースは初回公開時のものです。-KO の案内も多言語です。

NETPLAY メニューに再び入る際の待ち時間を減らすため、各ウィンドウで直近の成功した QR 検査だけをメモリに保持します。初回は全体を読み、変更時に再検査します。パス、サイズ、ボリューム、ファイル ID、時刻、属性、USN が一致する場合のみ再利用します。情報が不確かな場合は毎回全体を検査します。再利用時に SHA-256 を再計算することはありません。Setup とオンラインセッションの検査は別です。他のファイルシステムは模擬試験のみで、低レベルの変更は検出できない場合があります。

[現行パッケージ 91a380af4987a9a86bbbd4024f421a249e0e75f5](https://github.com/hjp7208/kofxi-online/commit/91a380af4987a9a86bbbd4024f421a249e0e75f5)

[README-KO.md](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/README-KO.md) · [RELEASE-KO.md](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/RELEASE-KO.md)

---

<a name="zh-cn"></a>

## 简体中文

**[下载安装包](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/KOFXI-Online-v0.6.0-beta.1-win-x64-Setup.zip)** · `KOFXI-Online-v0.6.0-beta.1-win-x64-Setup.zip`

SHA-256 `4a0357d93794a3e257b168e90a13b28ae20b1b41ea468554a970a7fd2f201fdc`

这是用于日版 PS2《KOF XI》联机对战的非官方工具。启动器版本为 v0.6.0-beta.1，游戏 QR 补丁版本为 v0.3.3。个人开发者完全免费提供本项目，无广告、不接受与本项目相关的赞助、不提供付费特权。本项目与 Microsoft、ATG、SNK、PCSX2 无合作关系，也未获得其官方认可或担保。

### 安装与使用

需要 Windows 10/11 x64、Windows PowerShell、.NET Framework 4.8 和兼容的图形环境。请自备日版原始 ISO（SLPS-25660 VER1.03）及支持的 BIOS。安装包不含游戏、已生成的 ISO 或 BIOS。除原始文件和安装空间外，生成新 QR 镜像还需要约 2.54 GB。

1. 只需下载上方的 Setup ZIP，将其完整解压至路径较短的新本地文件夹。运行 `Play/Setup.exe`，请勿直接启动 `payload` 中的文件。已内置 Node.js、PCSX2 和补丁。
2. 选择 **Message Language**，点击 **New install**。如果没有旧设置，在询问是否选择设置文件时选 **No**。关联游戏文件时选 **Yes**，指定原始 ISO 和 BIOS。自动识别的文件和设置会跳过相应提示。
3. 阅读下方的 CRT 条款，仅在同意时点击 **I agree**。若检测到有效的 QR 镜像，安装程序会直接复用。否则请确认保存路径，点击一次 **Continue**，在验证完成前不要关闭窗口。新镜像相对于安装目录的上一级目录保存在以下位置。

   `KXI-QR/KOFXI-JP-v0.3.3-qr.iso`
4. 运行完成窗口所示位置的 `KOF XI Direct Menu.exe`。全新配置默认离线使用原始 ISO 和内置核心，联机使用已验证的 QR 镜像和 **Normal** 加载模式。可在 **SETTINGS → Message Language** 更改提示语言。

没有游戏文件也可以安装和配置启动器。只有在 **New install** 中关联文件时才自动生成 QR。安装后关联时请在 **ISO SETTINGS** 指定已有的 QR 镜像。请先备份旧安装，再用 **Update installation** 更新或用 **Repair files** 修复。

### 错误与验证范围

遇到 `QR-JP`、`BIOS`、`VERIFY` 时请核对文件版本，`KIT` 请检查是否完整解压及工具是否完好，`SPACE` 请检查剩余空间。遇到 `COLLISION` 时请保留原文件并选择空的目标位置。`QR-TIMEOUT` 表示超过 15 分钟限制，等待子进程退出可能需要更多时间。超时或出现 `APPLY`、`RECEIPT`、`OUTPUT` 错误后，请勿使用未完成的文件。若后续安装失败，已通过验证的副本可能会保留。

已包含启动前路径检查修复。已验证 146 个字符的路径可以启动，259 和 260 个字符尚未验证。Windows Sandbox 26100 中 **Auto** 选择的 Vulkan 配置存在兼容性问题，单独的 D3D11 配置已成功启动。本测试版尚未验证两台电脑实际对战、实体手柄兼容性及逐位一致的构建复现。

### 条款与源代码

[CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · 1.2 版条款仅适用于以下五个 Microsoft Visual C++ x64 14.44.35211.0 文件。

`msvcp140.dll`, `msvcp140_1.dll`, `msvcp140_2.dll`, `vcruntime140.dll`, `vcruntime140_1.dll`

CRT-TERMS.txt SHA-256 `4c46f4e8a20d5497e3c0100cdeda7f08cafa1b59f5e6949c431d59d0a5bb3420`

下载前无需同意，下载或使用 GitHub 均不视为同意。安装、更新或修复写入文件前，Setup 会要求明确同意。点击 **Decline** 或关闭对话框可取消。没有改动的维护操作和启动游戏时不会再次询问。仅接受条款不会获得 DLL 再分发权。

源代码和声明无需接受 CRT 条款、注册账号或提交个人信息即可获取。重新构建请使用下方三个源码压缩包及 `Build-Notices.zip` 中的 `Assembly/BUILD-KO.md`。仅使用 GitHub 自动生成的源码包并不完整。

[Source-Launcher.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Source-Launcher.zip) · [Source-Core.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Source-Core.zip) · [Source-Deps.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Source-Deps.zip)

[Build-Notices.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Build-Notices.zip) · [QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [COMPONENTS.tsv](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/COMPONENTS.tsv) · [INSTALL-FILES.sha256](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/INSTALL-FILES.sha256)

启动器和安装程序的自有代码采用 GPL-3.0-or-later。现有 MIT 和第三方许可证继续有效。独立补丁 `Play/QR-P086` 与 `QR-P086.zip` 相同。补丁应用工具采用 MIT，ATG 改编部分保留 CC BY-NC-SA 4.0。请保留 `BUNDLE-NOTICE.md` 和 `engine/NOTICE.md` 中的来源、修改记录和许可原文。免费运营方针及 CRT 条款不限制 GPL、LGPL、MIT 代码的商用、修改、再分发或重新链接。

存档中的 RC3、发布前标记及 `HOLD.md` 是制作时的记录。公开发布不代表获得第三方的额外许可。

[首次发布源码 49c69d9ce339b7a70fe1c45a9fc8b3bebf7a3ee9](https://github.com/hjp7208/kofxi-online/commit/49c69d9ce339b7a70fe1c45a9fc8b3bebf7a3ee9) · [许可证一览](https://github.com/hjp7208/kofxi-online/blob/91a380af4987a9a86bbbd4024f421a249e0e75f5/LICENSE-MAP.md)

[SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt) · SHA-256 `bf224a0f522ec9d52d3783134a3930d564fc12437d9a07ae1cd8f427a207a973`

**本地诊断更新** · 关闭游戏和启动器，将新 ZIP 解压到单独的文件夹，运行 Setup 并选择更新现有安装。更新保留设置和游戏路径。仅在缺少最终报告时，启动器才会在本地 `Diagnostics` 中保存取消摘要。未知值为 null。迟到的报告可与摘要共存，并优先使用。写入可能失败。这些诊断不收集个人路径、邀请码、输入数据或图像。

发生纹理错误时记录 SDL 函数、菜单、槽位、资源计数、线程和最多 24 帧托管调用栈。每个应用程序域最多尝试记录 4 次。不会逐帧写入磁盘，渲染顺序不变。本次仅增加诊断，未修复原始错误。原始错误未再次出现，仅通过模拟故障验证了记录功能。已验证单机取消、模拟边界条件和隔离更新，未重新进行完整对战或双机测试。

NETPLAY 更新 · 已重新构建启动器 GUI 和 Setup。核心与 QR 工具包未变。请使用发布页的源码 ZIP 和所列的打包提交。标签及自动生成的源码包对应首次发布。-KO 指南仍为多语言版本。

为缩短重新进入 NETPLAY 菜单的等待时间，每个窗口仅在内存中保留最近一次成功的 QR 检查结果。首次读取整个镜像，文件变更后重新检查。仅当路径、大小、卷、文件 ID、时间戳、属性和 USN 一致时才复用。标记不可靠时每次完整检查。复用时不会重新计算 SHA-256。Setup 和在线会话仍单独检查。其他文件系统仅做了模拟测试，底层修改可能无法检测。

[当前打包提交 91a380af4987a9a86bbbd4024f421a249e0e75f5](https://github.com/hjp7208/kofxi-online/commit/91a380af4987a9a86bbbd4024f421a249e0e75f5)

[README-KO.md](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/README-KO.md) · [RELEASE-KO.md](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/RELEASE-KO.md)

---

<a name="ko"></a>

## 한국어

**[설치 ZIP 다운로드](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/KOFXI-Online-v0.6.0-beta.1-win-x64-Setup.zip)** · `KOFXI-Online-v0.6.0-beta.1-win-x64-Setup.zip`

SHA-256 `4a0357d93794a3e257b168e90a13b28ae20b1b41ea468554a970a7fd2f201fdc`

PS2 일본판 KOF XI 온라인 대전을 위한 비공식 도구입니다. 런처는 v0.6.0-beta.1, QR 게임 패치는 v0.3.3입니다. 개인 개발자가 완전 무료로 운영하며 광고·프로젝트 연계 후원·유료 혜택이 없습니다. Microsoft, ATG, SNK, PCSX2의 공식 제품이나 보증·제휴를 뜻하지 않습니다.

### 설치와 실행

Windows 10/11 x64, Windows PowerShell, .NET Framework 4.8과 호환 그래픽 환경이 필요합니다. 본인 소유의 일본판 원본 ISO(SLPS-25660 VER1.03)와 지원 BIOS를 준비하세요. 게임·완성 ISO·BIOS는 포함하지 않습니다. 원본과 설치 공간 외에 새 QR 이미지용으로 약 2.54 GB가 필요합니다.

1. 위의 Setup ZIP 하나만 내려받아 경로가 짧은 새 로컬 폴더에 전부 풀고 `Play/Setup.exe`를 실행하세요. `payload` 파일은 직접 실행하지 마세요. Node.js와 PCSX2, 패치가 들어 있습니다.
2. **Message Language**를 선택하고 **New install**을 누르세요. 이전 설정이 없으면 설정 파일 선택 질문에 **No**를 누릅니다. 게임 자료 연결은 **Yes**를 누르고 원본 ISO와 BIOS를 지정하세요. 자동으로 인식한 파일과 설정은 해당 질문을 건너뜁니다.
3. 아래 CRT 조건을 읽고 동의할 경우에만 **I agree**를 누릅니다. 기존 정상 QR 이미지가 있으면 재사용합니다. 없으면 저장 경로를 확인하고 **Continue**를 한 번 누르세요. 검증이 끝날 때까지 창을 닫지 마세요. 새 이미지는 설치 폴더의 상위 폴더를 기준으로 다음 위치에 저장됩니다.

   `KXI-QR/KOFXI-JP-v0.3.3-qr.iso`
4. 완료창에 표시된 위치에서 `KOF XI Direct Menu.exe`를 실행하세요. 새 설정의 오프라인 기본값은 원본 ISO와 내장 코어입니다. 온라인은 검증된 QR과 **Normal** 로딩을 사용합니다. 안내 언어는 **SETTINGS → Message Language**에서 바꿀 수 있습니다.

자료 없이도 런처를 설치하고 설정할 수 있습니다. QR 자동 생성은 **New install**에서 자료를 연결할 때 사용합니다. 설치 후 연결은 기존 QR을 준비해 **ISO SETTINGS**에서 지정하세요. 기존 설치는 백업한 뒤 업데이트에 **Update installation**, 복구에 **Repair files**를 사용하세요.

### 오류와 확인 범위

`QR-JP`·`BIOS`·`VERIFY`는 파일 판본, `KIT`는 전체 압축 해제와 도구 무결성, `SPACE`는 여유 공간을 확인하세요. `COLLISION`은 기존 파일을 보존하고 다른 빈 경로를 사용하세요. `QR-TIMEOUT`은 15분 제한을 넘긴 경우이며 자식 프로세스 종료 대기에 시간이 더 걸릴 수 있습니다. 시간 초과나 `APPLY`·`RECEIPT`·`OUTPUT` 오류 후에는 미완성 파일을 사용하지 마세요. 이후 설치에 실패해도 검증된 사본은 남을 수 있습니다.

시작 전 경로 검사 수정을 포함합니다. 146자 경로에서 부팅을 확인했고 259·260자는 미확인입니다. Windows Sandbox 26100에서 **Auto**가 선택한 Vulkan 구성에는 호환성 문제가 있었고 별도 D3D11 프로필에서 부팅에 성공했습니다. 이번 사전판의 두 PC 실전·실물 패드 호환성·비트 단위 빌드 재현성은 미확인입니다.

### 조건과 소스

[CRT-TERMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/CRT-TERMS.txt) · 1.2 조건은 다음 Microsoft Visual C++ x64 14.44.35211.0 파일 5개에만 적용됩니다.

`msvcp140.dll`, `msvcp140_1.dll`, `msvcp140_2.dll`, `vcruntime140.dll`, `vcruntime140_1.dll`

CRT-TERMS.txt SHA-256 `4c46f4e8a20d5497e3c0100cdeda7f08cafa1b59f5e6949c431d59d0a5bb3420`

다운로드 전 동의 절차가 없으며 다운로드나 GitHub 이용을 동의로 간주하지 않습니다. 설치·업데이트·복구에서 파일을 쓰기 전에 Setup이 명시적으로 동의를 요청합니다. **Decline** 또는 닫기로 취소할 수 있습니다. 변경 없는 정비와 게임 실행 때는 다시 묻지 않습니다. 수락만으로 DLL 재유통 권한이 생기지 않습니다.

소스와 고지는 CRT 동의, 계정, 개인정보 제출 없이 받을 수 있습니다. 재조립에는 소스 ZIP 3개와 `Build-Notices.zip`의 `Assembly/BUILD-KO.md`를 사용하세요. GitHub 자동 생성 소스만으로는 부족합니다.

[Source-Launcher.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Source-Launcher.zip) · [Source-Core.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Source-Core.zip) · [Source-Deps.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Source-Deps.zip)

[Build-Notices.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/Build-Notices.zip) · [QR-P086.zip](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/QR-P086.zip) · [COMPONENTS.tsv](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/COMPONENTS.tsv) · [INSTALL-FILES.sha256](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/INSTALL-FILES.sha256)

런처·설치기 자체 코드는 GPL-3.0-or-later이며 기존 MIT 및 외부 라이선스는 유지됩니다. 독립 패치 `Play/QR-P086`은 `QR-P086.zip`과 같습니다. 적용기는 MIT, ATG 개작 범위는 CC BY-NC-SA 4.0입니다. `BUNDLE-NOTICE.md`와 `engine/NOTICE.md`의 출처·변경 이력과 원문을 보존하세요. 무료 운영 방침과 CRT 조건은 GPL·LGPL·MIT 코드의 상업 이용·수정·재배포·재결합 권리를 제한하지 않습니다.

동결 자료의 RC3와 게시 전 후보 표기, `HOLD.md`는 당시 제작 이력입니다. 게시 자체가 제삼자 권리자의 추가 허가를 뜻하지 않습니다.

[최초 공개 소스 49c69d9ce339b7a70fe1c45a9fc8b3bebf7a3ee9](https://github.com/hjp7208/kofxi-online/commit/49c69d9ce339b7a70fe1c45a9fc8b3bebf7a3ee9) · [라이선스 지도](https://github.com/hjp7208/kofxi-online/blob/91a380af4987a9a86bbbd4024f421a249e0e75f5/LICENSE-MAP.md)

[SHA256SUMS.txt](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/SHA256SUMS.txt) · SHA-256 `bf224a0f522ec9d52d3783134a3930d564fc12437d9a07ae1cd8f427a207a973`

**로컬 진단 업데이트** · 게임과 런처를 닫고 새 ZIP을 별도 폴더에 푼 뒤 Setup에서 기존 설치 폴더 업데이트를 선택하세요. 설정과 게임 경로는 유지됩니다. 최종 보고서가 없을 때만 로컬 `Diagnostics` 폴더에 취소 요약을 저장합니다. 미확인 값은 null로 남습니다. 뒤늦게 도착한 보고서는 요약과 함께 남을 수 있으며 보고서가 우선합니다. 쓰기가 실패할 수 있습니다. 이 진단은 개인 경로, 초대코드, 입력 데이터, 이미지를 수집하지 않습니다.

텍스처 오류 시 SDL 함수명, 메뉴, 슬롯, 자원 카운터, 스레드, 관리형 호출 스택 최대 24프레임을 기록합니다. 애플리케이션 도메인당 최대 4회 기록을 시도합니다. 매 프레임 디스크에 쓰지 않으며 렌더링 순서도 그대로입니다. 이번 변경은 진단 추가에 한정됩니다. 원래 오류는 재발하지 않았고 합성 오류로만 기록을 확인해 원인은 미확정입니다. 단일 PC 취소와 모의 경계 조건, 격리 업데이트를 확인했습니다. 경기 완주와 두 PC 시험은 반복하지 않았습니다.

NETPLAY 업데이트 · 런처 GUI와 Setup을 다시 빌드했습니다. 코어와 QR 키트는 그대로입니다. 릴리스의 소스 ZIP과 해당 페이지의 패키징 커밋을 사용하세요. 태그와 자동 생성 소스는 최초 공개 시점 기준입니다. -KO 안내도 다국어로 제공합니다.

NETPLAY 메뉴 재진입 대기를 줄이기 위해 창마다 직전 QR 검사 성공 결과 하나만 메모리에 보관합니다. 처음에는 전체 이미지를 읽고 파일이 바뀌면 다시 검사합니다. 경로·크기·볼륨·파일 ID·시각·속성·USN이 모두 같을 때만 재사용합니다. 표식이 불확실하면 매번 전체 검사합니다. 재사용 시 SHA-256을 새로 계산하지 않습니다. Setup과 온라인 세션은 별도로 검사합니다. 다른 파일시스템은 모의로만 확인했고 저수준 변경은 감지하지 못할 수 있습니다.

[현행 패키징 91a380af4987a9a86bbbd4024f421a249e0e75f5](https://github.com/hjp7208/kofxi-online/commit/91a380af4987a9a86bbbd4024f421a249e0e75f5)

[README-KO.md](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/README-KO.md) · [RELEASE-KO.md](https://github.com/hjp7208/kofxi-online/releases/download/v0.6.0-beta.1/RELEASE-KO.md)
