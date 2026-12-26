param([int]$GameProcess,[int]$Battle)
$ErrorActionPreference='Stop'
$profileData=$env:KOFXI_LOCAL_INPUT | ConvertFrom-Json
$src=[IO.File]::ReadAllText("$PSScriptRoot/InputState.cs") + [Environment]::NewLine + [IO.File]::ReadAllText("$PSScriptRoot/InputReader.cs")
Add-Type -TypeDefinition $src -ReferencedAssemblies System.Core,System.Drawing
$reader=[KofXiOnline.PersonalReader]::new($profileData.map,$profileData.slot,$profileData.id,$profileData.zone,$GameProcess,[bool]$Battle)
while($null -ne ($line=[Console]::ReadLine())){
    $mask=$reader.Read()
    $seq=[int]$line
    $reply=if($mask -lt 0){'{"slot":0,"disconnected":true}'}else{'{"slot":0,"mask":'+$mask+'}'}
    [Console]::WriteLine('{"seq":'+$seq+',"sample":'+$reply+'}')
    [Console]::Out.Flush()
}
