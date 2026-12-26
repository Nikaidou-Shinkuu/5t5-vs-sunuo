[CmdletBinding()]
param([string]$Out, [string]$Raylib, [switch]$SkipTests, [switch]$Validation)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
if (!$Out) { $Out = Join-Path $root 'Builds\Desktop' }
$Out = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Out)
if (!$SkipTests) { & "$PSScriptRoot\Test.ps1" }
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $compiler)) { throw 'The Windows .NET Framework 4.x compiler is required.' }
if (!$Raylib) {
    $cache = Join-Path $root 'Desktop\cache'
    $Raylib = Join-Path $cache 'raylib-5.5_win64_msvc16\lib\raylib.dll'
    if (!(Test-Path -LiteralPath $Raylib)) {
        New-Item -ItemType Directory -Path $cache -Force | Out-Null
        $zip = Join-Path $cache 'raylib.zip'
        $url = 'https://github.com/raysan5/raylib/releases/download/5.5/raylib-5.5_win64_msvc16.zip'
        if (Get-Command curl.exe -ErrorAction SilentlyContinue) {
            & curl.exe --fail --location --silent --show-error --retry 2 --max-time 180 --output $zip $url
            if ($LASTEXITCODE -ne 0) { throw 'Could not download raylib. Provide -Raylib for an offline build.' }
        } else {
            Invoke-WebRequest -UseBasicParsing -Uri $url -OutFile $zip
        }
        if ((Get-FileHash -LiteralPath $zip).Hash -ne '8D046084D12353183E701EF4C9D276C21FCD3243C2A368091FABFB2769B8507C') { throw 'Unexpected raylib archive hash.' }
        Expand-Archive -LiteralPath $zip -DestinationPath $cache -Force
    }
}
if ((Get-FileHash -LiteralPath $Raylib).Hash -ne 'C8D29FBDA31417B900BB0220CFB6C288544264A93764F5EA7CF5727FEEC76994') { throw 'Expected raylib 5.5 MSVC16 x64.' }
New-Item -ItemType Directory -Path $Out -Force | Out-Null
$dllTarget = Join-Path $Out 'raylib.dll'
if ((Resolve-Path -LiteralPath $Raylib).Path -ne $dllTarget) {
    Copy-Item -LiteralPath $Raylib -Destination $dllTarget -Force
}
Copy-Item -LiteralPath (Join-Path $root 'Desktop\LICENSE-raylib.txt') -Destination $Out -Force
Copy-Item -LiteralPath (Join-Path $root 'Desktop\Quickstart.txt') -Destination $Out -Force
Copy-Item -Path (Join-Path $root 'Desktop\Fonts\OFL-*.txt') -Destination $Out -Force
$core = @('GameConfig','ShinjukuEngine','ShinjukuSession') | ForEach-Object { Join-Path $root "Assets\Scripts\Core\$_.cs" }
$desktop = @(Get-ChildItem -LiteralPath (Join-Path $root 'Desktop') -Filter '*.cs' | Select-Object -ExpandProperty FullName)
$embed = @()
if ($Validation) {
    $desktop += Join-Path $root 'Tests\ShinjukuCampaignTest.cs'
    $embed += '/define:VALIDATION'
    $embed += '/main:Night.Entry'
}
foreach ($file in (Get-ChildItem -Path (Join-Path $root 'Desktop\*.glsl'),(Join-Path $root 'Desktop\Fonts\*.ttf'),(Join-Path $root 'Assets\Resources\Audio\night_*.ogg'))) {
    $embed += "/resource:$($file.FullName),$($file.Name)"
}
$exe = Join-Path $Out 'Nightfall.exe'
$icon = Join-Path $root 'Desktop\Nightfall.ico'
if (Test-Path -LiteralPath $icon) { $embed += "/win32icon:$icon" }
& $compiler /nologo /target:winexe /platform:x64 /optimize+ /langversion:5 /codepage:65001 /r:System.Drawing.dll /r:System.Windows.Forms.dll "/out:$exe" @embed @core @desktop
if ($LASTEXITCODE -ne 0) { throw 'Desktop compilation failed.' }
Write-Output "Ready $exe"
