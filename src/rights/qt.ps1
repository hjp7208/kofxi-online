param([string]$Deps,[string]$Runtime)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$spec=@{
  Qt6Core='corelib/kernel/qcoreapplication';Qt6Gui='gui/kernel/qguiapplication'
  Qt6Widgets='widgets/kernel/qapplication';Qt6Network='network/access/qnetworkaccessmanager'
  Qt6Svg='svg/qsvgrenderer';qtuiotouchplugin='plugins/generic/tuiotouch/main'
  qsvgicon='plugins/iconengines/svgiconengine/main'
  qnetworklistmanager='plugins/networkinformation/networklistmanager/qnetworklistmanagernetworkinformationbackend'
  qwindows='plugins/platforms/windows/main';qmodernwindowsstyle='plugins/styles/modernwindows/main'
  qcertonlybackend='plugins/tls/certonly/qtlsbackend_cert';qschannelbackend='plugins/tls/schannel/qtls_schannel'
}
foreach($f in 'gif','ico','jpeg','svg','icns','tga','tiff','wbmp','webp'){$spec["q$f"]="plugins/imageformats/$f/main"}
$files=@(Get-ChildItem -LiteralPath $Runtime -File -Filter 'Qt6*.dll')+@(Get-ChildItem -LiteralPath "$Runtime\QtPlugins" -Recurse -File -Filter '*.dll')
if($files.Count -ne 21 -or (Compare-Object ($files.BaseName|Sort-Object) ($spec.Keys|Sort-Object))){throw 'Qt set'}
$rows=foreach($module in 'qtbase','qtsvg','qtimageformats'){
 $name="$module-everywhere-src-6.9.0"
 $zip=[IO.Compression.ZipFile]::OpenRead((Get-Item "$Deps\archives\$name.zip").FullName)
 try{
 foreach($file in $files){
   $key=$file.BaseName
   $entry=$zip.GetEntry("$name/src/$($spec[$key]).cpp")
   if(!$entry){continue}
   $reader=[IO.StreamReader]::new($entry.Open())
   try{$head=$reader.ReadToEnd()}finally{$reader.Dispose()}
   if($head -notmatch 'SPDX-License-Identifier: ([^\r\n]+)'){throw $key}
   $spdx=$Matches[1]
   if($spdx -notmatch '\bGPL-3\.0-only\b'){throw $spdx}
   $recipe=@{qtbase='11';qtsvg='12';qtimageformats='13'}[$module]
   "$($file.Name)"+[char]9+((Get-FileHash $file.FullName).Hash)+[char]9+"dep-$recipe.cmd"+[char]9+$entry.FullName+[char]9+$spdx
 }
 }finally{$zip.Dispose()}
}
if($rows.Count -ne 21 -or ($rows|ForEach-Object {$_.Split([char]9)[0]}|Sort-Object -Unique).Count -ne 21){throw 'correspondence'}
"File"+[char]9+"SHA256"+[char]9+"Recipe"+[char]9+"RepresentativeUnit"+[char]9+"SPDX"
$rows|Sort-Object
