<#
.SYNOPSIS
    Builds every file in broken/ in its own scratch project and shows the real compiler error,
    next to the error the file says to expect. Nothing in your repo gets modified.
.EXAMPLE
    ./scripts/show-errors.ps1
#>
$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$scratch = Join-Path ([System.IO.Path]::GetTempPath()) ("pickles-" + [guid]::NewGuid())
$lab = Join-Path $scratch 'lab'

try {
    dotnet new console -o $lab --force | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "Couldn't create a scratch console project. Is the .NET SDK installed?" }

    $pass = 0
    $files = Get-ChildItem (Join-Path $repoRoot 'broken') -Filter '*.cs' | Sort-Object Name
    foreach ($file in $files) {
        $expected = (Select-String -Path $file.FullName -Pattern 'error CS\d+' | Select-Object -First 1).Matches[0].Value
        Copy-Item $file.FullName (Join-Path $lab 'Program.cs') -Force

        $buildOutput = dotnet build $lab -nologo 2>&1 | Out-String
        $actual = [regex]::Matches($buildOutput, 'error CS\d+: [^\[]+') |
            ForEach-Object { $_.Value.Trim() } |
            Sort-Object -Unique |
            Select-Object -First 1

        Write-Host "== $($file.Name)"
        Write-Host "   expected: $expected"
        Write-Host "   compiler: $(if ($actual) { $actual } else { '(no error, which is a surprise)' })"
        if ($actual -and $actual.StartsWith($expected)) {
            Write-Host '   match ✅'
            $pass++
        }
        else {
            Write-Host '   no match ❌'
        }
    }

    Write-Host ''
    Write-Host "$pass of $($files.Count) broken examples failed exactly the way they promised to."
    if ($pass -ne $files.Count) { exit 1 }
}
finally {
    Remove-Item $scratch -Recurse -Force -ErrorAction SilentlyContinue
}
