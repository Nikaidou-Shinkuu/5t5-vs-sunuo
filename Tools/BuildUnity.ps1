[CmdletBinding()]
param(
    [string]$Unity = $env:UNITY_EDITOR,
    [string]$Out,
    [switch]$SkipTests,
    [switch]$Capture
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$version = ((Get-Content -LiteralPath "$root\ProjectSettings\ProjectVersion.txt" -TotalCount 1) -split '\s+')[-1]
if (!$Unity) {
    $candidates = @(
        "$env:ProgramFiles\Unity\Hub\Editor\$version\Editor\Unity.exe",
        "$env:ProgramFiles\Unity\Editor\Unity.exe"
    )
    if ($env:ProgramFiles) {
        $candidates += @(Get-ChildItem -Path "$env:ProgramFiles\Unity\Hub\Editor\2022.3.*\Editor\Unity.exe" -File -ErrorAction SilentlyContinue |
            Sort-Object LastWriteTime -Descending | Select-Object -ExpandProperty FullName)
    }
    $Unity = $candidates | Where-Object { Test-Path -LiteralPath $_ -PathType Leaf } | Select-Object -First 1
}
if (!$Unity -or !(Test-Path -LiteralPath $Unity -PathType Leaf)) {
    throw "Unity $version editor not found. Set UNITY_EDITOR or provide -Unity with the path to an activated Unity.exe."
}
if (!$Out) { $Out = Join-Path $root 'Builds\Windows' }
$Out = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Out).TrimEnd('\')
$logDir = Join-Path $root 'Logs'
New-Item -ItemType Directory -Path $logDir -Force | Out-Null
if (!$SkipTests) { & "$PSScriptRoot\Test.ps1" }
$log = Join-Path $logDir ("unity-build-" + [DateTime]::Now.ToString('yyyyMMdd-HHmmss') + ".log")
$cli = @('-batchmode','-quit','-nographics','-buildTarget','Win64','-projectPath',('"' + $root + '"'),
         '-executeMethod','Shinjuku.Editor.ShinjukuBuildTool.BuildWindowsCLI',
         '-shinjukuOutput',('"' + $Out + '"'),'-logFile',('"' + $log + '"'))
Write-Output "Build log $log"
$process = Start-Process -FilePath $Unity -ArgumentList $cli -WorkingDirectory $root -WindowStyle Hidden -PassThru
# Cache the handle before polling. PowerShell 5.1 can otherwise lose the exit code.
[void]$process.Handle
while (!$process.HasExited) { Start-Sleep -Milliseconds 500 }
if ($process.ExitCode -ne 0 -or !(Test-Path -LiteralPath $log) -or
    !(Select-String -LiteralPath $log -Pattern '\[ShinjukuBuildTool\] Build finished: Succeeded' -Quiet)) {
    if (Test-Path -LiteralPath $log) { Get-Content -LiteralPath $log -Tail 45 }
    throw "Unity build failed ($($process.ExitCode)). See $log"
}
$name = -join (0x65b0,0x5bbf,0x51b3,0x6218 | ForEach-Object { [char]$_ })
$exe = Join-Path $Out ($name + '.exe')
if (!(Test-Path -LiteralPath $exe) -or !(Test-Path -LiteralPath (Join-Path $Out 'UnityPlayer.dll'))) {
    throw "Missing Windows output in $Out"
}
Write-Output "Built $exe"
if ($Capture) { & "$PSScriptRoot\TestUnityPlayer.ps1" -Player $exe }
