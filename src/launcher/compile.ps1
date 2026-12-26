param([Parameter(Mandatory=$true)][string]$OutDir)
$ErrorActionPreference='Stop'
$homeDir=(Resolve-Path -LiteralPath $OutDir).Path
$kit="$homeDir\Play"
$gui="$homeDir\gui"
$plan=Get-Content "$homeDir\candidate.json" -Raw|ConvertFrom-Json
if((Get-FileHash "$homeDir\Install.in.cs").Hash -ne $plan.setup -or (Get-FileHash "$homeDir\Find5.cs").Hash -ne $plan.find){throw 'source'}
if((Get-FileHash "$kit\payload\KOFXI-v06-QR-Order\runtime\pcsx2-qt.exe").Hash -ne $plan.core){throw 'core'}
if((Get-FileHash "$kit\payload\KOFXI-v06-QR-Order\manifest.json").Hash -ne $plan.pin){throw 'manifest'}
$out=(New-Item -ItemType Directory -Path "$homeDir\build-$([guid]::NewGuid().ToString('N').Substring(0,6))").FullName
$env:TEMP=$env:TMP=$out
$csc="$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if((Get-FileHash "$kit\sources.json").Hash -ne $plan.sources){throw "catalog"}
$catalog=Get-Content "$kit\sources.json" -Raw |ConvertFrom-Json
$files=foreach($item in $catalog.PSObject.Properties){
 $f=Join-Path $gui $item.Name
 if((Get-FileHash $f).Hash -ne $item.Value){throw "source mismatch $f"}
 if($item.Name -ne 'Setup.cs'){$f}
}
if(!(($files -contains "$gui\ProcessSession.cs") -and ($files -contains "$gui\OnlineSession.cs"))){throw 'missing session sources'}
$opts=@('/reference:System.IO.Compression.dll','/nologo','/warnaserror+','/reference:System.Configuration.dll','/reference:System.Xml.dll','/platform:x64','/codepage:65001','/optimize+','/reference:System.Windows.Forms.dll','/reference:System.Drawing.dll','/reference:System.Web.Extensions.dll','/define:VS_MODES,ISO_MATCH,AUTO_CARD,ORDER_SYNC,HUD_POSITION,PERSONAL_INPUT,PERSONAL_OPTIONS,BATTLE_RULES',"/resource:$kit\qr-check.cjs,qr-check.cjs","/resource:$kit\payload\order-pin.json,release.json","/resource:$kit\files.sha256,files.sha256")

$exe="$kit\payload\KOF XI Direct Menu.exe"
if((Test-Path $exe) -or (Test-Path "$kit\Setup.exe") -or (Test-Path "$homeDir\Local")){throw 'occupied'}
& $csc /target:winexe /main:MenuPreview "/out:$exe" @opts @files
if($LASTEXITCODE){exit 1}
$pin=(Get-FileHash $exe).Hash.ToLowerInvariant()
$installCS="$out\Install.cs"
$setupText=[IO.File]::ReadAllText("$homeDir\Install.in.cs").Replace('@@GUI@@',$pin)
[IO.File]::WriteAllText($installCS,$setupText)
& $csc /target:winexe /main:InstallPlay "/out:$kit\Setup.exe" @opts @files $installCS "$homeDir\Find5.cs"
if($LASTEXITCODE){exit 1}
"GUI $pin"
"Setup $((Get-FileHash "$kit\Setup.exe").Hash)"




