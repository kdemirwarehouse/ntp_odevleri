# Windows Forms uygulamasını derleyip başlatır.
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
dotnet run --project src/ImageClassifier.App -c Release
