param([string]$NewRoot,[string]$Tools,[int]$First=1,[int]$Last=19)
$ErrorActionPreference='Stop'
if($NewRoot -notmatch '^[A-Za-z]:\\[a-zA-Z0-9_-]{1,12}$' -or $Tools -notmatch '^[A-Za-z]:\\[a-zA-Z0-9_\\-]+$'){throw 'short roots required'}
if($First -lt 1 -or $Last -gt 19 -or $Last -lt $First){throw 'bounds'}
foreach($bin in 'ninja\ninja.exe','cmake\bin\cmake.exe','python\python.exe'){if(!(Test-Path "$Tools\$bin")){throw $bin}}
if(Get-Process -Name cl,link,msbuild -ErrorAction SilentlyContinue){throw 'other build'}
$env:KXI_SOURCES="$PSScriptRoot\deps-sources"
$env:KXI_WORK=$NewRoot
& "$PSScriptRoot\sdk-recipe\BuildDeps.ps1" -Sources $env:KXI_SOURCES -InspectOnly
if($First -eq 1){
 New-Item -ItemType Directory -Path $NewRoot|Out-Null
 foreach($sub in 'deps','deps-inputs','scratch'){New-Item -ItemType Directory -Path "$NewRoot\$sub"|Out-Null}
 foreach($a in (Get-Content "$env:KXI_SOURCES\archives.json" -Raw|ConvertFrom-Json)){
  $dest="$NewRoot\deps-inputs\$($a.file)"
  [IO.File]::Copy("$env:KXI_SOURCES\archives\$($a.file)",$dest)
  if((Get-FileHash $dest).Hash -ne $a.sha256){throw 'archive'}
 }
}
$env:TEMP=$env:TMP="$NewRoot\scratch"
$env:PYTHONDONTWRITEBYTECODE='1'
$env:KXI_PORTABLE=$Tools
$env:KXI_REPRO=$PSScriptRoot
foreach($n in $First..$Last){
 $k='dep-{0:d2}' -f $n
 if((Get-PSDrive -Name ($NewRoot.Substring(0,1))).Free -lt 30GB -or [long](node -p "require('os').freemem()") -lt 4GB){throw 'resources'}
 $text=[IO.File]::ReadAllText("$PSScriptRoot\sdk-recipe\$k.cmd")
 $text=$text -replace '(?m)^call .*vcvars64.*$', 'call "%KXI_REPRO%\tool.cmd" || exit /b 1'
 $text=$text.Replace('%INSTALLDIR%\bin;%PATH%','%INSTALLDIR%\bin;%KXI_PORTABLE%\ninja;%KXI_PORTABLE%\cmake\bin;%KXI_PORTABLE%\python;%PATH%')
 if(!$text.Contains('tool.cmd') -or !$text.Contains('KXI_PORTABLE')){throw $k}
 $cmd="$NewRoot\$k.cmd"
 if((Test-Path $cmd) -or (Test-Path "$NewRoot\$k.log")){throw 'existing'}
 [IO.File]::WriteAllText($cmd,($text -replace '\r?\n',([Environment]::NewLine)),[Text.Encoding]::ASCII)
 "$(Get-Date -Format o) starting $k"
 & $env:ComSpec /d /c "$cmd > $NewRoot\$k.log 2>&1"
 if($LASTEXITCODE){throw $k}
 "$(Get-Date -Format o) complete $k"
}