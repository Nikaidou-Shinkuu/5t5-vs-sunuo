[CmdletBinding()]
param(
    [string]$Player,
    [string]$Directory,
    [ValidateSet('all','controls','gallery','layout','run','runwait','runeasy','runeasywait','models','reel')]
    [string]$Check = 'all',
    [int]$Timeout = 300
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
if (!$Player) { $Player = Join-Path $root 'Builds\Desktop\Nightfall.exe' }
$exe = (Resolve-Path -LiteralPath $Player).Path
if (!(Test-Path -LiteralPath (Join-Path (Split-Path $exe -Parent) 'raylib.dll'))) {
    throw 'Keep raylib.dll next to Nightfall.exe.'
}
if (!$Directory) { $Directory = Join-Path $root 'Logs' }
$Directory = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Directory)
$dir = Join-Path $Directory ('desktop-' + $Check + '-' + [DateTime]::Now.ToString('yyyyMMdd-HHmmss-fff'))
New-Item -Path $dir -ItemType Directory -Force | Out-Null
$argsList = @('--qa',('"' + $dir + '"'),$Check)
$p = Start-Process -FilePath $exe -ArgumentList $argsList -WorkingDirectory (Split-Path $exe -Parent) -WindowStyle Hidden -PassThru -RedirectStandardOutput "$dir\raylib.log" -RedirectStandardError "$dir\stderr.log"
# Cache the handle before polling. PowerShell 5.1 can otherwise lose the exit code.
[void]$p.Handle
try {
    $deadline = [DateTime]::UtcNow.AddSeconds($Timeout)
    while (!$p.HasExited -and [DateTime]::UtcNow -lt $deadline) { Start-Sleep -Milliseconds 250 }
    if (!$p.HasExited) { throw "Player check timed out. See $dir" }
    $p.WaitForExit()
    $log = Get-Content -LiteralPath "$dir\player.log" -Raw -Encoding UTF8
    $log -split '\r?\n' | Where-Object { $_ -match 'Sound ready|PASS|Drawn |Run run|Recorded |EXIT OK' }
    if ($p.ExitCode -ne 0 -or $log -notmatch 'EXIT OK' -or $log -match 'Exception') {
        throw "Desktop player failed. See $dir"
    }
    if (Select-String -LiteralPath "$dir\raylib.log" -Pattern '\b(ERROR|FATAL):' -Quiet) {
        throw "Graphics or audio error. See $dir"
    }
    $expected = switch ($Check) {
        'all' { @('title','firstperson','pause','defeat','trial','pillar','chapters','guide','settings','bindings','gallery00','gallery13') + @(1..12 | ForEach-Object { "round" + $_.ToString('00') }) }
        'layout' { @('title-800','guide-1024','arena-1920','title-1680') }
        'controls' { @('firstperson') }
        'gallery' { @(0..16 | ForEach-Object { 'gallery'+$_.ToString('00') }) }
        'models' { if (!(Test-Path -LiteralPath "$dir\costumes.bin")) { throw 'Build with -Validation to export the original models.' } }
        'reel' { if ($log -notmatch 'Recorded 910 frames') { throw 'A validation build is required for capture.' } }
        default { if ($log -notmatch 'PASS full client') { throw 'A validation build is required for campaign runs.' }; @("end-$Check") }
    }
    if ($Check -in @('all','controls') -and $log -notmatch 'PASS keyboard/mouse') { throw 'Missing input checks' }
    if ($Check -eq 'all' -and $log -notmatch 'PASS menus') { throw 'Missing chapter checks' }
    Add-Type -AssemblyName System.Drawing
    foreach ($name in $expected) {
        $path=Join-Path $dir ($name+'.png')
        if (!(Test-Path -LiteralPath $path)) { throw "Missing $path" }
        $image=[Drawing.Bitmap]::FromFile($path)
        try {
            if ($name -notmatch '-\d+$' -and ($image.Width -ne 1280 -or $image.Height -ne 720)) { throw "Wrong size $path" }
            $samples=@{}
            for ($x=14;$x -lt $image.Width;$x+=43) {
                for ($y=15;$y -lt $image.Height;$y+=29) { $samples[$image.GetPixel($x,$y).ToArgb()]=1 }
            }
            if ($samples.Count -lt 20) { throw "Blank or corrupted frame $path" }
        } finally { $image.Dispose() }
    }
    Write-Output "PASS $Check   $dir"
} finally {
    if (!$p.HasExited) { $p.Kill(); $p.WaitForExit(5000) | Out-Null }
    $p.Dispose()
}
