# YMH219 — KeyEventLogger

**Nesne Tabanlı Programlama (YMH219)** dersi kapsamında C# ve .NET Windows Forms kullanılarak geliştirilmiş, **yalnızca kendi penceresi aktifken** klavye olaylarını (`KeyDown`, `KeyPress`, `KeyUp`) yakalayan, zaman damgasıyla listeleyen, canlı istatistik çıkaran ve isteğe bağlı olarak yerel `.txt` dosyasına kaydeden masaüstü uygulamasıdır.

---

## Projenin Amacı

Bu proje, Windows Forms uygulamalarında klavye olay mekanizmasının (`KeyPreview`, `KeyDown`, `KeyPress`, `KeyUp`) nasıl çalıştığını, olay bilgilerinin nesne yönelimli bir yapıda nasıl modellendiğini ve `StreamWriter` kullanılarak hata yönetimiyle birlikte yerel bir metin dosyasına nasıl aktarıldığını göstermek amacıyla geliştirilmiştir.

## Kapsam ve Güvenlik Sınırı

> **Önemli Not:** Bu uygulama gerçek bir sistem keylogger'ı **değildir**.

- Klavye olayları **yalnızca uygulamanın kendi penceresi aktif (odakta) iken** Form düzeyinde (`KeyPreview = true`) yakalanır.
- Global keyboard hook (`SetWindowsHookEx` vb.), gizli/arka plan çalışması, sistem başlangıcında otomatik çalışma, başka uygulamalardan veri toplama, parola/kimlik bilgisi yakalama veya kayıtları ağ üzerinden gönderme **kesinlikle yoktur**.
- Pencere odak kaybettiğinde (`Deactivate`) durum çubuğu kullanıcıyı açıkça bilgilendirir ve olay kaydı gerçekleşmez.

---

## Özellikler

### Asgari Gereksinimler
- **Pencere Odaklı Olay Yakalama:** `KeyDown`, `KeyPress` ve `KeyUp` olaylarını milisaniye hassasiyetinde zaman damgası (`yyyy-MM-dd HH:mm:ss.fff`), tuş adı, değiştirici tuşlar (`Ctrl`/`Alt`/`Shift`) ve tuş koduyla birlikte renkli `RichTextBox` üzerinde görüntüler.
- **Kayıt Kontrolü:** `Başlat` ve `Durdur` butonları ile kayıt durumu anlık olarak kontrol edilir.
- **Görsel Durum Göstergesi:** Üst başlık çubuğundaki belirgin durum rozeti (`● KAYIT AKTİF` / `● KAYIT DURDURULDU`) ve alt durum çubuğu kayıt durumunu açıkça gösterir.
- **Temizle:** Ekrandaki ve bellekteki kayıtları onay penceresi eşliğinde temizler.
- **`.txt` Dosyasına Kaydetme:** `SaveFileDialog` ve `StreamWriter` (UTF-8) kullanarak tüm kayıtları veya filtrelenmiş kayıtları özet istatistiklerle birlikte yerel `.txt` dosyasına aktarır; `UnauthorizedAccessException` ve `IOException` gibi dosya hatalarını yakalayarak kullanıcıya anlaşılır uyarılar sunar.

### İsteğe Bağlı Geliştirmeler
- **Canlı Tuş İstatistikleri:** Toplam olay sayısı, `KeyDown` tuş basım sayısı, benzersiz tuş sayısı, son basılan tuş ve **En Sık Kullanılan Tuşlar** tablosu (adet ve yüzde dağılımıyla) gerçek zamanlı güncellenir.
- **Tarih/Saat Aralığına Göre Filtreleme:** `DateTimePicker` başlangıç ve bitiş seçicileri ile belirli bir zaman aralığındaki olaylar filtrelenebilir ve yalnızca filtrelenmiş kayıtlar dışa aktarılabilir.
- **Olay Tipi Filtreleme:** `KeyDown`, `KeyPress` ve `KeyUp` onay kutuları ile görüntülenen olay türleri dinamik olarak seçilebilir.

---

## Ekran Görüntüleri

### 1. Başlangıç (Kayıt Durduruldu) Ekranı
![Başlangıç Ekranı](docs/screenshot-idle.png)

### 2. Aktif Kayıt ve Canlı Tuş İstatistikleri
![Aktif Kayıt Ekranı](docs/screenshot-recording.png)

### 3. Tarih/Saat Aralığına Göre Filtreleme
![Filtrelenmiş Kayıtlar Ekranı](docs/screenshot-filtered.png)

---

## Kullanılan Teknolojiler ve Ders Kavramları

| Alan | Detay |
| --- | --- |
| **Dil & Platform** | C#, .NET 10 (`net10.0-windows`) |
| **Arayüz** | Windows Forms (WinForms) |
| **Olay Yönetimi** | `Form.KeyPreview`, `KeyDown`, `KeyPress`, `KeyUp`, `Activated`, `Deactivate`, `ProcessCmdKey` |
| **Dosya İşlemleri** | `System.IO.StreamWriter`, `SaveFileDialog`, UTF-8 kodlama |
| **Veri & İstatistik** | LINQ ile gruplama, frekans ve zaman aralığı filtreleme |
| **Hata Yönetimi** | `try-catch` (`UnauthorizedAccessException`, `IOException`, genel `Exception`) ve doğrulama kontrolleri |

---

## Proje Yapısı

```text
YMH219-KeyEventLogger/
├── .gitignore
├── KeyEventLogger.sln
├── README.md
├── docs/
│   ├── screenshot-idle.png
│   ├── screenshot-recording.png
│   └── screenshot-filtered.png
└── src/
    └── KeyEventLogger/
        ├── KeyEventLogger.csproj
        ├── Program.cs
        ├── MainForm.cs
        ├── MainForm.Designer.cs
        ├── Models/
        │   ├── KeyEventType.cs
        │   ├── KeyEventRecord.cs
        │   └── KeyStatistics.cs
        ├── Services/
        │   ├── KeyEventLogManager.cs
        │   └── FileExportService.cs
        └── Utils/
            └── AppIconFactory.cs
```

---

## Kurulum ve Çalıştırma

### Gereksinimler
- Windows 10 / 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (veya Visual Studio 2022+ `.NET Desktop Development` iş yükü)

### Terminal Üzerinden Çalıştırma
```bash
git clone https://github.com/keremkck23/YMH219-KeyEventLogger.git
cd YMH219-KeyEventLogger
dotnet build KeyEventLogger.sln
dotnet run --project src/KeyEventLogger/KeyEventLogger.csproj
```

### Visual Studio ile Çalıştırma
1. `KeyEventLogger.sln` dosyasını Visual Studio ile açın.
2. `KeyEventLogger` projesinin başlangıç projesi olduğundan emin olun.
3. **F5** (veya **Ctrl+F5**) ile uygulamayı başlatın.
