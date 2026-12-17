<#
.SYNOPSIS
    Run Pickles from anywhere in the repo.
.EXAMPLE
    ./scripts/run.ps1 tour
.EXAMPLE
    ./scripts/run.ps1 say "hello from PowerShell"
.EXAMPLE
    ./scripts/run.ps1 --name Waffles --age 5 bark
#>
$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
dotnet run --project (Join-Path $repoRoot 'src/PicklesLab') -- @args
exit $LASTEXITCODE
