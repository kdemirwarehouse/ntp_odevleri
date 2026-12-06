![ML.NET Görüntü Sınıflandırıcı](docs/images/banner.jpg)

# YMH219-ImageClassifier

**ML.NET ile Görüntü Sınıflandırma — Windows Forms uygulaması**
Nesne Tabanlı Programlama (YMH 219) · Ek Uygulama Ödevi 7

Seçilen bir görüntünün hangi çiçek kategorisine (5 sınıf: `daisy`, `dandelion`, `roses`, `sunflowers`, `tulips`) ait olduğunu
**ML.NET** ile eğitilmiş bir model kullanarak tahmin eden C# / .NET masaüstü uygulaması. Uygulama, tahmin edilen etiketi,
güven skorunu (olasılık) ve **tüm sınıfların olasılıklarını** gösterir; ayrıca bir klasördeki tüm görüntüleri **toplu** tahmin edip
sonuçları **CSV / JSON dosyasına kaydeder**.

## Proje Amacı

Odak noktası, hazır bir makine öğrenmesi kütüphanesinin (ML.NET) bir uygulamaya entegre edilmesidir:

1. Etiketli görüntü veri setiyle bir model **kodla eğitilir** (`ImageClassifier.Trainer`, transfer öğrenme).
2. Eğitilen model diske (`models/model.zip`) kaydedilir.
3. Windows Forms uygulaması modeli **yükler** ve kullanıcının seçtiği görüntü için **tahmin (Predict)** alır, çıktıyı yorumlayıp arayüzde gösterir.

## Kullanılan Teknolojiler / NuGet Paketleri

| Teknoloji | Kullanım amacı |
|---|---|
| C# 12 / **.NET 8** (LTS) | Dil ve çalışma zamanı |
| **Windows Forms** (`net8.0-windows`) | Masaüstü arayüz (PictureBox, DataGridView, TabControl …) |
| `Microsoft.ML` 6.0.0 | ML.NET çekirdeği, çok sınıflı sınıflandırma (L-BFGS Maximum Entropy) |
| `Microsoft.ML.ImageAnalytics` 6.0.0 | Görüntü yükleme, yeniden boyutlandırma, piksel çıkarma |
| `Microsoft.ML.OnnxTransformer` 6.0.0 | ONNX modelini (MobileNetV2) ML.NET boru hattında kullanma |
| MobileNetV2 (ONNX, ImageNet ağırlıkları) | Önceden eğitilmiş özellik çıkarıcı (transfer öğrenme tabanı) |
| xUnit 2.5.3 | Birim ve entegrasyon testleri (39 test) |
| GitHub Actions | Derleme + test iş akışı (`.github/workflows/build.yml`) |

> Model Builder yerine **kodla eğitim** tercih edildi: eğitim süreci tekrarlanabilir, sürüm kontrolünde izlenebilir ve
> `dotnet run` ile herkesin makinesinde yeniden üretilebilir.

## Veri Seti ve Eğitim Ortamı

| | |
|---|---|
| **Veri seti** | TensorFlow *flower_photos* (CC-BY-2.0 lisanslı çiçek fotoğrafları) — her sınıftan rastgele (sabit tohum) 150 görüntü seçilip en uzun kenarı 256 px olacak şekilde küçültüldü |
| **Kategori sayısı** | **5** (daisy, dandelion, roses, sunflowers, tulips) → isteğe bağlı "3+ kategori" geliştirmesi |
| **Görüntü sayısı** | 750 görüntü (`dataset/`, ≈ 13 MB); eğitimde %80 / %20 **tabakalı** bölme → 600 eğitim / 150 test |
| **Ek örnekler** | `samples/` — eğitim ve teste hiç girmeyen 50 görüntü (sınıf başına 10); toplu tahmin denemesi için |
| **Eğitim ortamı** | **CPU** (16 mantıksal çekirdek), GPU kullanılmadı · Windows 11 · .NET 8 |
| **Eğitim süresi** | ≈ 2 saniye (özellik çıkarımı + sınıflandırıcı; ağırlıkları dondurulmuş MobileNetV2 kullanıldığı için) |
| **Test doğruluğu** | **%91,3** (150 görüntüde 137 doğru) · log-loss 0,257 — ayrıntılar: [`models/training-report.md`](models/training-report.md) |

