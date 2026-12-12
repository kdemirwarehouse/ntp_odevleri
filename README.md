# YMH219 — Nesne Tabanlı Programlama Ödevleri

Nesne Tabanlı Programlama dersindeki ödevlerimin hepsini bir arada tutan depo.

| | |
|---|---|
| **Öğrenci** | Abdulkadir Demir |
| **Öğrenci numarası** | 240541007 |
| **Dil / Ortam** | C# · .NET 10 (LTS) · Visual Studio 2026 |

## Haftalık laboratuvar ödevleri

**[Hafta 5 — Evim](Hafta5_Evim/README.md)**: sınıflar, doğrulamalı property, yapıcı metotlar, statik sayaç ve `static readonly` adres. Konsol uygulaması, 22 davranış testi, föy ve teslim raporları bu klasörde.

- [Word raporu](Hafta5_Evim/teslim/Hafta5_NTP_Odev.docx)
- [PDF raporu](Hafta5_Evim/teslim/Hafta5_NTP_Odev.pdf)
- [Teslim ZIP'i](Hafta5_Evim/teslim/240541007_NTP_Hafta5.zip)

## Uygulama ödevleri (Windows Forms)

Bu sekiz proje ayrıca kendi bağımsız depolarında da duruyor. Buradaki klasörler o depoların kaynak kodunun kopyası. Her proje kendi çözüm dosyası ve README'siyle bağımsız derlenebilir.

| Klasör | Uygulama | Bağımsız depo | Tarayıcıda dene |
|---|---|---|---|
| [YMH219-FlappyBird](YMH219-FlappyBird/README.md) | Sabit adımlı oyun döngüsü, elips çarpışma, zorluk seviyeleri, ses, paralaks, demo modu (otomatik pilot), ölçeklenen pencere | [YMH219-FlappyBird](https://github.com/kdemirwarehouse/YMH219-FlappyBird) | [Oyna](https://kdemirwarehouse.github.io/YMH219-FlappyBird/) |
| [YMH219-NotepadApp](YMH219-NotepadApp/README.md) | Not başına JSON dosyası (artımlı kayıt), çoklu pencere çakışma algılama, .rtf/.html dışa aktarma, geri al/yinele, etiketler, sabitleme, XML, karanlık tema | [YMH219-NotepadApp](https://github.com/kdemirwarehouse/YMH219-NotepadApp) | — |
| [YMH219-KeyEventLogger](YMH219-KeyEventLogger/README.md) | Yalnızca kendi penceresindeki klavye olayları; ok/Tab yakalama, tekrar algılama, KeyDown↔KeyPress eşleştirme | [YMH219-KeyEventLogger](https://github.com/kdemirwarehouse/YMH219-KeyEventLogger) | [Dene](https://kdemirwarehouse.github.io/YMH219-KeyEventLogger/) |
| [YMH219-ChatApp](YMH219-ChatApp/README.md) | async/await TCP sohbet; TLS (TOFU parmak izi), sunucu parolası, odalar, kalıcı geçmiş, otomatik yeniden bağlanma | [YMH219-ChatApp](https://github.com/kdemirwarehouse/YMH219-ChatApp) | [Demo](https://kdemirwarehouse.github.io/YMH219-ChatApp/) |
| [YMH219-SpeechApp](YMH219-SpeechApp/README.md) | SAPI + OneCore (Türkçe Tolga) okuma, Vosk ile çevrimdışı Türkçe tanıma, gürültü kapısı | [YMH219-SpeechApp](https://github.com/kdemirwarehouse/YMH219-SpeechApp) | [Dene](https://kdemirwarehouse.github.io/YMH219-SpeechApp/) |
| [YMH219-FaceRecognition](YMH219-FaceRecognition/README.md) | OpenCvSharp; YuNet DNN / Haar algılama, göz hizalama + CLAHE, LBPH, kalibre güven ve otomatik eşik | [YMH219-FaceRecognition](https://github.com/kdemirwarehouse/YMH219-FaceRecognition) | — |
| [YMH219-ImageClassifier](YMH219-ImageClassifier/README.md) | ML.NET ile görüntü sınıflandırma; MobileNetV2 (ONNX) transfer öğrenme, 5 çiçek sınıfı (%91,3 test doğruluğu), tüm sınıf olasılıkları, klasörden toplu tahmin, CSV/JSON kayıt | [YMH219-ImageClassifier](https://github.com/kdemirwarehouse/YMH219-ImageClassifier) | — |
| [YMH219-Translator](YMH219-Translator/README.md) | 12 dilli çeviri; HttpClient + async/await, MyMemory (anahtarsız) / DeepL Free / LibreTranslate zinciri, dil algılama, çeviri geçmişi, sesli okuma, anahtar `ayarlar.local.json`'da | [YMH219-Translator](https://github.com/kdemirwarehouse/YMH219-Translator) | — |

Klasörler bağımsız depoların güncel kaynak kodunun birebir kopyasıdır (her biri kendi çözüm dosyası, testleri ve README'siyle
bağımsız derlenir). Yalnızca depoya özgü `.github/workflows/pages.yml` dosyaları buraya alınmamıştır; tarayıcı sürümleri
(`web/index.html`) bağımsız depolardan GitHub Pages'e yayınlanır.

**Testler:** her projede `dotnet run --project <Proje>/tests/<Proje>.Tests` (toplam 233 test; Translator için `dotnet test YMH219-Translator`).

## Hızlı başlangıç

```powershell
git clone https://github.com/kdemirwarehouse/ntp_odevleri.git
cd ntp_odevleri

# Hafta 5
dotnet run --project Hafta5_Evim/Hafta5_Evim.csproj

# Herhangi bir Windows Forms uygulaması, örnek:
dotnet build YMH219-ChatApp/ChatApp.sln
```

Gereksinim: [.NET 10 SDK](https://dotnet.microsoft.com/download). Windows Forms projeleri yalnızca Windows'ta çalışır.
