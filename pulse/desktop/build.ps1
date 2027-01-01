$ErrorActionPreference = 'Stop'
$studio = Split-Path -Parent $PSScriptRoot
$dist = Join-Path $studio 'dist'
$folder = Join-Path $dist 'Pulse'
$exe = Join-Path $folder 'Codex Pulse.exe'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$asset = Join-Path $dist 'pulse-arrow.png'
$icon = Join-Path $dist 'pulse.ico'
if (-not (Test-Path -LiteralPath $asset)) { throw 'Run node build.mjs first.' }
[void][System.IO.Directory]::CreateDirectory($folder)
& $compiler /nologo /target:winexe /optimize+ /codepage:65001 /platform:x64 /reference:System.Drawing.dll /reference:System.Windows.Forms.dll "/win32icon:$icon" "/resource:$asset,arrow.png" "/out:$exe" (Join-Path $PSScriptRoot 'Pulse.cs') (Join-Path $PSScriptRoot 'App.cs')
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
$readme = Get-Content -LiteralPath (Join-Path $PSScriptRoot '使用说明.txt') -Encoding utf8 -Raw
[System.IO.File]::WriteAllText((Join-Path $folder '使用说明.txt'), $readme, [Text.UTF8Encoding]::new($true))
$check = Start-Process -FilePath $exe -ArgumentList '--check' -WindowStyle Hidden -Wait -PassThru
if ($check.ExitCode -ne 0) { throw "Native self-test failed. Exit code $($check.ExitCode)" }
Write-Output "Native self-test passed. $exe"
$offline = @((Join-Path $folder '使用说明.txt'), (Join-Path $dist 'index.html'), (Join-Path $dist 'LICENSE.txt'))
Compress-Archive -LiteralPath $offline -DestinationPath (Join-Path $dist 'Codex-Pulse-Offline.zip') -Force
Compress-Archive -LiteralPath (@($exe) + $offline) -DestinationPath (Join-Path $dist 'Codex-Pulse-Windows-x64.zip') -Force
