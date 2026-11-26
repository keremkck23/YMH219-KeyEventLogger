namespace KeyEventLogger.Models;

public sealed class KeyFrequencyItem
{
    public string KeyName { get; }
    public int Count { get; }
    public double Percentage { get; }

    public KeyFrequencyItem(string keyName, int count, double percentage)
    {
        KeyName = keyName;
        Count = count;
        Percentage = percentage;
    }
}

public sealed class KeyStatisticsSummary
{
    public int TotalEvents { get; }
    public int KeyDownCount { get; }
    public int KeyPressCount { get; }
    public int KeyUpCount { get; }
    public int UniqueKeyCount { get; }
    public string LastKeyName { get; }
    public IReadOnlyList<KeyFrequencyItem> TopKeys { get; }

    public KeyStatisticsSummary(
        int totalEvents,
        int keyDownCount,
        int keyPressCount,
        int keyUpCount,
        int uniqueKeyCount,
        string lastKeyName,
        IReadOnlyList<KeyFrequencyItem> topKeys)
    {
        TotalEvents = totalEvents;
        KeyDownCount = keyDownCount;
        KeyPressCount = keyPressCount;
        KeyUpCount = keyUpCount;
        UniqueKeyCount = uniqueKeyCount;
        LastKeyName = lastKeyName;
        TopKeys = topKeys;
    }

    public static KeyStatisticsSummary Empty { get; } = new(
        totalEvents: 0,
        keyDownCount: 0,
        keyPressCount: 0,
        keyUpCount: 0,
        uniqueKeyCount: 0,
        lastKeyName: "-",
        topKeys: Array.Empty<KeyFrequencyItem>());
}
