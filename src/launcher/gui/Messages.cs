// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.Collections.Generic;
namespace KofXiOnline {
 internal static class Messages {
    internal static readonly string[] Codes={"en","ko","ja","zh-CN","zh-TW"};
    internal static readonly string[] Names={"English","한국어","日本語","简体中文","繁體中文"};
    static readonly Dictionary<string,string[]> Rows=new Dictionary<string,string[]>(StringComparer.Ordinal) {
        {"Choose an offline game ISO in Settings.", new[]{"설정에서 오프라인 게임 ISO를 선택하세요.", "設定でオフライン用のISOを選択してください。", "在 SETTINGS 中选择离线游戏 ISO。", "在 SETTINGS 中選擇離線遊戲 ISO。"}},
        {"ISO not found. Select the file again in Settings.", new[]{"ISO를 찾을 수 없습니다. 설정에서 파일을 다시 선택하세요.", "ISOが見つかりません。設定から選び直してください。", "未找到 ISO。请在 SETTINGS 中重新选择。", "找不到 ISO。請在 SETTINGS 中重新選擇。"}},
        {"The game is already running in PCSX2.", new[]{"PCSX2에서 게임이 이미 실행 중입니다.", "PCSX2でゲームが実行中です。", "PCSX2 已在运行游戏。", "PCSX2 正在執行遊戲。"}},
        {"Choose the installed pcsx2-qt.exe.", new[]{"설치된 pcsx2-qt.exe를 선택하세요.", "インストール済みのpcsx2-qt.exeを選択してください。", "请选择已安装的 pcsx2-qt.exe。", "請選擇已安裝的 pcsx2-qt.exe。"}},
        {"Opened in PCSX2.", new[]{"PCSX2에서 실행했습니다.", "PCSX2で起動しました。", "已在 PCSX2 中打开。", "已在 PCSX2 中開啟。"}},
        {"Could not save the path.", new[]{"경로를 저장할 수 없습니다.", "パスを保存できません。", "无法保存路径。", "無法儲存路徑。"}},
        {"Online matches use Normal. Your saved setting stays unchanged.", new[]{"온라인 대전은 Normal로 고정됩니다. 저장한 설정은 유지됩니다.", "オンライン対戦は Normal 固定です。保存した設定は変わりません。", "联机使用 Normal，不会更改已保存的设置。", "連線對戰使用 Normal，不會變更已儲存的設定。"}},
        {"Spectating is not supported in v0.6.0-beta.1.", new[]{"v0.6.0-beta.1에서는 관전을 지원하지 않습니다.", "v0.6.0-beta.1 は観戦に対応していません。", "v0.6.0-beta.1 暂不支持观战。", "v0.6.0-beta.1 暫不支援觀戰。"}},
        {"Could not save settings.", new[]{"설정을 저장할 수 없습니다.", "設定を保存できません。", "无法保存设置。", "無法儲存設定。"}},
        {"Compare any ISO. Only QR can start a match.", new[]{"모든 ISO를 비교합니다. 대전 시작은 QR만 가능합니다.", "全 ISO を照合できます。対戦開始は QR のみです。", "可比较任何 ISO。只有 QR 能开始对战。", "可比較任何 ISO。只有 QR 能開始對戰。"}},
        {"QR only. Leave blank to use paths.json.", new[]{"QR 전용입니다. 비워 두면 paths.json의 ISO를 사용합니다.", "QR 専用。空欄は paths.json を使用します。", "仅限 QR。留空使用 paths.json。", "僅限 QR。留空使用 paths.json。"}},
        {"Select an existing ISO file.", new[]{"존재하는 ISO 파일을 선택하세요.", "存在するISOファイルを選択してください。", "请选择已有的 ISO 文件。", "請選擇現有的 ISO 檔案。"}},
        {"Choose the folder containing live.cjs.", new[]{"live.cjs가 있는 폴더를 지정하세요.", "live.cjs のあるフォルダーを選択してください。", "请选择包含 live.cjs 的文件夹。", "請選擇包含 live.cjs 的資料夾。"}},
        {"ISO paths saved.", new[]{"ISO 경로를 저장했습니다.", "ISOのパスを保存しました。", "已保存 ISO 路径。", "已儲存 ISO 路徑。"}},
        {"Color: L1 or R1 + attack. Online: no COMMAND, START or SELECT.", new[]{"컬러는 L1 또는 R1 + 공격. 온라인은 COMMAND·START·SELECT 미지원.", "色は L1 / R1 ＋攻撃。オンラインは COMMAND・START・SELECT 不可。", "颜色用 L1 或 R1 加攻击键。联机禁用 COMMAND、START、SELECT。", "顏色用 L1 或 R1 加攻擊鍵。連線禁用 COMMAND、START、SELECT。"}},
        {"● Deadzone", new[]{"● 데드존", "● デッドゾーン", "● 死区", "● 死區"}},
        {"● Active", new[]{"● 방향 입력", "● 入力中", "● 已激活", "● 已啟用"}},
        {"Unassigned", new[]{"미지정", "未設定", "未分配", "未指派"}},
        {"Press a key. Esc cancels, Delete clears.", new[]{"키를 누르세요. Esc 취소, Delete 해제.", "キーを押してください。Escで取消、Deleteで解除。", "请按键。Esc 取消，Delete 清除。", "請按鍵。Esc 取消，Delete 清除。"}},
        {"Press a controller button. Esc cancels, Delete clears.", new[]{"패드 버튼을 누르세요. Esc 취소, Delete 해제.", "ボタンを押してください。Escで取消、Deleteで解除。", "请按手柄按钮。Esc 取消，Delete 清除。", "請按控制器按鈕。Esc 取消，Delete 清除。"}},
        {"Duplicate", new[]{"중복 배정", "重複", "重复", "重複"}},
        {"Save anyway?", new[]{"저장할까요？", "保存しますか？", "仍要保存吗？", "仍要儲存嗎？"}},
        {"Bindings saved.", new[]{"키 설정을 저장했습니다.", "設定を保存しました。", "已保存按键设置。", "已儲存按鍵設定。"}},
        {"Select a controller from the list.", new[]{"목록에서 패드를 선택하세요.", "一覧からコントローラーを選択してください。", "请从列表选择手柄。", "請從清單選擇控制器。"}},
        {"Connect a controller.", new[]{"패드를 연결하세요.", "コントローラーを接続してください。", "请连接手柄。", "請連接控制器。"}},
        {"Waiting for input", new[]{"입력 대기", "入力待ち", "等待输入", "等待輸入"}},
        {"Check device. WinMM export requires one pad.", new[]{"패드를 확인하세요. WinMM은 단독 연결 시에만 내보낼 수 있습니다.", "接続を確認してください。WinMM は1台のみ。", "请检查设备。WinMM 导出需要一个手柄。", "請檢查裝置。WinMM 匯出需要一個控制器。"}},
        {"Select the PCSX2 inputprofiles folder. A new Pad 1 profile will be created.", new[]{"PCSX2의 inputprofiles 폴더를 선택하세요. 1P 프로필을 새로 만듭니다.", "PCSX2 の inputprofiles フォルダーに新規作成します。", "请选择 PCSX2 的 inputprofiles 文件夹，将创建 Pad 1 配置。", "請選擇 PCSX2 的 inputprofiles 資料夾，將建立 Pad 1 設定檔。"}},
        {"Select this profile in PCSX2. Check thresholds and in-game shortcuts separately.", new[]{"PCSX2에서 이 프로필을 선택하세요. 임계값과 게임 내 단축키 설정은 별도입니다.", "PCSX2 で選択し、しきい値とゲーム内設定を確認してください。", "请在 PCSX2 中选择此配置，并检查阈值和游戏快捷键。", "請在 PCSX2 中選擇此設定檔，並檢查閾值和遊戲快速鍵。"}},
        {"Settings are incomplete. Install in a new folder and import settings.previous.", new[]{"개인 설정이 불완전합니다. 새 폴더에 설치하고 settings.previous를 선택하세요.", "設定が壊れています。別のフォルダーにインストールし settings.previous を選択してください。", "设置不完整。请安装到新文件夹并导入 settings.previous。", "設定不完整。請安裝到新資料夾並匯入 settings.previous。"}},
        {"Check the Japanese original ISO and BIOS. Run Setup again.", new[]{"일본판 원본 ISO와 BIOS 경로를 확인하고 Setup을 다시 실행하세요.", "日本版の原本ISO、BIOS の場所を確認し、Setup を再実行してください。", "检查日版原始 ISO 和 BIOS 路径后重试安装。", "檢查日版原始 ISO 和 BIOS 路徑後重試安裝。"}},
        {"Choose a short, writable local folder. Existing installations are not overwritten.", new[]{"쓰기 가능한 짧은 로컬 경로를 선택하세요. 기존 설치본은 덮어쓰지 않습니다.", "書き込み可能な短いローカルパスを選択してください。既存の環境は上書きしません。", "请选择路径短且可写的本地文件夹。不会覆盖原安装。", "請選擇路徑短且可寫入的本機資料夾。不會覆寫原安裝。"}},
        {"Repair the bundled runtime using Setup.",new[]{"Setup에서 내장 실행 환경을 복구하세요.","Setup で内蔵ランタイムを修復してください。","使用 Setup 修复内置运行时。","使用 Setup 修復內建執行環境。"}},
        {"Reconnect the same controller, release all buttons and reselect it if its slot changed.", new[]{"같은 패드를 연결하고 버튼과 방향을 모두 놓으세요. 번호가 바뀌면 다시 선택하세요.", "同じパッドを再接続して全ボタンを離し、番号が変わった場合は選び直してください。", "请重新连接同一手柄，松开所有按键。插槽改变时请重新选择。", "請重新連接同一控制器，放開所有按鍵。插槽變更時請重新選擇。"}},
        {"Check the Japanese menu ISO and graphics driver. Keep your existing settings.", new[]{"일본판 메뉴 ISO와 그래픽 드라이버를 확인하세요. 기존 설정은 보존하세요.", "日本版メニューISOとグラフィックドライバーを確認してください。設定は保管してください。", "请检查日版菜单 ISO 和显卡驱动。保留现有设置。", "請檢查日版選單 ISO 和顯示驅動程式。保留現有設定。"}},
        {"Installation check failed. Use a clean copy of the same package in a new folder.", new[]{"설치 파일 검사가 실패했습니다. 같은 버전의 원본 패키지로 새 폴더에 설치하세요.", "ファイルの検証に失敗しました。同じ版を新しいフォルダーに再インストールしてください。", "安装检查失败。请将同一安装包的完整副本放到新文件夹。", "安裝檢查失敗。請將同一安裝套件的完整副本放到新資料夾。"}},
        {"Invalid invitation.", new[]{"올바른 초대코드가 아닙니다.", "招待コードが無効です。", "邀请码无效。", "邀請碼無效。"}},
        {"Clipboard busy.", new[]{"클립보드 사용 중", "クリップボード使用中", "剪贴板正忙。", "剪貼簿忙碌中。"}},
        {"No external checker configured.", new[]{"외부 확인 서비스 미설정", "外部確認先が未設定です。", "未配置外部检测服务。", "未設定外部檢測服務。"}},
        {"reply", new[]{"응답", "応答", "已回复", "已回覆"}},
        {"unknown", new[]{"미확인", "未確認", "未知", "未知"}},
        {"Check unavailable. Verify manually.", new[]{"자동 확인 불가. 직접 확인하세요.", "手動で確認してください。", "无法检查。请手动确认。", "無法檢查。請手動確認。"}},
        {"External service not configured", new[]{"외부 확인 서비스 미설정", "外部確認先未設定", "未配置外部服务", "未設定外部服務"}},
        {"Updates disabled · no trusted source", new[]{"신뢰할 업데이트 출처 미설정 · 자동 업데이트 꺼짐", "更新先未設定・自動更新無効", "未设置信任来源，更新已禁用", "未設定信任來源，已停用更新"}},
        {"Close the launcher. Run the matching Setup.exe and choose Repair.", new[]{"런처를 닫고 같은 판본의 Setup.exe에서 설치 복구를 선택하세요.", "終了後、同じ版の Setup.exe で修復を選択してください。", "请关闭启动器，运行对应的 Setup.exe 并选择 Repair files。", "請關閉啟動器，執行對應的 Setup.exe 並選擇 Repair files。"}},
        {"Reset controls, sound, graphics and room settings? Paths and language stay.", new[]{"입력·사운드·그래픽·방 설정을 초기화할까요? 경로와 언어는 유지합니다.", "操作・音声・表示・部屋設定を初期化しますか？パスと言語は保持します。", "重置操作、声音、图形和房间设置？路径和语言将保留。", "重設操作、音效、圖形和房間設定？路徑和語言將保留。"}},
        {"Reset saved. Restart the launcher.", new[]{"초기화했습니다. 런처를 다시 실행하세요.", "再起動してください。", "已重置。请重启启动器。", "已重設。請重新啟動啟動器。"}},
        {"Reset failed.", new[]{"초기화 실패", "初期化失敗", "重置失败。", "重設失敗。"}},
        {"Clear COMMAND in KEY SETTINGS for online play.", new[]{"온라인에서는 키 설정의 COMMAND 배정을 해제하세요.", "オンラインでは COMMAND を解除してください。", "请在 KEY SETTINGS 中清除 COMMAND 后再联机。", "請在 KEY SETTINGS 中清除 COMMAND 後再連線。"}},
        {"Bind directions and LP, LK, SP, SK in KEY SETTINGS.", new[]{"키 설정에서 방향과 LP, LK, SP, SK를 모두 지정하세요.", "方向と LP, LK, SP, SK を設定してください。", "请在 KEY SETTINGS 中设置方向及 LP、LK、SP、SK。", "請在 KEY SETTINGS 中設定方向及 LP、LK、SP、SK。"}},
        {"Select a controller in KEY SETTINGS.", new[]{"키 설정에서 패드를 선택하세요.", "パッドを選択してください。", "请在 KEY SETTINGS 中选择手柄。", "請在 KEY SETTINGS 中選擇控制器。"}},
        {"Select Keyboard in KEY SETTINGS to host.", new[]{"호스트는 키 설정에서 키보드를 선택하세요.", "ホストはキーボードを選択してください。", "请在 KEY SETTINGS 中选择 Keyboard 后再建房。", "請在 KEY SETTINGS 中選擇 Keyboard 後再建立房間。"}},
        {"Local test only · Japanese menu ISO", new[]{"로컬 시험 전용 · 메뉴용 일본판 ISO", "ローカル専用 · 日本版 ISO", "仅限本地测试 · 日版菜单 ISO", "僅限本機測試 · 日版選單 ISO"}},
        {"Review the host's mode before accepting.", new[]{"동의하기 전에 호스트가 정한 대전 모드를 확인하세요.", "同意する前に対戦モードを確認してください。", "接受前请确认房主的模式。", "接受前請確認房主的模式。"}},
        {"Invalid invitation code. Copy it again.", new[]{"초대코드가 올바르지 않습니다. 다시 복사하세요.", "招待コードを再度コピーしてください。", "邀请码无效，请重新复制。", "邀請碼無效，請重新複製。"}},
        {"Join attempt timed out. Retry with the current invitation.", new[]{"참가 시도 시간이 만료됐습니다. 현재 방의 초대코드로 다시 참가하세요.", "参加がタイムアウトしました。現在の招待コードで再試行してください。", "加入超时。请用当前邀请码重试。", "加入逾時。請用目前的邀請碼重試。"}},
        {"Room authentication failed. Check the current invitation.", new[]{"방 인증에 실패했습니다. 현재 방의 초대코드를 확인하세요.", "部屋の認証失敗。現在の招待コードを確認してください。", "房间认证失败。请检查当前邀请码。", "房間驗證失敗。請檢查目前的邀請碼。"}},
        {"ISO check connection failed. Check host and port.", new[]{"ISO 비교 연결 실패. 호스트 수신 대기와 포트를 확인하세요.", "照合接続失敗。ホストとポートを確認してください。", "ISO 检查连接失败。请检查主机和端口。", "ISO 檢查連線失敗。請檢查主機和連接埠。"}},
        {"Incomplete or invalid ISO exchange. Check both versions.", new[]{"ISO 비교 통신이 불완전하거나 잘못됐습니다. 양쪽 버전을 확인하세요.", "照合通信エラー。両方のバージョンを確認してください。", "ISO 交换不完整或无效。请检查双方版本。", "ISO 交換不完整或無效。請檢查雙方版本。"}},
        {"ISO contents differ. Select the same edition on both PCs.", new[]{"ISO 내용이 다릅니다. 양쪽에서 같은 판본을 선택하세요.", "ISO が一致しません。同じ版を選択してください。", "ISO 内容不同。两台电脑请选择相同版本。", "ISO 內容不同。兩台電腦請選擇相同版本。"}},
        {"ISOs match, but this edition is incompatible with the QR core. Select v0.3.3 QR in ISO SETTINGS on both PCs.", new[]{"양쪽 ISO는 같지만 이 판본은 QR 코어와 호환되지 않습니다. 양쪽 ISO 설정에서 대전용 v0.3.3 QR을 선택하세요.", "ISO は一致しましたが、QR コアには非対応です。両方の ISO 設定で v0.3.3 QR を選択してください。", "ISO 一致但不兼容 QR 内核。双方请在 ISO SETTINGS 选择 v0.3.3 QR。", "ISO 一致但不相容於 QR 核心。雙方請在 ISO SETTINGS 選擇 v0.3.3 QR。"}},
        {"ISO check failed. Check the versions and retry with the current invitation if the host is still waiting.", new[]{"ISO 비교 실패. 양쪽 버전을 확인하고 호스트가 대기 중이면 현재 초대코드로 다시 참가하세요.", "ISO 照合失敗。バージョンを確認し、待機中の部屋の招待コードで再試行してください。", "ISO 检查失败。确认版本，若房主仍在等待请用当前邀请码重试。", "ISO 檢查失敗。確認版本，若房主仍在等待請用目前的邀請碼重試。"}},
        {"Invalid room settings. Create a new room.", new[]{"방 설정을 확인하고 새 방을 만드세요.", "部屋の設定を確認して作り直してください。", "房间设置无效，请重新建房。", "房間設定無效，請重新建立房間。"}},
        {"Only the host can set the match mode.", new[]{"대전 모드는 호스트만 지정할 수 있습니다.", "対戦モードはホストが指定します。", "只有房主能设置模式。", "只有房主能設定模式。"}},
        {"This build cannot start the selected mode. Try Arcade VS.", new[]{"이 버전에서는 선택한 모드를 시작할 수 없습니다. Arcade VS를 선택하세요.", "このモードは未対応です。Arcade VS を選んでください。", "此版本无法运行该模式。请尝试 Arcade VS。", "此版本無法執行該模式。請嘗試 Arcade VS。"}},
        {"Mode verification failed. Check both online packages.", new[]{"대전 모드가 일치하지 않습니다. 양쪽 온라인 패키지를 확인하세요.", "対戦モードが一致しません。両方のバージョンを確認してください。", "模式验证失败。请检查双方联机包。", "模式驗證失敗。請檢查雙方連線套件。"}},
        {"Confirmed game states differ. Keep both reports.", new[]{"확정 전투 상태가 다릅니다. 양쪽 경기 기록을 보관하세요.", "確定状態が一致しません。両者の記録を保存してください。", "双方确认的游戏状态不同。请保留两份报告。", "雙方確認的遊戲狀態不同。請保留兩份報告。"}},
        {"Rematch random states differ.", new[]{"재대전 시작 난수 상태가 다릅니다.", "再戦時の乱数が一致しません。", "再战随机状态不同。", "再戰隨機狀態不同。"}},
        {"Both PCs need 24 of 32 UDP replies. Check UDP and retry.", new[]{"양쪽 모두 UDP 32회 중 24회 이상 응답이 필요합니다. UDP 연결을 확인하고 다시 시도하세요.", "両側でUDP応答が32回中24回必要です。UDP通信を確認してください。", "双方 UDP 均需收到至少 24/32 个回复。请检查后重试。", "雙方 UDP 均需收到至少 24/32 個回覆。請檢查後重試。"}},
        {"Input timed out. Check UDP access on both PCs before retrying.", new[]{"입력 대기가 만료됐습니다. 양쪽 UDP 통신을 확인하고 다시 시도하세요.", "入力待ちが時間切れです。両側のUDP通信を確認して再試行してください。", "输入超时。请检查双方 UDP 后重试。", "輸入逾時。請檢查雙方 UDP 後重試。"}},
        {"State check timed out. Check both PCs for stalls and connectivity.", new[]{"상태 대조가 지연됐습니다. 양쪽 PC의 멈춤과 연결 상태를 확인하세요.", "状態確認が時間切れです。両側の動作停止と通信を確認してください。", "状态检查超时。请检查双方卡顿和连接。", "狀態檢查逾時。請檢查雙方停頓和連線。"}},
        {"Peer response timed out.", new[]{"상대 응답 대기 시간이 지났습니다.", "応答がタイムアウトしました。", "等待对方响应超时。", "等待對方回應逾時。"}},
        {"Check SOUND SETTING and GRAPHIC SETTING.", new[]{"사운드와 그래픽 설정을 확인하세요.", "サウンドとグラフィックの設定を確認してください。", "请检查 SOUND SETTING 和 GRAPHIC SETTING。", "請檢查 SOUND SETTING 和 GRAPHIC SETTING。"}},
        {"Use the same online package, game ISO and shared profile, then create a new room.", new[]{"양쪽의 온라인 패키지, 대전 ISO와 공통 프로필을 일치시킨 뒤 새 방에서 다시 연결하세요.", "オンラインパッケージ、対戦 ISO、共通プロファイルを揃えて新しい部屋で再接続してください。", "双方请使用相同的联机包、游戏 ISO 和共享配置，再重新建房。", "雙方請使用相同的連線套件、遊戲 ISO 和共用設定檔，再重新建立房間。"}},
        {"Battle settings could not be verified. Check both builds.", new[]{"전투 설정 대조 실패. 양쪽의 실행기 버전을 확인하세요.", "対戦設定が一致しません。両方のバージョンを確認してください。", "无法验证对战设置。请检查双方版本。", "無法驗證對戰設定。請檢查雙方版本。"}},
        {"Guest approval timed out.", new[]{"게스트 설정 확인 시간이 만료됐습니다.", "設定の確認時間が過ぎました。", "等待访客批准超时。", "等待訪客核准逾時。"}},
        {"Connection lost. Check the room and TCP port. Rejoin with the active code.", new[]{"연결이 끊겼습니다. 방과 TCP 포트를 확인하고 유효한 코드로 다시 참가하세요.", "切断されました。部屋とTCPポートを確認し、有効なコードで再参加してください。", "连接中断。请检查房间和 TCP 端口后用有效邀请码重新加入。", "連線中斷。請檢查房間和 TCP 連接埠後用有效邀請碼重新加入。"}},
        {"No network route. Check IPv4 access and the host address.", new[]{"연결 경로가 없습니다. IPv4 연결과 호스트 주소를 확인하세요.", "接続経路がありません。IPv4 とホストのアドレスを確認してください。", "无网络路由。请检查 IPv4 和主机地址。", "無網路路由。請檢查 IPv4 和主機位址。"}},
        {"Room or PINE port already in use.", new[]{"대전 또는 PINE 포트가 사용 중입니다.", "対戦または PINE ポートが使用中です。", "房间或 PINE 端口已被占用。", "房間或 PINE 連接埠已被佔用。"}},
        {"Check running game processes before retrying.", new[]{"다시 시도하기 전에 게임 프로세스 종료를 확인하세요.", "再試行前にプロセスの終了を確認してください。", "重试前请检查运行中的游戏进程。", "重試前請檢查執行中的遊戲程序。"}},
        {"Selection input late. Check the connection and create a new room.", new[]{"선택 입력이 늦어 동기화를 중단했습니다. 연결을 확인하고 새 방을 만들어 주세요.", "選択入力が遅れました。接続を確認し、新しい部屋を作成してください。", "选择输入延迟。请检查连接后重新建房。", "選擇輸入延遲。請檢查連線後重新建立房間。"}},
        {"Selection did not start. Check game exit and reopen the room.", new[]{"선택 화면의 입력 처리가 시작되지 않았습니다. 게임 종료를 확인하고 새 방을 만들어 주세요.", "選択画面が開始できません。終了後に部屋を作り直してください。", "未进入选择界面。请确认游戏已退出后重新建房。", "未進入選擇畫面。請確認遊戲已結束後重新建立房間。"}},
        {"Selection mismatch. Check both versions before reconnecting.", new[]{"선택 순서가 다릅니다. 양쪽 버전을 확인하고 다시 접속해 주세요.", "選択順が不一致です。両者のバージョンを確認してください。", "选择不一致。重新连接前请检查双方版本。", "選擇不一致。重新連線前請檢查雙方版本。"}},
        {"Game stopped responding. Check game exit and installation.", new[]{"게임 응답이 중단됐습니다. PCSX2 종료 여부와 설치 파일을 확인해 주세요.", "ゲーム応答なし。終了とファイルを確認してください。", "游戏无响应。请确认退出并检查安装。", "遊戲無回應。請確認結束並檢查安裝。"}},
        {"Session stopped. Check versions and keep the log.", new[]{"세션이 중단됐습니다. 양쪽 버전을 확인하고 해당 경기의 process.json을 보존해 주세요.", "対戦中断。バージョンを確認し、ログを保存してください。", "会话已停止。请检查版本并保留日志。", "工作階段已停止。請檢查版本並保留記錄。"}},
        {"Verification failed. Keep the log.", new[]{"종료 결과를 검증하지 못했습니다. 경기 기록을 보존해 주세요.", "結果を確認できません。ログを保存してください。", "验证失败。请保留日志。", "驗證失敗。請保留記錄。"}},
        {"Match ", new[]{"경기 ", "対戦 ", "对战 ", "對戰 "}},
        {"Last recorded frame ", new[]{"종료 직전 기록 ", "最後の記録フレーム ", "最后记录帧 ", "最後記錄影格 "}},
        {"First error · ", new[]{"최초 오류 · ", "最初のエラー · ", "首个错误 · ", "首個錯誤 · "}},
        {"Copied.", new[]{"복사했습니다.", "コピーしました。", "已复制。", "已複製。"}},
        {"Copy failed.", new[]{"복사 실패", "コピー失敗", "复制失败。", "複製失敗。"}},
        {"Waiting for host settings", new[]{"호스트 설정 수신 중", "設定を受信中", "等待房主设置", "等待房主設定"}},
        {"Checking files…", new[]{"파일 검사 중…", "ファイルを確認中…", "正在检查文件…", "正在檢查檔案…"}},
        {"Preparing…", new[]{"준비 중…", "準備中…", "正在准备…", "正在準備…"}},
        {"Connecting…", new[]{"연결 중…", "接続中…", "正在连接…", "正在連線…"}},
        {"Waiting for last guest", new[]{"직전 게스트 대기 중", "前のゲストを待機中", "等待上一位访客", "等待上一位訪客"}},
        {"Waiting for connection", new[]{"연결 대기 중", "接続待ち", "等待连接", "等待連線"}},
        {"Outside your LAN, share your public IPv4 and forwarded port.", new[]{"외부 참가자에게는 공인 IPv4와 포트 포워딩한 번호를 공유하세요.", "外部には公開 IPv4 と転送ポートを共有してください。", "局域网外请分享公网 IPv4 和转发端口。", "區域網路外請分享公用 IPv4 和轉送連接埠。"}},
        {"Check IPv4 and port.", new[]{"IPv4와 포트를 확인하세요.", "アドレスを確認してください。", "请检查 IPv4 和端口。", "請檢查 IPv4 和連接埠。"}},
        {"Waiting for guest approval", new[]{"게스트 확인 대기 중", "対戦相手の確認待ち", "等待访客同意", "等待訪客同意"}},
        {"Review host settings · 45 seconds", new[]{"호스트 전투 설정 확인 · 45초", "対戦設定を確認 · 45秒", "请确认房主设置 · 45 秒", "請確認房主設定 · 45 秒"}},
        {"Verifying settings…", new[]{"설정 대조 중…", "設定を確認中…", "正在验证设置…", "正在驗證設定…"}},
        {"Settings agreed · Waiting for both", new[]{"설정 일치 · 양측 준비 대기", "設定一致 · 双方の準備待ち", "设置已确认 · 等待双方准备", "設定已確認 · 等待雙方準備"}},
        {"Both ready · Starting", new[]{"양측 준비 완료 · 시작 중", "双方準備完了 · 開始", "双方已准备 · 正在启动", "雙方已準備 · 正在啟動"}},
        {"Connected", new[]{"연결됨", "接続済み", "已连接", "已連線"}},
        {"No sample. Check UDP access.", new[]{"응답 없음. UDP 통신을 확인하세요.", "応答なし。UDP通信を確認。", "无样本。请检查 UDP。", "無樣本。請檢查 UDP。"}},
        {"Few replies. Check UDP and congestion.", new[]{"표본 부족. UDP 통신과 회선 혼잡을 확인하세요.", "応答不足。UDPと混雑を確認。", "回复过少。请检查 UDP 和网络拥堵情况。", "回覆過少。請檢查 UDP 和網路壅塞情形。"}},
        {"High RTT. Try a nearer peer.", new[]{"지연이 높습니다. 가까운 상대와 비교해 보세요.", "高遅延。近い相手で確認。", "RTT 较高。请尝试距离较近的对手。", "RTT 較高。請嘗試距離較近的對手。"}},
        {"Unstable sample. Pause downloads.", new[]{"편차 또는 미수신. 다운로드를 잠시 멈춰 보세요.", "ばらつきあり。ダウンロードを一時停止。", "样本不稳定。请暂停下载。", "樣本不穩定。請暫停下載。"}},
        {"Stable during this short check.", new[]{"이번 짧은 측정에서는 안정적입니다.", "今回の短い測定では安定しています。", "本次短时检测稳定。", "本次短時間檢測穩定。"}},
        {"Local UDP pre-check · Match ", new[]{"이 PC의 UDP 사전 측정 · 경기 ", "この端末のUDP事前測定 · 対戦 ", "本地 UDP 预检 · 对战 ", "本機 UDP 預檢 · 對戰 "}},
        {"No reply ", new[]{"미수신 ", "未受信 ", "无回复 ", "無回覆 "}},
        {"Spread", new[]{"편차", "ばらつき", "波动", "波動"}},
        {" · Network measured", new[]{" · 회선 측정 완료", " · 回線測定済み", " · 网络测量完成", " · 網路測量完成"}},
        {"Agreed RTT ", new[]{"합의 RTT ", "合意RTT ", "协定 RTT ", "協定 RTT "}},
        {"Delay", new[]{"입력 지연", "遅延", "延迟", "延遲"}},
        {"Rollback", new[]{"롤백 창", "ロールバック", "回滚", "回溯"}},
        {"Completed", new[]{"대전 완료", "終了", "已完成", "已完成"}},
        {"Cancelled", new[]{"취소됨", "キャンセル", "已取消", "已取消"}},
        {"File check timed out.", new[]{"파일 검사 시간 초과", "確認時間超過", "文件检查超时。", "檔案檢查逾時。"}},
        {"Select the QR installation containing live.cjs in ISO SETTINGS.", new[]{"ISO 설정에서 live.cjs가 있는 QR 설치 폴더를 선택하세요.", "ISO設定で live.cjs のある QR フォルダーを選択してください。", "请在 ISO SETTINGS 选择含 live.cjs 的 QR 安装目录。", "請在 ISO SETTINGS 選擇含 live.cjs 的 QR 安裝目錄。"}},

        {"Check Node.js and the QR installation.", new[]{"Node.js와 QR 설치 상태를 확인하세요.", "Node.js と QR を確認してください。", "请检查 Node.js 及 QR 安装。", "請檢查 Node.js 及 QR 安裝。"}},
        {"Choose the v0.3.3 QR ISO in ISO SETTINGS.", new[]{"ISO 설정에서 v0.3.3 QR 대전용 ISO를 지정하세요.", "ISO設定で v0.3.3 QR を選択してください。", "请在 ISO SETTINGS 选择 v0.3.3 QR ISO。", "請在 ISO SETTINGS 選擇 v0.3.3 QR ISO。"}},
        {"Select the bundled KOFXI-v06-QR-Order folder in ISO SETTINGS.", new[]{"ISO 설정에서 이 실행기와 함께 만든 KOFXI-v06-QR-Order 폴더를 선택하세요.", "ISO設定で同梱の KOFXI-v06-QR-Order を選択してください。", "请在 ISO SETTINGS 选择随附的 KOFXI-v06-QR-Order 文件夹。", "請在 ISO SETTINGS 選擇隨附的 KOFXI-v06-QR-Order 資料夾。"}},
        {"Check the BIOS file and paths.json.", new[]{"QR용 BIOS 파일과 paths.json의 bios 경로를 확인하세요.", "BIOS と paths.json を確認してください。", "请检查 BIOS 文件及 paths.json。", "請檢查 BIOS 檔案及 paths.json。"}},
        {"Check iso, bios and displaySource in paths.json.", new[]{"paths.json의 iso, bios, displaySource 절대 경로를 확인하세요.", "paths.json のパスを確認してください。", "请检查 paths.json 中的 iso、bios 和 displaySource。", "請檢查 paths.json 中的 iso、bios 和 displaySource。"}},
        {"Restore this file from the verified QR installation.", new[]{"검증된 QR 설치본에서 해당 파일을 복원하세요.", "検証済み QR のファイルを復元してください。", "请从已验证的 QR 安装中恢复此文件。", "請從已驗證的 QR 安裝中還原此檔案。"}},
        {"ISO comparison only. This build cannot start this edition.", new[]{"ISO 비교만 가능합니다. 이 판본은 아직 대전을 시작할 수 없습니다.", "ISO 照合のみ。この版は起動できません。", "仅可比较 ISO。此版本无法启动对战。", "僅可比較 ISO。此版本無法啟動對戰。"}},
        {"Online core", new[]{"온라인 코어", "対戦コア", "联机内核", "連線核心"}},
        {"Display source", new[]{"화면 설정 출처", "画面設定の参照元", "显示来源", "顯示來源"}},
        {" (includes defaults)", new[]{" (기본값 포함)", " (既定値あり)", " （含默认值）", " （含預設值）"}},
        {"Select an input device.", new[]{"입력 장치를 선택하세요.", "入力デバイスを選択してください。", "请选择输入设备。", "請選擇輸入裝置。"}},
        {"Ready · Waiting for opponent…", new[]{"준비 완료 · 상대방 확인 대기 중…", "準備完了 · 相手の確認待ち…", "已准备 · 等待对手…", "已準備 · 等待對手…"}},
        {"Summary only. No raw logs.", new[]{"요약만 포함합니다. 원본 로그는 제외됩니다.", "要約のみ。ログなし。", "仅摘要，不含原始日志。", "僅摘要，不含原始記錄。"}},
        {"Operation failed", new[]{"작업 실패", "操作に失敗しました", "操作失败", "操作失敗"}},
        {"Copied", new[]{"복사 완료", "コピーしました", "已复制", "已複製"}},
        {"Saved in Diagnostics", new[]{"Diagnostics에 저장됨", "Diagnostics に保存", "已保存到 Diagnostics", "已儲存至 Diagnostics"}},
        {"Saved in Backups", new[]{"Backups에 저장됨", "Backups に保存", "已保存到 Backups", "已儲存至 Backups"}},
        {"Backup failed", new[]{"백업 실패", "保存失敗", "备份失败", "備份失敗"}},
        {"Restore and restart manually? Current settings will be backed up.", new[]{"현재 설정을 백업하고 복원할까요? 이후 재시작해 주세요.", "現在の設定を保存して復元しますか？再起動が必要です。", "还原并手动重启？将备份当前设置。", "還原並手動重新啟動？將備份目前設定。"}},
        {"Restart the launcher", new[]{"런처를 다시 실행하세요.", "再起動してください", "请重启启动器", "請重新啟動啟動器"}},
        {"Check the backup in Backups", new[]{"Backups 안의 설정 백업을 확인하세요.", "Backups 内の設定を確認してください", "请检查 Backups 中的备份", "請檢查 Backups 中的備份"}},
        {"Choose a location for the new installation.", new[]{"새 설치 위치를 선택하세요.", "保存先を選択してください。", "请选择新安装的位置。", "請選擇新安裝的位置。"}},
        {"New installation folder", new[]{"새 설치 폴더", "新規インストール先", "新安装文件夹", "新安裝資料夾"}},
        {"Choose a parent folder", new[]{"상위 폴더 선택", "親フォルダーを選択", "请选择上级文件夹", "請選擇上層資料夾"}},
        {"Choose a short, writable local folder outside existing installations with enough free space.", new[]{"기존 설치본 밖에서 쓰기 가능한 짧은 로컬 경로를 선택하세요. 충분한 여유 공간이 필요합니다.", "十分な空き容量の書き込み可能な短い別の場所を選択してください。", "请选择现有安装外路径短、可写且空间充足的本地文件夹。", "請選擇現有安裝外路徑短、可寫入且空間充足的本機資料夾。"}},
        {"Close the game and launcher. Select the installation.", new[]{"게임과 런처를 닫고 설치 폴더를 선택하세요.", "終了してインストール先を選択してください。", "请关闭游戏和启动器，选择安装目录。", "請關閉遊戲和啟動器，選擇安裝目錄。"}},
        {"Apply verified files here? Originals are backed up beside this folder.", new[]{"원본을 상위 폴더에 백업하고 검증된 파일을 적용할까요?", "元ファイルを退避して適用しますか？", "在此应用已验证文件？原文件会备份到同级目录。", "在此套用已驗證檔案？原檔案會備份到同層目錄。"}},
        {"Files changed · ", new[]{"적용 파일 수 · ", "変更数 · ", "已更改文件数 · ", "已變更檔案數 · "}},
        {"Installed. Open this file:", new[]{"설치 완료. 아래 파일을 실행하세요.", "インストール完了。起動ファイル", "安装完成。请打开此文件", "安裝完成。請開啟此檔案"}},
        {"No unique compatible settings. Choose a settings file? No uses defaults.", new[]{"호환 설정을 하나로 정할 수 없습니다. 설정 파일을 선택할까요? 아니요를 누르면 기본값을 사용합니다.", "設定を特定できません。設定ファイルを選びますか？「いいえ」で初期設定を使用します。", "未找到唯一兼容设置。手动选择设置文件？选 No 使用默认值。", "未找到唯一相容設定。手動選擇設定檔？選 No 使用預設值。"}},
        {"Settings or backup", new[]{"설정 또는 백업", "設定またはバックアップ", "设置或备份", "設定或備份"}},
        {"Japanese original menu ISO", new[]{"메뉴용 일본판 원본 ISO", "日本版オリジナル ISO", "日版原始菜单 ISO", "日版原始選單 ISO"}},
        {"Compatible online ISO", new[]{"온라인 대전용 ISO", "対戦用 ISO", "兼容的联机 ISO", "相容的連線 ISO"}},
        {"Select your trusted PCSX2", new[]{"신뢰하는 PCSX2를 선택하세요", "信頼できる PCSX2 を選択", "选择可信的 PCSX2", "選擇可信任的 PCSX2"}},
        {"Software display",new[]{"소프트웨어 표시","ソフトウェア描画","软件渲染","軟體繪製"}},
        {"Check the installation and try again.",new[]{"설치 파일을 확인한 후 다시 시도하세요.","インストール内容を確認して再試行してください。","请检查安装后重试。","請檢查安裝後重試。"}},
        {"Check host and port.",new[]{"호스트와 포트를 확인하세요.","ホストとポートを確認してください。","请检查主机和端口。","請檢查主機和連接埠。"}},
        {LocalEdition.Missing,new[]{"온라인 대전에는 검증된 v0.3.3 QR이 필요합니다. ISO SETTINGS에서 선택하거나 원본 옆에 KOFXI-JP-v0.3.3-qr.iso로 두세요.","対戦には検証済み v0.3.3 QR が必要です。ISO SETTINGS で選ぶか、原本と同じ場所に KOFXI-JP-v0.3.3-qr.iso として保存してください。","联机需要验证过的 v0.3.3 QR。请在 ISO SETTINGS 中选择，或将 KOFXI-JP-v0.3.3-qr.iso 放在原版旁。","連線需要驗證過的 v0.3.3 QR。請在 ISO SETTINGS 中選擇，或將 KOFXI-JP-v0.3.3-qr.iso 放在原版旁。"}},
        {LocalEdition.Pending,new[]{"설정을 사용할 수 있습니다. 원본 메뉴를 사용하려면 로컬 설정을 마치세요. QR은 선택 사항입니다.","設定を使用できます。元のメニューを使うにはローカル設定を完了してください。QR は任意です。","可以进行设置。完成本地设置后可使用原菜单。QR 可选。","可以進行設定。完成本機設定後可使用原選單。QR 可選。"}},
        {HostChecks.Notice,new[]{"Windows 구성 요소를 확인하세요. Visual C++ x64 및 .NET 4.8과 Windows PowerShell이 필요합니다.","Windows の必須コンポーネントを確認してください。","请检查 Windows 必需组件。","請檢查 Windows 必要元件。"}},
        {LocalEdition.Later,new[]{"지금 원본 메뉴, BIOS를 지정할까요? 아니요를 선택하면 설정만 먼저 설치합니다. QR은 선택 사항입니다.","原本、BIOS を指定しますか？「いいえ」で設定のみをインストールします。QR は任意です。","现在指定原版、BIOS 和 PCSX2 吗？选否仅安装设置。QR 可选。","現在指定原版、BIOS 和 PCSX2 嗎？選否僅安裝設定。QR 可選。"}},
        {LocalEdition.Ready,new[]{"로컬 파일을 확인했습니다. 런처를 다시 실행하세요.","ファイルを確認しました。再起動してください。","本地文件已验证。请重启启动器。","本機檔案已驗證。請重新啟動啟動器。"}},
        {"Audio unavailable", new[]{"소리를 재생할 수 없습니다", "音声を再生できません", "音频不可用", "音訊無法使用"}},
        {"Failed", new[]{"실패", "失敗", "失败", "失敗"}},
        {"Cleanup unconfirmed", new[]{"종료 확인 불가", "終了未確認", "无法确认退出", "無法確認結束"}},
        {"Check your input settings.", new[]{"입력 설정을 확인하세요.", "入力設定を確認してください。", "请检查输入设置。", "請檢查輸入設定。"}},
        {"Check the online installation, ISO, BIOS and starting save.", new[]{"온라인 설치본, ISO, BIOS와 시작 세이브를 확인하세요.", "オンライン版、ISO、BIOS、開始セーブを確認してください。", "请检查联机安装、ISO、BIOS 和初始存档。", "請檢查連線安裝、ISO、BIOS 和初始存檔。"}},
        {"PCSX2 or PINE connection failed.", new[]{"PCSX2 실행 또는 PINE 연결에 실패했습니다.", "PCSX2 起動または PINE 接続に失敗しました。", "PCSX2 启动或 PINE 连接失败。", "PCSX2 啟動或 PINE 連線失敗。"}},
        {"Check the controller and slot.", new[]{"패드 연결과 슬롯을 확인하세요.", "コントローラーとスロットを確認してください。", "请检查手柄和插槽。", "請檢查控制器和插槽。"}},
        {"Another session is running.", new[]{"다른 세션이 실행 중입니다.", "別のセッションが実行中です。", "另一个会话正在运行。", "另一個工作階段正在執行。"}},
        {"Check Node.js and Windows permissions.", new[]{"Node.js 및 Windows 권한을 확인하세요.", "Node.js と Windows の権限を確認してください。", "请检查 Node.js 和 Windows 权限。", "請檢查 Node.js 和 Windows 權限。"}},
        {"Fullscreen", new[]{"전체 화면", "全画面", "全屏", "全螢幕"}},
        {"Windowed", new[]{"창 모드", "ウィンドウ", "窗口模式", "視窗模式"}},
        {" (fixed)", new[]{" (고정)", " (固定)", " (固定)", " (固定)"}},
        {"Select the original Japanese KOF XI menu ISO", new[]{"KOF XI 일본판 원본 메뉴 ISO를 선택하세요", "KOF XI 日本版のオリジナルメニュー ISO を選択", "请选择 KOF XI 日版原始菜单 ISO", "請選擇 KOF XI 日版原始選單 ISO"}},
        {"Confirm settings", new[]{"설정을 확인하세요", "設定を確認してください", "请确认设置", "請確認設定"}},
        {"Arrow keys   Move      Enter   Select      Esc   Close", new[]{"방향키   이동      Enter   선택      Esc   닫기", "矢印   移動      Enter   決定      Esc   閉じる", "方向键   移动      Enter   选择      Esc   关闭", "方向鍵   移動      Enter   選擇      Esc   關閉"}},
        {"Check the selected file or permissions.", new[]{"선택한 파일과 접근 권한을 확인하세요.", "ファイルとアクセス権を確認してください。", "请检查所选文件和权限。", "請檢查所選檔案和權限。"}},
        {"Unsupported PCSX2 key. Change KEY SETTINGS.", new[]{"지원하지 않는 PCSX2 키입니다. KEY SETTINGS에서 변경하세요.", "未対応のキーです。KEY SETTINGS で変更してください。", "PCSX2 不支持此键。请在 KEY SETTINGS 更改。", "PCSX2 不支援此鍵。請在 KEY SETTINGS 變更。"}},
        {"Check the host, port and invitation code.", new[]{"호스트, 포트, 초대코드를 확인하세요.", "ホスト、ポート、招待コードを確認してください。", "请检查主机、端口和邀请码。", "請檢查主機、連接埠和邀請碼。"}},
    };
    internal static string Get(string code,string english) {
        int i=Array.IndexOf(Codes,code);
        string[] v;
        return i>0 && Rows.TryGetValue(english,out v) && !String.IsNullOrWhiteSpace(v[i-1]) ? v[i-1] : english;
    }
    internal static string Current(string english) { return Get(PackageFiles.Language,english); }
    internal static string Detail(Exception e) {
        var text=e.Message??"";
        foreach(var row in Rows) {
            string translated=Current(row.Key);
            if(text==translated || text.StartsWith(translated+"\n",StringComparison.Ordinal) ||
                text.Contains("\n"+translated)) return text;
        }
        string hint=text.StartsWith("Unsupported PCSX2 key") ? "Unsupported PCSX2 key. Change KEY SETTINGS." :
          text=="Check Xbox bindings." ? "Check your input settings." : "Check the selected file or permissions.";
        return Current(hint)+" ["+e.GetType().Name+" 0x"+e.HResult.ToString("X8")+"]";
    }
    internal static string Failure(string code,string original) {
        switch(code){
            case "startup":case "process":return Current("Check the installation and try again.");
            case "port":return Current("Check host and port.");
            case "assets":return Current("Check the online installation, ISO, BIOS and starting save.");
            case "emulator":return Current("PCSX2 or PINE connection failed.");
            case "controller":return Current("Check the controller and slot.");
            case "busy":return Current("Another session is running.");
            case "start":case "stdin":return Current("Check Node.js and Windows permissions.");
        }
        if(!String.IsNullOrEmpty(original)){
            if(original.Contains("IPv4")||original.Contains("포트"))return Current("Check the host, port and invitation code.");
            if(original.Contains("패드")||original.Contains("입력"))return Current("Check your input settings.");
            if(original.Contains("Node"))return Current("Check Node.js and Windows permissions.");
            if(original.Contains("ISO")||original.Contains("경로")||original.Contains("설치"))return Current("Check the online installation, ISO, BIOS and starting save.");
        }
        return Current("Session stopped. Check versions and keep the log.");
    }
 }
}
