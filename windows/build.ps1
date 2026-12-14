param([switch]$SkipWeb)
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
if (-not $SkipWeb) {
    npm.cmd --prefix web ci --ignore-scripts --no-audit --no-fund
    if ($LASTEXITCODE) { throw 'npm ci failed' }
    npm.cmd --prefix web run build
    if ($LASTEXITCODE) { throw 'web build failed' }
}
if (!(Test-Path cmd/v2/dist/index.html)) { throw 'Build the web page first.' }
if ((go env GOOS) -ne 'windows' -or (go env GOARCH) -ne 'amd64') { throw 'Use Windows x64 Go.' }
$dir = 'out/v2.video-windows-x64-preview2'
New-Item -ItemType Directory -Force $dir | Out-Null
go build -trimpath -buildvcs=false -ldflags '-s -w -X main.version=windows-0.1.0-preview.2' -o "$dir/v2.exe" ./cmd/v2
if ($LASTEXITCODE) { throw 'CLI build failed' }
$compiler = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $compiler /nologo /optimize+ /target:winexe /platform:x64 /out:out\v2.video-windows-x64-preview2\v2.video-Windows.exe windows\Studio.cs windows\Language.cs
if ($LASTEXITCODE) { throw 'Launcher build failed' }
Copy-Item LICENSE,windows/README.md -Destination $dir
$notice = "$dir/THIRD-PARTY.txt"
$modules = go list -deps -f '{{with .Module}}{{if not .Main}}{{.Dir}}{{end}}{{end}}' ./cmd/v2 | Sort-Object -Unique
if ($LASTEXITCODE) { throw 'Module list failed' }
$licenses = @("$(go env GOROOT)/LICENSE")
foreach ($module in $modules) {
    if (!$module) { continue }
    $files = Get-ChildItem -LiteralPath $module -File | Where-Object Name -Match '^(LICENSE|COPYING|NOTICE)(\.txt)?$'
    if (!$files) { throw "Missing license under $module" }
    $licenses += $files.FullName
}
foreach ($pkg in 'react','react-dom','scheduler') { $licenses += "web/node_modules/$pkg/LICENSE" }
$licenses | ForEach-Object {
    $label = Split-Path (Split-Path $_ -Parent) -Leaf
    "===== $label ====="
    Get-Content -LiteralPath $_ -Raw -Encoding UTF8
} | Set-Content $notice -Encoding UTF8
# Explicit file list keeps optional local FFmpeg binaries out of distributions.
$files = 'v2.exe','v2.video-Windows.exe','LICENSE','README.md','THIRD-PARTY.txt' | ForEach-Object { Join-Path $dir $_ }
Compress-Archive -LiteralPath $files -DestinationPath "$dir.zip" -Force
(Get-FileHash "$dir.zip").Hash.ToLowerInvariant() + '  v2.video-windows-x64-preview2.zip' | Set-Content "$dir.zip.sha256" -Encoding ASCII
Write-Output "$dir.zip"
