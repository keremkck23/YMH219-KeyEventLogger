namespace KeyEventLogger.Models;

/// <summary>
/// Tek bir pencere odakli klavye olayini (KeyDown, KeyPress veya KeyUp) temsil eder.
/// </summary>
public sealed class KeyEventRecord
{
    public DateTime Timestamp { get; }
    public KeyEventType EventType { get; }
    public string KeyName { get; }
    public int KeyCode { get; }
    public char? KeyChar { get; }
    public string Modifiers { get; }

    public KeyEventRecord(
        DateTime timestamp,
        KeyEventType eventType,
        string keyName,
        int keyCode,
        char? keyChar = null,
        string modifiers = "")
    {
        Timestamp = timestamp;
        EventType = eventType;
        KeyName = keyName;
        KeyCode = keyCode;
        KeyChar = keyChar;
        Modifiers = modifiers;
    }

    public string FormatKeyDisplay()
    {
        if (EventType == KeyEventType.KeyPress && KeyChar.HasValue)
        {
            char c = KeyChar.Value;
            if (char.IsControl(c))
            {
                return $"Kontrol (0x{(int)c:X2})";
            }

            return $"'{c}' (ASCII {(int)c})";
        }

        return string.IsNullOrWhiteSpace(Modifiers)
            ? KeyName
            : $"{Modifiers}+{KeyName}";
    }

    public string ToLogLine()
    {
        string timePart = Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff");
        string typePart = EventType.ToString().PadRight(8);
        string keyPart = FormatKeyDisplay();
        return $"[{timePart}] [{typePart}] Tuş: {keyPart} (Kod: {KeyCode})";
    }

    public override string ToString() => ToLogLine();
}