![Sınıflar: daisy, dandelion, roses, sunflowers, tulips](docs/images/classes.jpg)
<sub>Soldan sağa: daisy · dandelion · roses · sunflowers · tulips (veri setinden örnekler)</sub>

**Yöntem (transfer öğrenme):** görüntü → 224×224 merkez kırpma → piksel tensörü → MobileNetV2 (son sınıflandırma katmanı atılmış, 1280 boyutlu
özellik vektörü) → çok sınıflı lojistik regresyon (L-BFGS Maximum Entropy). Böylece küçük bir veri setiyle ve CPU üzerinde saniyeler içinde
iyi bir doğruluk elde edilir.

## Kurulum ve Çalıştırma Adımları

**Gereksinimler:** Windows 10/11, [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (veya daha yenisi), isteğe bağlı Visual Studio 2022+.
İnternet yalnızca ilk NuGet geri yüklemesi için gerekir; model ve veri seti depoda hazırdır.

```powershell
git clone https://github.com/kdemirwarehouse/YMH219-ImageClassifier.git
cd YMH219-ImageClassifier

dotnet build -c Release                 # çözümü derle
dotnet run --project src/ImageClassifier.App -c Release   # uygulamayı başlat
```

**Visual Studio ile:** `ImageClassifier.slnx` dosyasını açın → başlangıç projesi olarak `ImageClassifier.App` seçin → **F5**.
(`.slnx` açılmazsa Visual Studio'yu güncelleyin ya da `dotnet run` komutunu kullanın.)

| İşlem | Komut |
|---|---|
| Uygulamayı çalıştır | `dotnet run --project src/ImageClassifier.App -c Release` veya `scripts/run-app.ps1` |
| Modeli **yeniden eğit** | `dotnet run --project src/ImageClassifier.Trainer -c Release` veya `scripts/train.ps1` |
| Testleri çalıştır | `dotnet test` |
| Ekran görüntülerini yeniden üret | `scripts/take-screenshots.ps1` |

Eğitim aracı seçenekleri: `--dataset <klasör>` `--base-model <onnx>` `--output <model.zip>` `--test-fraction 0.2`.
Kendi veri setinizi kullanmak için `dataset/<sınıf_adı>/*.jpg` klasör yapısını izleyin (en az 2 sınıf).

### Uygulamayı kullanma

1. Uygulama açılırken `models/model.zip` otomatik yüklenir (başarısız olursa **Model Yükle…** ile bir `.zip` seçin).
2. **Tek Görüntü Tahmini** sekmesinde **Görüntü Seç…** ile bir görüntü seçin (ya da dosyayı kutuya sürükleyip bırakın), **Tahmin Et**'e basın.
3. **Toplu Tahmin (Klasör)** sekmesinde bir klasör seçin → **Toplu Tahmin Et** → sonuçları **CSV / JSON** olarak kaydedin. Deneme için `samples/` klasörünü kullanabilirsiniz.

## Uygulamanın Temel Özellikleri

- ✅ Dosya diyaloğu veya sürükle-bırak ile görüntü seçme; seçilen görüntü **PictureBox**'ta gösterilir (dosyayı kilitlemeden).
- ✅ **Tahmin edilen etiket** ve **güven skoru** (yüzde + ilerleme çubuğu; renk: yeşil ≥ %70, turuncu ≥ %50, kırmızı < %50; düşük güvende uyarı metni).
- ✅ **Tüm sınıfların olasılıkları** tabloda ve çubuk grafikte (en yüksekten düşüğe sıralı).
- ✅ **Klasördeki tüm görüntüleri toplu tahmin**: ilerleme çubuğu, **iptal** düğmesi, alt klasör tarama seçeneği, satır seçince görüntü önizlemesi, sınıf bazlı özet.
- ✅ **Sonuçları dosyaya kaydetme**: CSV (Excel uyumlu, `;` ayraçlı, tüm sınıf olasılıklarıyla) veya JSON.
- ✅ **Hata yönetimi**: bulunamayan/boş/bozuk/desteklenmeyen görüntü, eksik veya bozuk model, boş klasör, yazılamayan dosya — hepsi anlaşılır Türkçe mesajla bildirilir, uygulama çökmez; toplu tahminde hatalı dosyalar atlanıp listelenir.
- ✅ Tahmin işlemleri arka plan iş parçacığında çalışır; arayüz donmaz, işlem sırasında düğmeler kilitlenir.

### İsteğe Bağlı Geliştirmeler

| İsteğe bağlı geliştirme | Durum | Nerede |
|---|---|---|
| Üç veya daha fazla kategori | ✅ **5 kategori** | `dataset/`, `DatasetLoader` |
| Tüm sınıfların güven skorlarını listeleme | ✅ | `PredictionResult.Scores`, "Tahmin sonucu" tablosu |
| Bir klasördeki tüm görüntüleri toplu tahmin etme | ✅ | `BatchPredictor`, "Toplu Tahmin" sekmesi |
| Tahmin sonuçlarını dosyaya kaydetme | ✅ CSV + JSON | `ResultExporter` |

## Ekran Görüntüleri

**1) Tek görüntü tahmini** — seçilen görüntü PictureBox'ta, tahmin edilen etiket, güven skoru ve tüm sınıfların olasılıkları:

![Tek görüntü tahmini](docs/images/screenshot-single.png)

**2) Klasör bazlı toplu tahmin** — 50 görüntü, ilerleme çubuğu, sınıf özeti, seçilen satırın önizlemesi (düşük güvenli tahminler kırmızı):

