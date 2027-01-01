$ErrorActionPreference = 'Stop'
$project = Split-Path -Parent $PSScriptRoot
$icon = Join-Path $project 'dist\pulse.ico'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$program = Join-Path $PSScriptRoot 'Soft\PulseSoft.exe'
if (-not (Test-Path -LiteralPath $icon)) {
    node (Join-Path $project 'build.mjs')
    if ($LASTEXITCODE -ne 0) { throw 'Icon generation failed.' }
}
[void][IO.Directory]::CreateDirectory((Split-Path -Parent $program))
$files = @('PulseClick.cs','Layer.cs','Fluid.cs') | ForEach-Object { Join-Path $PSScriptRoot $_ }
& $compiler /nologo /target:winexe /optimize+ /codepage:65001 '/define:SOFT,FLUID' /platform:x64 /reference:System.Drawing.dll /reference:System.Windows.Forms.dll "/win32icon:$icon" "/out:$program" @files
if ($LASTEXITCODE -ne 0) { throw 'Compile failed.' }
$test = Start-Process -FilePath $program -ArgumentList '--timing' -WindowStyle Hidden -Wait -PassThru
if ($test.ExitCode -ne 0) { throw "Timing test failed: $($test.ExitCode)" }
Write-Output "Built $program. Timing self-test passed."
