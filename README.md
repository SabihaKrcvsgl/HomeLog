# HomeLog – Ev Eşyası ve Cihaz Takip Sistemi

Fırat Üniversitesi Teknoloji Fakültesi, Yazılım Mühendisliği
**YMH219 – Nesne Tabanlı Programlama** dersi dönem projesi (bireysel)

HomeLog, evdeki elektrikli cihazları ve mobilyaları tek yerden takip eden bir masaüstü uygulamasıdır. Her eşya için marka, model, satın alma tarihi ve garanti süresi tutulur; garantinin durumu otomatik hesaplanır. Cihazlara bakım kaydı eklenir, arıza olduğunda yapay zekâdan ilk kontrol önerileri alınır ve cihaz listesi PDF olarak dışa aktarılır.

## Özellikler

- Cihaz ve mobilya ekleme, düzenleme, silme (silmeden önce Evet / Hayır onayı)
- Garanti bitiş tarihi ve garanti durumunun otomatik hesaplanması; satırlar renkle gösterilir (yeşil: garanti sürüyor, sarı: yakında bitiyor, kırmızı: bitti)
- Her cihaz için bakım / onarım kaydı tutma
- **Arıza Danışmanı (yapay zekâ):** Google Gemini ile arıza önerisi. Anahtar yoksa veya servis yanıt vermezse uygulama kural tabanlı **yerel öneri servisiyle** çalışmaya devam eder
- Cihaz listesini PDF olarak dışa aktarma
- Bordo temalı, Türkçe arayüz

## Kullanılan Teknolojiler

| Teknoloji | Kullanım |
|---|---|
| C# / .NET 8 | Uygulama |
| Windows Forms + DevExpress 26.1 | Arayüz |
| SQL Server Express | Veritabanı |
| Entity Framework Core 8 (Code First) | Veri erişimi |
| Google Gemini API | Yapay zekâ önerisi |

## Gereksinimler

- Windows 10 / 11
- .NET 8 SDK (kaynak koddan çalıştırmak için) veya .NET 8 Desktop Runtime
- SQL Server Express (örnek adı `.\SQLEXPRESS`, Windows kimlik doğrulaması)
- DevExpress WinForms 26.1 (deneme sürümü yeterlidir)
- Visual Studio 2022 veya sonrası (kaynak koddan çalıştırmak için)

## Kurulum ve Çalıştırma

1. Depoyu indirin:
   ```
   git clone https://github.com/SabihaKrcvsgl/HomeLog.git
   ```
2. `HomeLog.sln` dosyasını Visual Studio ile açın.
3. SQL Server Express'in çalıştığından emin olun. Veritabanı ve örnek kategoriler ilk çalıştırmada **otomatik oluşturulur**.
4. **F5** ile uygulamayı çalıştırın.

## Yapay Zekâ (Gemini) Ayarı – İsteğe Bağlı

Arıza Danışmanı'nın Gemini ile çalışması için kendi API anahtarınızı tanımlamanız gerekir. **Anahtar bu depoda yer almaz.**

1. [Google AI Studio](https://aistudio.google.com/) üzerinden bir API anahtarı oluşturun.
2. Windows'ta **Ortam Değişkenleri → Kullanıcı değişkenleri → Yeni** ile şunu ekleyin:
   - Değişken adı: `GEMINI_API_KEY`
   - Değişken değeri: anahtarınız
3. Visual Studio'yu ve uygulamayı yeniden başlatın.

Anahtar tanımlı değilse uygulama hata vermez; yerel öneri servisi kullanılır.

## Proje Yapısı

```
HomeLog/
├── Data/            HomeLogContext (EF Core DbContext)
├── Models/          Cihaz, ElektrikliCihaz, Mobilya, Kategori, BakimKaydi
├── Services/        IArizaServisi, GeminiArizaServisi, YerelArizaServisi
├── Form1.cs         Ana ekran
├── CihazForm.cs     Cihaz ekleme / düzenleme
├── BakimForm.cs     Bakım kayıtları
├── ArizaForm.cs     Arıza Danışmanı
└── Stil.cs          Ortak tema ve Türkçe Evet/Hayır
```

## Nesne Tabanlı Programlama Kavramları

- **Kalıtım:** `ElektrikliCihaz` ve `Mobilya`, `Cihaz` sınıfından türer
- **Kapsülleme / hesaplanan özellikler:** garanti bitişi ve durumu `Cihaz` içinde hesaplanır
- **Arayüz ve çok biçimlilik:** `IArizaServisi` – Gemini ve yerel servis aynı arayüzü gerçekler
- **Bağımlılık enjeksiyonu:** `GeminiArizaServisi`, yedek servisi yapıcısında (constructor) alır
- **Olaylar, asenkron programlama, hata yönetimi:** `async/await`, `try/catch`

## Rapor
Proje raporu depoda ana klasörde yer alır: `HomeLog_Rapor.docx`. Hazır kurulum paketi (`HomeLog_Setup.exe`) sağ taraftaki **Releases** bölümünden indirilebilir.

## Geliştirici

Sabiha Karaçavuşoğlu – Fırat Üniversitesi, Yazılım Mühendisliği
