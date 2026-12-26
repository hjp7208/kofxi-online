param([Parameter(Mandatory)][ValidateRange(1,2147483647)][int]$GameProcess,[switch]$Prepare)
$ErrorActionPreference='Stop'
Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
public static class GameKeys {
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr window);
    [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr window);
    [DllImport("user32.dll")] public static extern IntPtr MonitorFromWindow(IntPtr window, uint flags);
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr window, out uint pid);
    [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int key);
}
'@
if ($Prepare) {
    $watch=[Diagnostics.Stopwatch]::StartNew()
    $since=$null
    do {
        $game=Get-Process -Id $GameProcess -ErrorAction Stop
        $window=$game.MainWindowHandle
        $foreground=[GameKeys]::GetForegroundWindow()
        [uint32]$owner=0
        [void][GameKeys]::GetWindowThreadProcessId($foreground,[ref]$owner)
        $visible=$window -ne [IntPtr]::Zero -and [GameKeys]::IsWindowVisible($window)
        $onScreen=$visible -and ![GameKeys]::IsIconic($window) -and [GameKeys]::MonitorFromWindow($window,0) -ne [IntPtr]::Zero
        $focused=$onScreen -and $foreground -eq $window -and $owner -eq $GameProcess
        if (!$focused) {$since=$null} elseif ($null -eq $since) {$since=$watch.ElapsedMilliseconds}
        $ready=$focused -and ($watch.ElapsedMilliseconds-$since -ge 2000)
        $status=[ordered]@{pid=$GameProcess;hwnd=$window.ToInt64();title=$game.MainWindowTitle;visible=$visible;onScreen=$onScreen;foregroundPid=$owner;focused=$focused;ready=$ready;elapsedMs=$watch.ElapsedMilliseconds}
        if ($ready -or $watch.ElapsedMilliseconds -ge 45000) { break }
        Start-Sleep -Milliseconds 200
    } while ($true)
    [Console]::OutputEncoding=New-Object System.Text.UTF8Encoding($false)
    [Console]::WriteLine(($status | ConvertTo-Json -Compress))
    return
}
$keys=@(0x26,0x28,0x25,0x27,0x5a,0x58,0x43,0x56,0x41,0x53,0x44,0x46,0x47,0x48)
while ($null -ne ($line=[Console]::ReadLine())) {
    $window=[GameKeys]::GetForegroundWindow()
    [uint32]$owner=0
    [void][GameKeys]::GetWindowThreadProcessId($window,[ref]$owner)
    $focused=$owner -eq $GameProcess
    $held=0
    if ($focused) {
        for ($i=0;$i -lt $keys.Count;$i++) {
            if ([GameKeys]::GetAsyncKeyState($keys[$i]) -lt 0) { $held=$held -bor (1 -shl $i) }
        }
        if ([GameKeys]::GetForegroundWindow() -ne $window) { $focused=$false; $held=0 }
    }
    # Only numeric fields and a fixed JSON boolean are emitted on the per-frame path.
    $seq=[int]$line
    $active=if ($focused) { 'true' } else { 'false' }
    $reply='{{"seq":{0},"sample":{{"slot":0,"focused":{1},"held":{2}}}}}' -f $seq,$active,$held
    [Console]::WriteLine($reply)
    [Console]::Out.Flush()
}
