param([string]$Bin = "$PSScriptRoot\..\out\v2.video-windows-x64-preview2\v2.exe")
$ErrorActionPreference = 'Stop'
$exe = (Resolve-Path -LiteralPath $Bin).Path
$base = Join-Path ([IO.Path]::GetTempPath()) ("v2-check-" + [Guid]::NewGuid().ToString("N"))
$project = Join-Path $base '中文 项目'
$null = New-Item -ItemType Directory -Path $project
$preview = $null
function Invoke-VideoVersion {
    & $exe @args
    if ($LASTEXITCODE) { throw "v2 $args failed" }
}
Push-Location -LiteralPath $project
try {
    Invoke-VideoVersion init
    $source = Join-Path $base '原始 素材.mp4'
    ffmpeg.exe -v error -f lavfi -i 'testsrc2=size=320x180:rate=25' -f lavfi -i 'sine=frequency=600' -t 2 -c:v libx264 -c:a aac $source
    if ($LASTEXITCODE) { throw 'sample failed' }
    Invoke-VideoVersion import -- $source
    $file = 'assets\imported\原始 素材.mp4'
    Invoke-VideoVersion save -m 原片 --prompt 保留原片 --change 导入 --render $file
    ffmpeg.exe -v error -ss 1 -i $file -c:v libx264 -c:a aac out/final.mp4
    if ($LASTEXITCODE) { throw 'cut failed' }
    Invoke-VideoVersion save -m 精剪 --prompt 去掉第一秒 --change 缩短片头
    $info = New-Object Diagnostics.ProcessStartInfo
    $info.FileName = $exe
    $info.WorkingDirectory = $project
    $info.Arguments = 'diff --no-open'
    $info.UseShellExecute = $false
    $info.CreateNoWindow = $true
    $info.RedirectStandardOutput = $true
    $preview = [Diagnostics.Process]::Start($info)
    $line = $preview.StandardOutput.ReadLineAsync()
    if (!$line.Wait(30000) -or $line.Result -notmatch 'http://127\.0\.0\.1:\d+/') { throw 'preview failed' }
    $url = $Matches[0]
    $views = (Invoke-RestMethod -Uri ($url+'api/versions') -TimeoutSec 30).versions
    if ($views.Count -ne 2 -or $views[0].duration -ne 2 -or $views[1].duration -ne 1) { throw 'video duration mismatch' }
    Invoke-WebRequest -UseBasicParsing -Uri ($url+'video/v1') -OutFile '../served.mp4' -TimeoutSec 30
    if ((Get-FileHash '../served.mp4').Hash -ne (Get-FileHash $source).Hash) { throw 'preview bytes differ' }
    Invoke-VideoVersion restore v1
    if ((Get-FileHash $file).Hash -ne (Get-FileHash $source).Hash -or (Test-Path out/final.mp4)) { throw 'restore mismatch' }
    Invoke-VideoVersion log
    'Packaged CLI video check passed.'
} finally {
    if ($preview) {
        if (!$preview.HasExited) { $preview.Kill(); $preview.WaitForExit() }
        $preview.Dispose()
    }
    Pop-Location
    $resolved = (Resolve-Path -LiteralPath $base).Path
    if ($resolved -eq $base -and (Split-Path $resolved -Leaf) -match '^v2-check-[a-f0-9]{32}$') {
        Remove-Item -LiteralPath $resolved -Recurse -Force
    }
}
