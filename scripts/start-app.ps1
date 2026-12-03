<#
.SYNOPSIS
    Startar WebPortal mot en SQL Server i Docker (för Playwright-stegen).

.DESCRIPTION
    1. Startar (eller återanvänder) containern "einherjar-sql" på localhost,14333.
    2. Väntar tills SQL Server tar emot anslutningar.
    3. Kör WebPortal på http://localhost:5154 med anslutningssträngen till containern.
       Appen skapar databasen och lägger in 5 påhittade krigare (Bogus) vid start.

    Stoppa appen med Ctrl+C. Ta bort databasen med:  docker rm -f einherjar-sql

    Lösenordet nedan är ENDAST för en lokal, tillfällig demo-container.
#>
param(
    [int]$SqlPort = 14333,
    [string]$Image = 'mcr.microsoft.com/mssql/server:2022-CU14-ubuntu-22.04'
)

$ErrorActionPreference = 'Stop'
$name = 'einherjar-sql'
$saPassword = 'Einherjar!Demo2026'

$state = docker ps -a --filter "name=^$name$" --format '{{.State}}'
if (-not $state) {
    Write-Host "Startar ny SQL Server-container ($Image) på port $SqlPort ..."
    docker run -d --name $name -e ACCEPT_EULA=Y -e "MSSQL_SA_PASSWORD=$saPassword" -p "${SqlPort}:1433" $Image | Out-Null
} elseif ($state -ne 'running') {
    Write-Host "Startar befintlig container $name ..."
    docker start $name | Out-Null
} else {
    Write-Host "Container $name kör redan."
}

Write-Host 'Väntar på att SQL Server ska bli redo ...'
$deadline = (Get-Date).AddMinutes(2)
while ((docker logs $name 2>&1 | Select-String 'SQL Server is now ready for client connections' -Quiet) -ne $true) {
    if ((Get-Date) -gt $deadline) { throw 'SQL Server blev inte redo inom 2 minuter. Se: docker logs einherjar-sql' }
    Start-Sleep -Seconds 2
}
Start-Sleep -Seconds 3   # loggraden kommer strax före första inloggningen går igenom

$env:ConnectionStrings__WarriorDb = "Server=localhost,$SqlPort;Database=WarriorsDb;User Id=sa;Password=$saPassword;TrustServerCertificate=True"

$env:ASPNETCORE_ENVIRONMENT = 'Development'

# Bygg till en EGEN mapp (.run\WebPortal). Annars låser den körande appen
# WebPortal\bin och "dotnet build"/"dotnet test" av integrationstesterna
# misslyckas med "file is locked by WebPortal" medan appen är igång.
$repoRoot = Split-Path -Parent $PSScriptRoot
$projectDir = Join-Path $repoRoot 'WebPortal'
$runDir = Join-Path $repoRoot '.run\WebPortal'
Write-Host "Bygger WebPortal till $runDir ..."
dotnet build $projectDir -o $runDir -v q -nologo
if ($LASTEXITCODE -ne 0) { throw 'Bygget misslyckades.' }

Write-Host 'Startar WebPortal på http://localhost:5154  (Ctrl+C för att stoppa)'
Push-Location $projectDir   # content root = projektmappen (appsettings.json, wwwroot)
try {
    dotnet (Join-Path $runDir 'WebPortal.dll') --urls http://localhost:5154
} finally {
    Pop-Location
}
