param(
    [Parameter(Mandatory = $true)]
    [string]$Source
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path -LiteralPath $Source -PathType Container)) {
    throw "Source icon directory does not exist."
}

$destination = Join-Path `
    $env:LOCALAPPDATA `
    "AURA\IconPacks\macOS"

New-Item -ItemType Directory `
    -Force $destination | Out-Null

$icons = Get-ChildItem `
    -LiteralPath $Source `
    -File |
    Where-Object {
        $_.Extension -in ".png", ".ico" -and
        $_.Length -le 16MB
    }

$count = 0

foreach ($icon in $icons) {

    Copy-Item `
        -LiteralPath $icon.FullName `
        -Destination $destination `
        -Force

    Write-Host "Imported: $($icon.Name)"

    $count++
}

Write-Host ""
Write-Host "Imported icons: $count"
Write-Host "Destination: $destination"
Write-Host "Restart AURA to apply the icons."
