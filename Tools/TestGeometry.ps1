[CmdletBinding()]
param([string]$Blender = 'blender.exe')
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$logs = Join-Path $root 'Logs'
New-Item -Path $logs -ItemType Directory -Force | Out-Null
$sample = Join-Path $logs 'lod-sample.bin'
$oldSample = $env:SHINJUKU_LOD_SAMPLE
try {
    $env:SHINJUKU_LOD_SAMPLE = $sample
    & $Blender -b --factory-startup --python-exit-code 1 -P "$PSScriptRoot\audit_models.py"
    if ($LASTEXITCODE -ne 0) { throw 'FBX audit failed.' }
} finally {
    $env:SHINJUKU_LOD_SAMPLE = $oldSample
}
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$exe = Join-Path $logs 'CheckGeometry.exe'
& $compiler /nologo /optimize+ /langversion:5 /codepage:65001 "/out:$exe" "$root\Assets\Editor\ReduceGeometry.cs" "$PSScriptRoot\CheckGeometry.cs"
if ($LASTEXITCODE -ne 0) { throw 'Geometry checker compilation failed.' }
& $exe $sample | Tee-Object -FilePath "$logs\lod-report.csv" | Select-Object -Last 1
if ($LASTEXITCODE -ne 0) { throw 'LOD quality regression.' }
