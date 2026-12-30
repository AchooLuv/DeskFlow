param(
  [string]$Iscc = (Join-Path $PSScriptRoot '.cache\inno-6\tools\ISCC.exe')
)

$ErrorActionPreference = 'Stop'
$isccPath = (Get-Command $Iscc -CommandType Application).Source
& (Join-Path $PSScriptRoot 'build-slim.ps1') -ForSetup

$app = Get-Item (Join-Path $PSScriptRoot 'build\VidFlow-installed.exe')
$versionInfo = $app.VersionInfo
$version = '{0}.{1}.{2}' -f $versionInfo.FileMajorPart, $versionInfo.FileMinorPart, $versionInfo.FileBuildPart
$script = Join-Path $PSScriptRoot 'installer\VidFlow.iss'
$output = Join-Path $PSScriptRoot 'build\release'
New-Item -ItemType Directory -Force -Path $output | Out-Null
$setupName = "VidFlow-v$version-Setup.exe"

# Stage the compiler and its output outside the repository for Inno's PE file copies.
$tempRoot = Get-Item ([IO.Path]::GetTempPath())
$staging = New-Item -ItemType Directory -Path (Join-Path $tempRoot.FullName ('vidflow-' + [IO.Path]::GetRandomFileName()))
try {
  $compiler = Join-Path $staging.FullName 'compiler'
  $stagedOutput = New-Item -ItemType Directory -Path (Join-Path $staging.FullName 'output')
  Copy-Item -LiteralPath (Split-Path -Parent $isccPath) -Destination $compiler -Recurse
  & (Join-Path $compiler (Split-Path -Leaf $isccPath)) "/O$($stagedOutput.FullName)" "/DAppVersion=$version" $script
  if ($LASTEXITCODE -ne 0) { throw "ISCC failed: $LASTEXITCODE" }
  Copy-Item -LiteralPath (Join-Path $stagedOutput.FullName $setupName) -Destination $output -Force
} finally {
  $staging = Get-Item -LiteralPath $staging.FullName
  if ($staging.Parent.FullName -eq $tempRoot.FullName) {
    Remove-Item -LiteralPath $staging.FullName -Recurse -Force
  }
}

$setup = Get-Item (Join-Path $output $setupName)
Write-Host ("{0}: {1:N2} MiB" -f $setup.Name, ($setup.Length / 1MB))
Get-FileHash -LiteralPath $setup.FullName -Algorithm SHA256
