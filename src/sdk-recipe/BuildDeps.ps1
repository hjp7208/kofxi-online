param([Parameter(Mandatory=$true)][string]$Sources,[string]$NewRoot,[switch]$InspectOnly)
$ErrorActionPreference='Stop'
$env:KXI_SOURCES=(Resolve-Path -LiteralPath $Sources).Path
function Assert-Digest([string]$Path,[string]$Digest){
 if((Get-FileHash -LiteralPath $Path).Hash -ne $Digest){throw "Mismatch $Path"}
}
$pins=Get-Content -Raw -Encoding UTF8 "$PSScriptRoot\hashes.json"|ConvertFrom-Json
foreach($item in $pins.PSObject.Properties){
 $base=if($item.Name -like 'dep-*.cmd'){$PSScriptRoot}else{$env:KXI_SOURCES}
 Assert-Digest (Join-Path $base $item.Name) $item.Value
}
$archives=Get-Content -Raw -Encoding UTF8 "$env:KXI_SOURCES\archives.json"|ConvertFrom-Json
if($archives.Count -ne 21){throw 'archive count'}
foreach($item in $archives){
 if([IO.Path]::GetFileName($item.file) -ne $item.file){throw 'name'}
 Assert-Digest "$env:KXI_SOURCES\archives\$($item.file)" $item.sha256
}
if($InspectOnly){'verified local archives, patches and 19 scripts';return}
if(!$NewRoot -or $NewRoot -notmatch '^[A-Za-z]:\\[a-zA-Z0-9_-]{1,12}$' -or (Test-Path -LiteralPath $NewRoot)){throw 'Supply a new short drive-root path'}
$env:KXI_WORK=(New-Item -ItemType Directory -Path $NewRoot).FullName
foreach($name in 'deps','deps-inputs','scratch'){[void](New-Item -ItemType Directory -Path "$NewRoot\$name")}
$env:TEMP=$env:TMP="$NewRoot\scratch"
foreach($item in $archives){
 $dest="$NewRoot\deps-inputs\$($item.file)"
 [IO.File]::Copy("$env:KXI_SOURCES\archives\$($item.file)",$dest)
 Assert-Digest $dest $item.sha256
}
foreach($i in 1..19){
 $task='dep-{0:D2}.cmd' -f $i
 & "$PSScriptRoot\$task"
 if($LASTEXITCODE){throw "$task failed"}
}
