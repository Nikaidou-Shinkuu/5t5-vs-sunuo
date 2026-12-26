[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Player,
    [int[]]$Rounds = @(0, 1, 3, 6, 11, 12),
    [int]$Timeout = 180
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$Player = (Resolve-Path -LiteralPath $Player).Path
$root = Split-Path $PSScriptRoot -Parent
$dir = Join-Path $root ("Logs\Capture-" + [DateTime]::Now.ToString('yyyyMMdd-HHmmss-fff'))
New-Item -Path $dir -ItemType Directory -Force | Out-Null
foreach ($n in $Rounds) {
    if ($n -lt 0 -or $n -gt 12) { throw 'Chapter numbers are 0 (title) through 12.' }
    $shot = Join-Path $dir "round-$n.png"
    $log = Join-Path $dir "round-$n.log"
    $action = if ($n -eq 0) { '-captureTitle' } else { "-testR$($n)Capture" }
    $cli = @('-force-d3d11','-screen-fullscreen','0','-screen-width','1280','-screen-height','720',
        '-logFile',('"' + $log + '"'),$action,('"' + $shot + '"'),'-exitAfterCapture')
    $p = Start-Process -FilePath $Player -ArgumentList $cli -WorkingDirectory (Split-Path $Player -Parent) -WindowStyle Hidden -PassThru
    # Cache the handle before polling. PowerShell 5.1 can otherwise lose the exit code.
    [void]$p.Handle
    $stopAt = [DateTime]::UtcNow.AddSeconds($Timeout)
    try {
        while (!$p.HasExited -and [DateTime]::UtcNow -lt $stopAt) { Start-Sleep -Milliseconds 250 }
        if (!$p.HasExited) { throw "Capture timed out after $Timeout seconds, log $log" }
        if ($p.ExitCode -ne 0 -or !(Test-Path -LiteralPath $shot)) { throw "Capture failed, log $log" }
        $bmp = [Drawing.Image]::FromFile($shot)
        try {
            if ($bmp.Width -ne 1280 -or $bmp.Height -ne 720) { throw "Wrong dimensions for $shot" }
            $samples = @{}
            for ($x = 10; $x -lt 1280; $x += 39) {
                for ($y = 10; $y -lt 720; $y += 31) { $samples[$bmp.GetPixel($x,$y).ToArgb()] = 1 }
            }
            if ($samples.Count -lt 8) { throw "Image appears blank $shot" }
        } finally { $bmp.Dispose() }
        if (Select-String -LiteralPath $log -Pattern '(?i)(Exception:|[A-Za-z]+Exception\b|error CS\d+|shader error|Failed to initialize|Fatal error|Assertion failed)' -Quiet) {
            throw "Runtime errors in $log"
        }
        Write-Output "PASS 1280x720 $shot"
    } finally {
        if (!$p.HasExited) { $p.Kill(); $p.WaitForExit(5000) | Out-Null }
        $p.Dispose()
    }
}
