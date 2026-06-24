param(
    [Parameter(Mandatory = $true)]
    [ValidatePattern('^[a-z0-9-]+$')]
    [string]$TripId
)

$projectRoot = Split-Path -Parent $PSScriptRoot
$templatePath = Join-Path $projectRoot 'Trips\_template'
$destinationPath = Join-Path $projectRoot "Trips\$TripId"

if (Test-Path -LiteralPath $destinationPath) {
    throw "Ya existe un viaje con el identificador '$TripId'."
}

Copy-Item -LiteralPath $templatePath -Destination $destinationPath -Recurse
Write-Output "Viaje creado en $destinationPath"
Write-Output "Edita trip-settings.json, travel-guide.json y activity-guides.json."
