<#
.SYNOPSIS
    Builds, tests and packs Common.Logging.

.DESCRIPTION
    Restores, builds the solution, runs the unit tests and creates NuGet packages in
    artifacts\packages. Requires the .NET SDK pinned in global.json. net481 tests only
    run on Windows.

.EXAMPLE
    .\build.ps1
    .\build.ps1 -Configuration Debug -SkipPack
#>
[CmdletBinding()]
param(
    [ValidateSet('Release', 'Debug')]
    [string]$Configuration = 'Release',
    [switch]$SkipTests,
    [switch]$SkipPack
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$solution = Join-Path $root 'Common.Logging.sln'
$artifacts = Join-Path $root 'artifacts'

function Invoke-Step([string]$Name, [scriptblock]$Command) {
    Write-Host "==> $Name" -ForegroundColor Cyan
    & $Command
    if ($LASTEXITCODE -ne 0) {
        throw "$Name failed with exit code $LASTEXITCODE"
    }
}

if (-not (Test-Path (Join-Path $root 'common.net.snk'))) {
    Write-Warning 'common.net.snk not found; assemblies will not be strong-named.'
}

Invoke-Step 'Restore' { dotnet restore $solution --nologo }
Invoke-Step 'Build' { dotnet build $solution -c $Configuration --no-restore --nologo }

if (-not $SkipTests) {
    Invoke-Step 'Test' {
        dotnet test $solution -c $Configuration --no-build --nologo `
            --results-directory (Join-Path $artifacts 'test-results') --logger trx
    }
}

if (-not $SkipPack) {
    Invoke-Step 'Pack' { dotnet pack $solution -c $Configuration --no-build --nologo }
    Write-Host "Packages written to $(Join-Path $artifacts 'packages')" -ForegroundColor Green
}
