using System.Text;
using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Klavye olay kayitlarini ve ozet istatistikleri StreamWriter kullanarak yerel .txt dosyasina aktarir.
/// </summary>
public sealed class FileExportService
{
    public void ExportToTxt(
        string filePath,
        IReadOnlyList<KeyEventRecord> records,
        KeyStatisticsSummary statistics,
        bool isFiltered = false)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Dosya yolu boş olamaz.", nameof(filePath));
        }

        ArgumentNullException.ThrowIfNull(records);
        ArgumentNullException.ThrowIfNull(statistics);

        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using var writer = new StreamWriter(filePath, append: false, encoding: new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

        writer.WriteLine("======================================================================");
        writer.WriteLine("  YMH219 - KeyEventLogger | Klavye Olay Kayıt Raporu");
        writer.WriteLine("======================================================================");
        writer.WriteLine($"Oluşturma Zamanı : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        writer.WriteLine($"Kapsam           : {(isFiltered ? "Filtrelenmiş Kayıtlar" : "Tüm Kayıtlar")}");
        writer.WriteLine($"Toplam Olay      : {statistics.TotalEvents} (KeyDown: {statistics.KeyDownCount}, KeyPress: {statistics.KeyPressCount}, KeyUp: {statistics.KeyUpCount})");
        writer.WriteLine($"Benzersiz Tuş    : {statistics.UniqueKeyCount}");
        writer.WriteLine("Güvenlik Notu    : Yalnızca uygulama penceresi aktifken yakalanan olaylar.");
        writer.WriteLine("----------------------------------------------------------------------");

        if (statistics.TopKeys.Count > 0)
        {
            writer.WriteLine("En Sık Kullanılan Tuşlar:");
            for (int i = 0; i < statistics.TopKeys.Count; i++)
            {
                var item = statistics.TopKeys[i];
                writer.WriteLine($"  {i + 1,2}. {item.KeyName,-16} -> {item.Count,4} kez (%{item.Percentage:F1})");
            }
            writer.WriteLine("----------------------------------------------------------------------");
        }

        writer.WriteLine("Olay Kayıtları:");
        if (records.Count == 0)
        {
            writer.WriteLine("  (Kayıt bulunmuyor)");
        }
        else
        {
            foreach (var record in records)
            {
                writer.WriteLine(record.ToLogLine());
            }
        }

        writer.WriteLine("======================================================================");
    }
}
