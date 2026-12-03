# YMH219 – OpenCV ile Yüz Algılama ve Tanıma

**OpenCvSharp** (OpenCV'nin .NET sarmalayıcısı) kullanılarak kameradan veya dosyadan alınan görüntüde **yüz algılama** (Haar Cascade) ve öğrencinin oluşturduğu küçük yerel örnek kümesiyle **yüz tanıma / etiketleme** (LBPH) yapan Windows Forms uygulaması.

> ⚠️ **Kapsam ve Güvenlik Sınırı:** Uygulama yalnızca ders kapsamında, **yerel ve gönüllü** örneklerle kullanılmalıdır. Tüm görüntüler ve model bu bilgisayarda kalır; hiçbir veri ağ üzerinden gönderilmez. Kamuya açık alanlarda izinsiz kimlik takibi veya gizli görüntü toplama amacıyla kullanılmamalıdır.

## Kullanılan Teknolojiler / NuGet Paketleri

| Paket / Teknoloji | Sürüm | Görevi |
|---|---|---|
| `OpenCvSharp4` | 4.10.0.20241108 | OpenCV .NET API'si (Face modülü / `LBPHFaceRecognizer` dahil) |
| `OpenCvSharp4.runtime.win` | 4.10.0.20241108 | Windows için yerel OpenCV DLL'leri |
| `OpenCvSharp4.Extensions` | 4.10.0.20241108 | `Mat` → `Bitmap` dönüşümü (`BitmapConverter`) |
| `haarcascade_frontalface_default.xml` | OpenCV | Yüz algılama modeli (`Data/` klasöründe, çıktıya kopyalanır) |
| C# / .NET 8, Windows Forms | | `net8.0-windows`, **x64** |

## Kurulum ve Çalıştırma

1. Visual Studio 2022 + .NET 8 SDK.
2. `YMH219-FaceRecognition.sln` → **F5** (NuGet paketleri otomatik indirilir, ~60 MB).
3. Proje **x64** olarak derlenir (OpenCV yerel kütüphaneleri 64 bit).

### Kullanım adımları (tanıma demosu)

1. **▶ Kamerayı Başlat** (veya **🖼 Görüntü Seç...**). Yüzler mavi dikdörtgenle işaretlenir.
2. **Etiket** kutusuna bir ad yazın (ör. `Zubeyir`), kameraya bakın ve **+10 Örnek (Kamera)**'ya basın; başınızı hafifçe çevirerek farklı açılardan örnek verin.
3. **İkinci bir etiket** için aynısını yapın (gönüllü bir arkadaş, ya da kendi yüzünüzün farklı bir durumu: `Zubeyir_Gozluklu` / `Zubeyir_Gozluksuz`).
4. **Modeli Eğit**. Artık yüzler **etiket + güven yüzdesiyle** gösterilir: tanınan yüz yeşil, eşik üstündekiler kırmızı "Bilinmiyor".
5. "Bilinmiyor eşiği" kaydırıcısıyla hassasiyeti ayarlayabilirsiniz.

Veriler `%LocalAppData%\YMH219-FaceRecognition\` altında tutulur (**Klasörü Aç** butonu):

```
dataset/
  Zubeyir/  20261126-153001-123.png ...   (200x200 gri yüz kesitleri)
  Ahmet/    ...
  lbph_model.yml   ← eğitilmiş model (uygulama açılışında otomatik yüklenir)
  labels.txt       ← sayısal etiket → isim eşlemesi
captures/          ← "Algılanan yüzleri kaydet" açıksa
```

## Temel Özellikler

- Kamera görüntüsü veya seçilen resim `PictureBox`'ta gösterilir.
- Algılanan her yüz **dikdörtgen** ile işaretlenir (**birden fazla yüz aynı karede**).
- En az iki etiketle **LBPH tanıma**; **tahmin edilen etiket ve güven skoru** (yüzde + LBPH uzaklığı) arayüzde.
- **Kamera Başlat / Durdur** ve **Görüntü Seç**.
- Kamera açılamazsa, model dosyası bulunamazsa, görüntü okunamazsa veya eğitim verisi yetersizse **kullanıcıya hata mesajı**.

### İsteğe bağlı geliştirmeler (yapıldı)

- ✅ **Algılanan yüzleri ayrı klasöre kaydetme** (`captures/`, saniyede en fazla 1).
- ✅ **Birden fazla yüzü aynı karede işaretleme.**
- ✅ **Basit eğitim/veri ekleme ekranı** (tekli/seri örnek ekleme, etiket listesi, etiket silme, eğitme).

## Sınıf Yapısı

```
Vision/
  CameraSource          → VideoCapture'ı arka plan görevinde okur; FrameCaptured / Stopped olayları
  FaceDetector          → CascadeClassifier sarmalayıcı: Detect(gray) → Rect[]
  FaceRecognizerService → LBPHFaceRecognizer: Train(dataset), Predict(face), TryLoad(), eşik
  FaceDataset           → etiket klasörleri: AddSample, GetLabelCounts, LoadAll, DeleteLabel
  FaceProcessor         → hat (pipeline): gri → algıla → kes → tahmin; son yüzü örnek için saklar
  ImageUtils            → ToGray (histogram eşitleme), CropFace (200x200)
  DetectedFace, PredictionResult → sonuç modelleri
FaceAnnotator           → sonuçları Bitmap üzerine çizer (Türkçe karakter için GDI+)
MainForm                → arayüz
```

Kamera kareleri **arka plan iş parçacığında** işlenir; sonuç `BeginInvoke` ile UI iş parçacığına aktarılır. Arayüz önceki kareyi göstermeden yeni kare işlenmez (kare atlama), böylece uygulama donmaz.

## Ekran Görüntüleri

| Algılama | Tanıma (etiket + güven) |
|---|---|
| ![Algılama](screenshots/ekran1.png) | ![Tanıma](screenshots/ekran2.png) |

## Bilinen Sınırlamalar / Geliştirme Notları

- Haar Cascade önden bakan yüzlerde iyi çalışır; yandan yüzlerde ve kötü ışıkta kaçırabilir.
- LBPH basit bir yöntemdir; az örnekle yüksek doğruluk beklenmemelidir. Her etiket için 15–30 örnek önerilir.
- "Güven yüzdesi" LBPH uzaklığından türetilmiş yaklaşık bir değerdir (gösterim amaçlı).
- Kamera numarası (0, 1, …) birden fazla kamera varsa değiştirilebilir.

## Testler

`FaceRecognition.Tests` NuGet paketi kullanmayan küçük bir konsol projesidir; OpenCV ve Windows gerektirmez:

```
dotnet run --project FaceRecognition.Tests
```

Etiket → klasör adı kurallarını (`Vision/LabelRules.cs`) test eder: Türkçe karakterler korunur; `.`, `..`, `...` reddedilir; `CON`, `NUL`, `COM1` gibi Windows'un ayrılmış adları `_CON` olur; `Ali.` ile `Ali` aynı etikettir; etiket silme hiçbir zaman `dataset/` dışına çıkamaz.

Görüntüler `Vision/ImageFile.cs` ile .NET üzerinden okunup yazılır (`ImDecode` / `ImEncode`), böylece Windows'un sistem dili Türkçe olmasa da `Şeyma`, `Işık` gibi klasör adlarında kayıt çalışır.

## Öğrenci

- **Ad Soyad:** Zübeyir Aslan
- **Öğrenci No:** 240541099
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
