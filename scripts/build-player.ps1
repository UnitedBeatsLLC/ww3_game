# build-player.ps1 - one-command headless Windows player build (no editor window)
#
# Usage (from repo root):
#   powershell -ExecutionPolicy Bypass -File scripts\build-player.ps1
#
# What it does:
#   1. Launches Unity 6000.6.7f1 in -batchmode (invisible, background)
#   2. Runs Assets/Editor/BuildScript.Build (dev build, Act 1 + Act 2 scenes)
#   3. Streams progress from the log; exits non-zero on build failure
# Output: builds\WW3_Act1.exe (gitignored)
#
# NOTE: keep this file ASCII-only. PowerShell 5.1 reads BOM-less scripts as
# ANSI/cp1252 where UTF-8 em-dash bytes contain a quote char (0x94) and
# break string parsing.

$ErrorActionPreference = 'Stop'

$Unity   = 'C:\Users\jakeg\Unity\Hub\Editor\6000.6.7f1\Editor\Unity.exe'
$Project = Join-Path $PSScriptRoot '..\unity-project'
$Builds  = Join-Path $PSScriptRoot '..\builds'
$Log     = Join-Path $Builds 'build.log'

if (-not (Test-Path $Unity)) { throw "Unity editor not found at $Unity (see DEPLOY.md)" }
New-Item -ItemType Directory -Force -Path $Builds | Out-Null

Write-Host "Building WW3_Act1 (headless, background) ..." -ForegroundColor Cyan
# -WindowStyle Hidden keeps the editor console off the desktop (user preference).
$p = Start-Process -FilePath $Unity -PassThru -WindowStyle Hidden -ArgumentList @(
    '-batchmode', '-quit',
    '-projectPath', (Resolve-Path $Project).Path,
    '-executeMethod', 'BuildScript.Build',
    '-logFile', $Log
)

# Poll the log tail while the build runs (IL2CPP on a dual-core can take a while).
while (-not $p.HasExited) {
    Start-Sleep -Seconds 15
    if (Test-Path $Log) {
        $tail = Get-Content $Log -Tail 2 -ErrorAction SilentlyContinue
        if ($tail) { Write-Host ("  ... " + $tail[-1]) -ForegroundColor DarkGray }
    }
}

if ($p.ExitCode -ne 0) {
    Write-Host ("BUILD FAILED (exit " + $p.ExitCode + ") - see " + $Log) -ForegroundColor Red
    exit $p.ExitCode
}

$exe = Join-Path $Builds 'WW3_Act1.exe'
if (-not (Test-Path $exe)) { Write-Host ("Build reported success but " + $exe + " missing") -ForegroundColor Red; exit 1 }
Write-Host ("BUILD OK -> " + $exe) -ForegroundColor Green
exit 0
