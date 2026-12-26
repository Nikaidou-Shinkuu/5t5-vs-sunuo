# Rasterise the in-game crescent emblem in the sizes used by Windows Explorer.
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$d = Join-Path (Split-Path -Parent $PSScriptRoot) 'Desktop'
$icon = [IO.BinaryWriter]::new([IO.File]::Create((Join-Path $d 'Nightfall.ico')))
$sizes = @(16,24,32,48,64,128,256)
$buffers = [Collections.Generic.List[byte[]]]::new()
try {
    $icon.Write([uint16]0)
    $icon.Write([uint16]1)
    $icon.Write([uint16]$sizes.Count)
    $offset = 6 + $sizes.Count * 16
    foreach ($n in $sizes) {
        $img = [Drawing.Bitmap]::new($n,$n)
        $g = [Drawing.Graphics]::FromImage($img)
        $bytes = [IO.MemoryStream]::new()
        $tools = @()
        try {
            $g.SmoothingMode = [Drawing.Drawing2D.SmoothingMode]::AntiAlias
            $g.ScaleTransform([single]($n/256.0),[single]($n/256.0))
            $g.Clear([Drawing.Color]::Transparent)
            $bg = [Drawing.Drawing2D.LinearGradientBrush]::new([Drawing.Point]::new(0,0),[Drawing.Point]::new(202,249),
                [Drawing.Color]::FromArgb(40,42,66),[Drawing.Color]::FromArgb(9,9,20))
            $sun = [Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(230,53,35))
            $ivory = [Drawing.Color]::FromArgb(255,235,187)
            $line = [Drawing.Pen]::new($ivory,[single]10)
            $dash = [Drawing.Pen]::new([Drawing.Color]::FromArgb(255,194,113),[single]6)
            $lit = [Drawing.SolidBrush]::new($ivory)
            $tools = @($bg,$sun,$line,$dash,$lit)
            $g.FillEllipse($bg,2,2,252,252)
            $g.FillEllipse($sun,48,48,160,160)
            $g.DrawArc($line,35,35,186,186,-78,301)
            if ($n -gt 24) { $g.DrawArc($dash,55,55,146,146,112,229) }
            $g.TranslateTransform(128,128)
            $g.RotateTransform(41)
            $g.FillRectangle($bg,-15,-120,30,240)
            $g.FillRectangle($lit,-6,-125,12,250)
            $g.FillRectangle($lit,-26,-26,52,52)
            $g.FillRectangle($bg,-14,-14,28,28)
            $img.Save($bytes,[Drawing.Imaging.ImageFormat]::Png)
            $stream=$bytes.ToArray()
            $buffers.Add($stream)
            $icon.Write([byte]($n%256))
            $icon.Write([byte]($n%256))
            $icon.Write([uint16]0)
            $icon.Write([uint16]1)
            $icon.Write([uint16]32)
            $icon.Write([uint32]$stream.Length)
            $icon.Write([uint32]$offset)
            $offset+=$stream.Length
        } finally {
            foreach ($tool in $tools) {$tool.Dispose()}
            $bytes.Dispose()
            $img.Dispose()
            $g.Dispose()
        }
    }
    foreach ($buffer in $buffers) { $icon.Write($buffer) }
} finally { $icon.Dispose() }
