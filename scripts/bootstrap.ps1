# bootstrap.ps1 — one-command green for WW3: Escape from North Korea
#
# Idempotent developer-environment bootstrap for a Windows 10 low-spec laptop.
# Runs without admin elevation (everything is installed per-user).
#
# Usage (from repo root):
#   powershell -ExecutionPolicy Bypass -File scripts\bootstrap.ps1
#
# Does, in order:
#   1. Ensure a .NET 10 SDK is available (installs per-user to ~/.dotnet if missing)
#   2. Initialize all MCP submodules (recursive, shallow)
#   3. Build the Godot G1 MCP TypeScript bridge
#   4. Run the universal health runner (scripts/run_checks.py)

$ErrorActionPreference = 'Stop'

$RepoRoot = Split-Path -Parent $PSScriptRoot
$DotnetDir = Join-Path $env:USERPROFILE '.dotnet'

function Write-Step([string]$Message) {
    Write-Host "`n=== $Message ===" -ForegroundColor Cyan
}

# ---------------------------------------------------------------------------
# 1. .NET 10 SDK (per-user)
# ---------------------------------------------------------------------------
Write-Step "1/4 Ensuring .NET 10 SDK"
$dotnetOk = $false
try {
    $v = & dotnet --version 2>$null
    if ($LASTEXITCODE -eq 0 -and $v) { $dotnetOk = $true }
} catch { $dotnetOk = $false }

# A dotnet.exe on PATH may exist without any SDK installed (runtime-only).
if ($dotnetOk) {
    $sdks = (& dotnet --list-sdks 2>$null)
    if (-not ($sdks -match '^\s*10\.')) { $dotnetOk = $false }
}

if (-not $dotnetOk) {
    Write-Host "No usable .NET 10 SDK found. Installing per-user to $DotnetDir ..."
    $installer = Join-Path $env:TEMP 'dotnet-install.ps1'
    Invoke-WebRequest -Uri 'https://dot.net/v1/dotnet-install.ps1' -OutFile $installer -UseBasicParsing
    & powershell -NoProfile -ExecutionPolicy Bypass -File $installer -Channel 10.0 -Quality GA -InstallDir $DotnetDir
    if ($LASTEXITCODE -ne 0) { throw 'dotnet-install.ps1 failed' }

    # Persist on user PATH + DOTNET_ROOT (new shells pick this up).
    $userPath = [Environment]::GetEnvironmentVariable('Path', 'User')
    if (($userPath -split ';') -notcontains $DotnetDir) {
        [Environment]::SetEnvironmentVariable('Path', "$userPath;$DotnetDir", 'User')
    }
    [Environment]::SetEnvironmentVariable('DOTNET_ROOT', $DotnetDir, 'User')

    # Make it available to the rest of this process.
    $env:DOTNET_ROOT = $DotnetDir
    $env:Path = "$DotnetDir;$env:Path"
} else {
    Write-Host "dotnet $v already available."
}

Write-Host "dotnet --version => $(& dotnet --version)"

# ---------------------------------------------------------------------------
# 2. Git submodules
# ---------------------------------------------------------------------------
Write-Step "2/4 Initializing MCP submodules"
Push-Location $RepoRoot
git submodule update --init --recursive --depth 1
if ($LASTEXITCODE -ne 0) { throw 'git submodule update failed' }
Pop-Location

# ---------------------------------------------------------------------------
# 3. Godot G1 MCP bridge build
# ---------------------------------------------------------------------------
Write-Step "3/4 Building Godot G1 MCP bridge"
$GodotMcp = Join-Path $RepoRoot 'mcp-servers\godot\Coding-Solo.godot-mcp'
if (Test-Path (Join-Path $GodotMcp 'build\index.js')) {
    Write-Host "Godot MCP bridge already built; skipping."
} else {
    Push-Location $GodotMcp
    npm install
    if ($LASTEXITCODE -ne 0) { throw 'npm install failed' }
    npm run build
    if ($LASTEXITCODE -ne 0) { throw 'npm run build failed' }
    # npm install mutates package-lock.json; keep the submodule clean.
    git checkout -- package-lock.json
    Pop-Location
}

# ---------------------------------------------------------------------------
# 4. Health runner
# ---------------------------------------------------------------------------
Write-Step "4/4 Running universal health checks"
Push-Location $RepoRoot
python scripts\run_checks.py
$exit = $LASTEXITCODE
Pop-Location

if ($exit -eq 0) {
    Write-Host "`nBOOTSTRAP COMPLETE: all checks green." -ForegroundColor Green
} else {
    Write-Host "`nBOOTSTRAP COMPLETE: health checks reported failures (exit $exit)." -ForegroundColor Yellow
}
exit $exit
