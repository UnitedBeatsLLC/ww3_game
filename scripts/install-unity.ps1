# install-unity.ps1 — install Unity Hub + Unity 6000 editor for this project
#
# The editor install writes to C:\Program Files and therefore requires an
# elevated PowerShell. Unity Hub itself is an MSIX and installs per-user.
#
# Usage (from repo root, in an ADMIN PowerShell):
#   powershell -ExecutionPolicy Bypass -File scripts\install-unity.ps1
#
# What it does:
#   1. Verifies elevation + free disk space (>= 12 GB recommended)
#   2. Installs Unity Hub via winget (per-user MSIX)
#   3. Installs the Unity 6000.6.x editor via winget (machine-wide, needs admin)
#   4. Prints the next steps (open unity-project/, activate URP)

$ErrorActionPreference = 'Stop'

function Is-Admin {
    $id = [Security.Principal.WindowsIdentity]::GetCurrent()
    $p  = New-Object Security.Principal.WindowsPrincipal($id)
    return $p.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

function Get-FreeGB([string]$Path) {
    $drive = (Get-Item $Path).PSDrive
    return [math]::Round($drive.Free / 1GB, 1)
}

Write-Host "`n=== WW3: Unity installer ===" -ForegroundColor Cyan

# 1. Elevation check (editor needs it; Hub alone does not)
if (-not (Is-Admin)) {
    Write-Warning "Not elevated. Unity Hub can still install per-user, but the Unity editor requires an ADMIN PowerShell."
    Write-Warning "Re-run this script from an elevated PowerShell to install the editor too."
}

# 2. Disk check
$free = Get-FreeGB $env:SystemDrive
Write-Host "Free disk on $env:SystemDrive`: ${free} GB"
if ($free -lt 12) {
    Write-Warning "Less than 12 GB free. Unity 6000 editor needs ~10 GB installed (+ ~5 GB transient download)."
    Write-Warning "Free disk before continuing, or install only Unity Hub now and add the editor later."
}

# 3. Unity Hub (per-user MSIX — works without admin)
Write-Host "`n[1/2] Installing Unity Hub ..."
winget install Unity.UnityHub --silent --accept-package-agreements --accept-source-agreements --disable-interactivity
if ($LASTEXITCODE -ne 0) {
    Write-Warning "Unity Hub install reported exit $LASTEXITCODE (it may already be installed)."
}

# 4. Unity 6000 editor (machine-wide — needs admin)
Write-Host "`n[2/2] Installing Unity 6000.6.x editor ..."
if (-not (Is-Admin)) {
    Write-Warning "Skipping editor install: requires elevation. Run in an admin PowerShell."
} else {
    winget install Unity.Unity.6000 --silent --accept-package-agreements --accept-source-agreements --disable-interactivity
    if ($LASTEXITCODE -ne 0) {
        throw "Unity editor install failed with exit $LASTEXITCODE"
    }
}

Write-Host "`nUnity install complete." -ForegroundColor Green
Write-Host "Next steps:"
Write-Host "  1. Open Unity Hub -> Add project from disk -> select the unity-project\ folder"
Write-Host "  2. Open Assets\Act1_Starter.unity and press Play"
Write-Host "  3. Activate URP + Very Low per unity-project\URP_SETUP.md"
