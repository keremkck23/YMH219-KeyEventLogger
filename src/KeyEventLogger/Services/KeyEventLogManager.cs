using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Yakalanan klavye olaylarini bellek icinde yonetir, tarih/tip filtrelemesi ve istatistik hesaplamasi yapar.
/// </summary>
public sealed class KeyEventLogManager
{
    private readonly List<KeyEventRecord> _records = new();

    public bool IsRecording { get; private set; }
    public IReadOnlyList<KeyEventRecord> Records => _records;

    public void Start() => IsRecording = true;

    public void Stop() => IsRecording = false;

    public void Clear() => _records.Clear();

    public KeyEventRecord AddRecord(KeyEventRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        _records.Add(record);
        return record;
    }

    public IReadOnlyList<KeyEventRecord> GetFilteredRecords(
        DateTime? startTime = null,
        DateTime? endTime = null,
        bool includeKeyDown = true,
        bool includeKeyPress = true,
        bool includeKeyUp = true)
    {
        return _records
            .Where(r =>
                (r.EventType == KeyEventType.KeyDown && includeKeyDown) ||
                (r.EventType == KeyEventType.KeyPress && includeKeyPress) ||
                (r.EventType == KeyEventType.KeyUp && includeKeyUp))
            .Where(r => !startTime.HasValue || r.Timestamp >= startTime.Value)
            .Where(r => !endTime.HasValue || r.Timestamp <= endTime.Value)
            .ToList();
    }

    public KeyStatisticsSummary GetStatistics(IEnumerable<KeyEventRecord>? source = null, int topCount = 10)
    {
        var list = (source ?? _records).ToList();
        if (list.Count == 0)
        {
            return KeyStatisticsSummary.Empty;
        }

        int keyDownCount = list.Count(r => r.EventType == KeyEventType.KeyDown);
        int keyPressCount = list.Count(r => r.EventType == KeyEventType.KeyPress);
        int keyUpCount = list.Count(r => r.EventType == KeyEventType.KeyUp);

        // Compute frequency primarily on KeyDown events; fall back to all events if no KeyDown exists.
        var frequencySource = keyDownCount > 0
            ? list.Where(r => r.EventType == KeyEventType.KeyDown).ToList()
            : list;

        int denom = Math.Max(1, frequencySource.Count);
        var grouped = frequencySource
            .GroupBy(r => r.KeyName, StringComparer.OrdinalIgnoreCase)
            .Select(g => new KeyFrequencyItem(
                keyName: g.Key,
                count: g.Count(),
                percentage: Math.Round((double)g.Count() * 100.0 / denom, 1)))
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.KeyName, StringComparer.OrdinalIgnoreCase)
            .ToList();

        string lastKey = list[^1].FormatKeyDisplay();

        return new KeyStatisticsSummary(
            totalEvents: list.Count,
            keyDownCount: keyDownCount,
            keyPressCount: keyPressCount,
            keyUpCount: keyUpCount,
            uniqueKeyCount: grouped.Count,
            lastKeyName: lastKey,
            topKeys: grouped.Take(topCount).ToList());
    }
}
