# README için ekran görüntülerini yeniden üretir (docs/images/*.png).
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
dotnet build "$root/src/ImageClassifier.App" -c Release | Out-Null
& "$root/src/ImageClassifier.App/bin/Release/net8.0-windows/ImageClassifier.App.exe" `
    --screenshots "$root/docs/images" "$root/samples/roses/roses_003.jpg" "$root/samples"
