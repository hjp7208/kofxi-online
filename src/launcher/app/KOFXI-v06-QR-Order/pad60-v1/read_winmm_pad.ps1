param([ValidateRange(-1,15)][int]$Slot=-1, [switch]$Stream)
$ErrorActionPreference='Stop'
Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
public static class WinPad {
    [StructLayout(LayoutKind.Sequential)]
    public struct State {
        public uint Size, Flags, X, Y, Z, R, U, V, Buttons, ButtonNumber, Pov, Reserved1, Reserved2;
    }
    [DllImport("winmm.dll")]
    public static extern uint joyGetPosEx(uint slot, ref State state);
    [DllImport("winmm.dll")]
    public static extern uint joyGetNumDevs();
}
'@
function Read-Pad([int]$Index, [switch]$Listing) {
    $state=New-Object WinPad+State
    $state.Size=[Runtime.InteropServices.Marshal]::SizeOf($state)
    $state.Flags=0xC1 # JOY_RETURNX | JOY_RETURNPOV | JOY_RETURNBUTTONS
    if ($Stream) { $state.Flags=0xff }
    $status=[WinPad]::joyGetPosEx($Index,[ref]$state)
    if ($status -ne 0) {
        if ($Listing -and $status -in 2,6,165,167) { return }
        # JOYERR_UNPLUGGED is recoverable. Keep polling the same slot.
        if ($Stream -and $status -eq 167) { return $null }
        throw "joyGetPosEx slot $Index returned $status"
    }
    if ($Stream) { return $state }
    [pscustomobject]@{slot=$Index; buttons=$state.Buttons; pov=$state.Pov; x=$state.X}
}
if ($Stream) {
    if ($Slot -lt 0) { throw 'Stream requires one explicit slot' }
    while ($null -ne ($request=[Console]::ReadLine())) {
        try {
            $state=Read-Pad $Slot
            if ($null -eq $state) {
                $reply='{{"seq":{0},"sample":{{"slot":{1},"disconnected":true}}}}' -f [int]$request,$Slot
            } else {
                $reply='{{"seq":{0},"sample":{{"slot":{1},"buttons":{2},"pov":{3},"x":{4},"axes":[{4},{5},{6},{7},{8},{9}]}}}}' -f
                    [int]$request,$Slot,$state.Buttons,$state.Pov,$state.X,$state.Y,$state.Z,$state.R,$state.U,$state.V
            }
        } catch {
            [Console]::WriteLine((@{seq=[int]$request; error=$_.Exception.Message} | ConvertTo-Json -Compress))
            [Console]::Out.Flush()
            return
        }
        [Console]::WriteLine($reply)
        [Console]::Out.Flush()
    }
    return
}
$slots=@(for ($i=0; $i -lt [Math]::Min(16,[int][WinPad]::joyGetNumDevs()); $i++) {
    $sample=Read-Pad $i -Listing
    if ($null -ne $sample) { $i }
})
[pscustomobject]@{api="joyGetPosEx";slots=$slots} | ConvertTo-Json -Compress