param([switch]$ForSetup)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
Set-Location $root
$build = Join-Path $root 'build'
$stage = Join-Path $build 'runtime-stage-slim'
$runtimeZip = Join-Path $build 'runtime-slim.zip'
$csc = Join-Path $root '.cache\roslyn\tools\csc.exe'
$vlcSource = Join-Path $root '.cache\vlc\vlc-3.0.21'
$dwebp = Join-Path $root 'assets\tools\dwebp.exe'
$manifest = Join-Path $root 'assets\runtime-plugins-slim.txt'
$framework = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'

foreach ($required in @($csc, (Join-Path $vlcSource 'libvlc.dll'), $dwebp, (Join-Path $root 'assets\app.ico'), $manifest)) {
  if (!(Test-Path $required)) { throw "Missing build dependency: $required" }
}

New-Item -ItemType Directory -Force $build | Out-Null
if (Test-Path -LiteralPath $stage) {
  $stageDir = Get-Item -LiteralPath $stage
  if ($stageDir.FullName -ne $stage -or $stageDir.Attributes -band [IO.FileAttributes]::ReparsePoint) {
    throw "Unexpected staging directory: $($stageDir.FullName)"
  }
  Remove-Item -LiteralPath $stageDir.FullName -Recurse -Force
}
New-Item -ItemType Directory -Force (Join-Path $stage 'vlc'), (Join-Path $stage 'tools') | Out-Null

Write-Host 'Staging slim VLC runtime...'
Copy-Item (Join-Path $vlcSource 'libvlc.dll') (Join-Path $stage 'vlc\libvlc.dll')
Copy-Item (Join-Path $vlcSource 'libvlccore.dll') (Join-Path $stage 'vlc\libvlccore.dll')
Copy-Item (Join-Path $vlcSource 'COPYING.txt') (Join-Path $stage 'vlc\COPYING.txt')

$pluginSource = Join-Path $vlcSource 'plugins'
$pluginCount = 0
foreach ($line in (Get-Content $manifest)) {
  $entry = $line.Trim()
  if ($entry.Length -eq 0 -or $entry.StartsWith('#')) { continue }
  $sourcePattern = Join-Path $pluginSource $entry
  $matches = @(Get-ChildItem -Path $sourcePattern -File -ErrorAction SilentlyContinue)
  if ($matches.Count -eq 0) { throw "Missing VLC plugin: $entry" }
  foreach ($file in $matches) {
    $relative = $file.FullName.Substring($pluginSource.Length).TrimStart('\')
    $destination = Join-Path (Join-Path $stage 'vlc\plugins') $relative
    New-Item -ItemType Directory -Force (Split-Path $destination) | Out-Null
    Copy-Item $file.FullName $destination -Force
    $pluginCount++
  }
}
Copy-Item $dwebp (Join-Path $stage 'tools\dwebp.exe')
$stageBytes = (Get-ChildItem $stage -Recurse -File | Measure-Object Length -Sum).Sum
Write-Host ("Slim runtime: {0:N1} MB, {1} plugin files" -f ($stageBytes / 1MB), $pluginCount)

$runtimeOptions = @('/define:SLIM_RUNTIME')
$exeName = 'VidFlow-slim.exe'
if ($ForSetup) {
  $runtimeOptions = @('/define:INSTALLED_RUNTIME')
  $exeName = 'VidFlow-installed.exe'
} else {
  Write-Host 'Creating slim embedded runtime zip...'
  if (Test-Path $runtimeZip) { Remove-Item $runtimeZip -Force }
  Add-Type -AssemblyName System.IO.Compression.FileSystem
  [IO.Compression.ZipFile]::CreateFromDirectory($stage, $runtimeZip, [IO.Compression.CompressionLevel]::Optimal, $false)
  Write-Host ("Runtime zip: {0:N1} MiB" -f ((Get-Item $runtimeZip).Length / 1MB))
  $runtimeOptions += "/resource:$runtimeZip,VidFlow.Payload.runtime.zip"
}

$refs = @(
  'System.dll',
  'System.Core.dll',
  'System.Windows.Forms.dll',
  'System.Drawing.dll',
  'System.Web.Extensions.dll',
  'System.IO.Compression.dll',
  'System.IO.Compression.FileSystem.dll'
) | ForEach-Object { '/r:' + (Join-Path $framework $_) }
$sources = Get-ChildItem (Join-Path $root 'src\*.cs') | ForEach-Object { $_.FullName }

Write-Host "Compiling $exeName..."
$exe = Join-Path $build $exeName
& $csc /nologo /target:winexe /platform:x64 /optimize+ /langversion:7.3 /codepage:65001 `
  "/out:$exe" /win32manifest:src\app.manifest /win32icon:assets\app.ico `
  /resource:assets\app.ico,VidFlow.AppIcon.ico `
  /resource:LICENSE,VidFlow.LICENSE.txt `
  /resource:THIRD-PARTY-NOTICES.txt,VidFlow.THIRD-PARTY-NOTICES.txt `
  @runtimeOptions @refs @sources
if ($LASTEXITCODE -ne 0) { throw "csc failed: $LASTEXITCODE" }

Write-Host ("{0}: {1:N2} MiB" -f $exeName, ((Get-Item $exe).Length / 1MB))