![Toplu tahmin](docs/images/screenshot-batch.png)

## Proje Yapısı ve Nesne Tabanlı Tasarım

```
YMH219-ImageClassifier/
├── src/
│   ├── ImageClassifier.Core/      # Arayüzden bağımsız kütüphane (ML.NET burada)
│   │   ├── Models/                # ClassScore, PredictionResult, BatchResult, ModelInput/Output
│   │   ├── Data/                  # DatasetLoader, ImageFileValidator
│   │   ├── Training/              # PipelineFactory, ModelTrainer, TrainingReport
│   │   ├── Prediction/            # IImagePredictor, ImagePredictor, BatchPredictor, ModelLocator
│   │   ├── Export/                # ResultExporter (CSV/JSON)
│   │   └── Exceptions/            # ImageClassifierException ve türevleri
│   ├── ImageClassifier.Trainer/   # Konsol: modeli eğitir, models/model.zip üretir
│   └── ImageClassifier.App/       # Windows Forms arayüzü (MainForm)
├── tests/ImageClassifier.Tests/   # xUnit (39 test)
├── dataset/                       # Eğitim verisi: dataset/<sınıf>/*.jpg
├── samples/                       # Eğitimde kullanılmayan deneme görüntüleri
├── models/                        # model.zip + training-report.md
├── pretrained/                    # MobileNetV2 özellik çıkarıcı (ONNX)
├── docs/images/                   # README görselleri
└── scripts/                       # train / run / screenshot betikleri
```

| Kavram | Uygulama |
|---|---|
| **Katmanlı mimari / sorumlulukların ayrılması** | İş mantığı `Core` kütüphanesinde, arayüz `App`'te; `Trainer` ve testler aynı `Core`'u kullanır |
| **Soyutlama (interface)** | `IImagePredictor` — `BatchPredictor` somut sınıfa değil arayüze bağlıdır (test edilebilirlik) |
| **Kapsülleme / değişmezlik** | `PredictionResult` yalnızca okunur; skorlar sıralı ve doğrulanmış, `ClassScore` bir `record` |
| **Kalıtım / özel hata hiyerarşisi** | `ModelLoadException`, `InvalidImageException`, `DatasetException` → `ImageClassifierException`; arayüz tek `catch` ile hepsini ele alır |
| **Tek sorumluluk** | `ImageFileValidator` (doğrulama), `DatasetLoader` (veri), `PipelineFactory` (boru hattı), `ModelTrainer` (eğitim), `ImagePredictor` (tahmin), `ResultExporter` (dosyaya yazma) |
| **Kaynak yönetimi** | `ImagePredictor : IDisposable`; PictureBox görüntüleri `Dispose` edilir, dosyalar kilitlenmez |
| **Eş zamanlılık** | `async/await` + `Task.Run`, `IProgress<T>` ile ilerleme, `CancellationToken` ile iptal; `PredictionEngine` kilitle korunur (thread-safe değildir) |

