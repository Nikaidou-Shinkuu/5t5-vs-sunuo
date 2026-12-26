[CmdletBinding()]
param([int]$Repeat = 1)
$ErrorActionPreference = 'Stop'
if ($Repeat -lt 1) { throw 'Repeat must be positive.' }
$root = Split-Path $PSScriptRoot -Parent
$outDir = Join-Path $root 'Builds\Tests'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $compiler)) { throw 'The Windows .NET Framework 4.x compiler is required.' }
New-Item -ItemType Directory -Path $outDir -Force | Out-Null
$core = @('GameConfig', 'ShinjukuEngine', 'ShinjukuSession') | ForEach-Object { Join-Path $root "Assets\Scripts\Core\$_.cs" }
$tests = @(Get-ChildItem -LiteralPath (Join-Path $root 'Tests') -Filter '*Test.cs' -File | Sort-Object Name)
if (!$tests.Count) { throw 'No test sources found.' }
foreach ($test in $tests) {
    $exe = Join-Path $outDir ($test.BaseName+'.exe')
    & $compiler /nologo /optimize+ /langversion:5 /codepage:65001 "/out:$exe" @core $test.FullName
    if ($LASTEXITCODE -ne 0) { throw "Compile failed for $($test.Name)" }
    for ($i = 1; $i -le $Repeat; $i++) {
        & $exe
        if ($LASTEXITCODE -ne 0) { throw "$($test.Name) failed on run $i" }
    }
}
Write-Output "PASS $($tests.Count) suites x $Repeat, compiled from source."
