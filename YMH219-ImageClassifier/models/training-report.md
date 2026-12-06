# Eğitim Raporu

- Ortam: CPU (16 mantıksal çekirdek), Microsoft Windows 10.0.26300, .NET 8.0.28
- Sınıflar (5): daisy, dandelion, roses, sunflowers, tulips
- Eğitim / test görüntü sayısı: 600 / 150
- Eğitim süresi: 2,1 sn
- Doğruluk (micro): **%91,33**
- Doğruluk (macro): %91,33
- Log-loss: 0,257

## Karışıklık matrisi (satır: gerçek, sütun: tahmin)

| gerçek \ tahmin | daisy | dandelion | roses | sunflowers | tulips |
|---|---:|---:|---:|---:|---:|
| **daisy** | 27 | 1 | 2 | 0 | 0 |
| **dandelion** | 1 | 27 | 0 | 2 | 0 |
| **roses** | 0 | 0 | 27 | 1 | 2 |
| **sunflowers** | 1 | 1 | 0 | 28 | 0 |
| **tulips** | 0 | 1 | 0 | 1 | 28 |