### Kod nasıl çalışıyor? (kısa özet)

1. `ModelTrainer.Train` → `DatasetLoader` klasör adlarından etiketli satırlar üretir → tabakalı %80/%20 bölme → `PipelineFactory` boru hattı `Fit` edilir → test kümesinde `Evaluate` → `model.zip` kaydedilir.
2. Boru hattı: `LoadImages` → `ResizeImages(224×224)` → `ExtractPixels` → `ApplyOnnxModel` (MobileNetV2, 1280 özellik) → `LbfgsMaximumEntropy` → `MapKeyToValue`.
3. `ImagePredictor.LoadModel` modeli yükler, `PredictionEngine` oluşturur ve `Score` sütununun *SlotNames* anotasyonundan sınıf adlarını okur.
4. `Predict(path)` önce `ImageFileValidator` ile dosyayı doğrular, sonra olasılık vektörünü `ClassScore` listesine çevirip `PredictionResult` döndürür; en yüksek olasılık = tahmin edilen etiket = güven skoru.
5. `MainForm` yalnızca arayüzden sorumludur: dosya seçer, `Core`'u çağırır, sonucu etiket / ilerleme çubuğu / tablo olarak gösterir, `ImageClassifierException` yakalayıp `MessageBox` ile bildirir.

## Test

```powershell
dotnet test
```

39 test: görüntü doğrulama (boş/sahte/eksik dosya), veri seti yükleme ve tabakalı bölme, CSV/JSON dışa aktarma, model yükleme hataları,
gerçek model ile tahmin (olasılıklar toplamı ≈ 1; ayrılmış 50 örnek görüntüde ≥ %80 doğruluk), toplu tahmin, ilerleme bildirimi ve iptal.

## Bilinen Sınırlamalar / Geliştirme Notları

- Model yalnızca 5 çiçek sınıfını bilir; bunların dışındaki bir görüntü (ör. araba) de bu 5 sınıftan birine atanır. Bu yüzden düşük güven uyarısı vardır; "bilinmeyen sınıf" reddi (open-set) yoktur.
- Test doğruluğu %91,3'tür; benzer görünen sınıflar (daisy–dandelion, roses–tulips) arasında karışma olabilir (`models/training-report.md`).
- Veri seti sınıf başına 150 görüntüyle küçük tutuldu (ödevin kapsam notu); daha çok veri / veri artırma (augmentation) doğruluğu artırır.
- ONNX özellik çıkarıcı ImageNet normalizasyonunu kanal ortalamasıyla yaklaşık uygular (`ExtractPixels` kanal bazlı ortalama/std desteklemez).
- Yalnızca Windows'ta çalışır (Windows Forms). Çekirdek kütüphane (`Core`) ve `Trainer` platformdan bağımsızdır.
- Gelecek fikirleri: Grad-CAM benzeri görselleştirme, kamera girişi, model karşılaştırma ekranı, ML.NET Model Builder / AutoML ile kıyaslama.

## Veri Seti Lisansı ve Atıf

Görüntüler TensorFlow ekibinin dağıttığı *flower_photos* veri setinden alınmıştır
(<https://storage.googleapis.com/download.tensorflow.org/example_images/flower_photos.tgz>); fotoğrafların lisansı CC-BY-2.0'dır, sahipleri
veri setindeki `LICENSE.txt` dosyasında listelenmiştir. Önceden eğitilmiş MobileNetV2 modeli
[ONNX Model Zoo](https://github.com/onnx/models)'dan (Apache-2.0) alınıp sınıflandırma katmanı çıkarılarak kullanılmıştır.

## Öğrenci Bilgileri

| | |
|---|---|
| **Ad Soyad** | Abdulkadir Demir |
| **Öğrenci No** | 240541007 |
| **Ders** | Nesne Tabanlı Programlama (YMH 219) — Ek Uygulama Ödevi 7 |
| **Depo** | `YMH219-ImageClassifier` |
