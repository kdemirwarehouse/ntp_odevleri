# Modeli yeniden eğitir: dataset/ -> models/model.zip (+ models/training-report.md)
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
dotnet run --project src/ImageClassifier.Trainer -c Release -- @args
