using KeyEventLogger.Models;
using KeyEventLogger.Services;

namespace KeyEventLogger;

public partial class MainForm : Form
{
    private readonly KeyEventLogManager _logManager = new();
    private readonly FileExportService _exportService = new();
    private bool _isWindowActive = true;

    public MainForm()
    {
        InitializeComponent();
        WireControlEvents();
        WireKeyboardEvents();
        UpdateStatusIndicator();
    }

    private void WireControlEvents()
    {
        btnStart.Click += BtnStart_Click;
        btnStop.Click += BtnStop_Click;
        btnClear.Click += BtnClear_Click;
    }

    private void BtnStart_Click(object? sender, EventArgs e)
    {
        _logManager.Start();
        UpdateStatusIndicator();
        ActiveControl = null;
    }

    private void BtnStop_Click(object? sender, EventArgs e)
    {
        _logManager.Stop();
        UpdateStatusIndicator();
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        if (_logManager.Records.Count == 0 && rtbLog.TextLength == 0)
        {
            return;
        }

        var result = MessageBox.Show(
            "Ekrandaki tüm klavye olay kayıtları silinecek. Devam etmek istiyor musunuz?",
            "Kayıtları Temizle",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
        {
            return;
        }

        _logManager.Clear();
        rtbLog.Clear();
        tsslRecordCount.Text = "Kayıt: 0";
        ActiveControl = null;
    }

    private void WireKeyboardEvents()
    {
        KeyDown += MainForm_KeyDown;
        KeyPress += MainForm_KeyPress;
        KeyUp += MainForm_KeyUp;
        Activated += MainForm_Activated;
        Deactivate += MainForm_Deactivate;
    }

    private void MainForm_Activated(object? sender, EventArgs e)
    {
        _isWindowActive = true;
        tsslFocusState.Text = "Pencere: Aktif (Dinlemeye Hazır)";
    }

    private void MainForm_Deactivate(object? sender, EventArgs e)
    {
        _isWindowActive = false;
        tsslFocusState.Text = "Pencere: Odak Dışı (Olay Yakalanmaz)";
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (!_logManager.IsRecording || !_isWindowActive)
        {
            return;
        }

        string modifiers = FormatModifiers(e.Modifiers);
        var record = new KeyEventRecord(
            timestamp: DateTime.Now,
            eventType: KeyEventType.KeyDown,
            keyName: e.KeyCode.ToString(),
            keyCode: (int)e.KeyCode,
            modifiers: modifiers);

        RecordEvent(record);
    }

    private void MainForm_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!_logManager.IsRecording || !_isWindowActive)
        {
            return;
        }

        string keyName = char.IsControl(e.KeyChar)
            ? $"Ctrl-0x{(int)e.KeyChar:X2}"
            : e.KeyChar.ToString();

        var record = new KeyEventRecord(
            timestamp: DateTime.Now,
            eventType: KeyEventType.KeyPress,
            keyName: keyName,
            keyCode: e.KeyChar,
            keyChar: e.KeyChar);

        RecordEvent(record);
    }

    private void MainForm_KeyUp(object? sender, KeyEventArgs e)
    {
        if (!_logManager.IsRecording || !_isWindowActive)
        {
            return;
        }

        string modifiers = FormatModifiers(e.Modifiers);
        var record = new KeyEventRecord(
            timestamp: DateTime.Now,
            eventType: KeyEventType.KeyUp,
            keyName: e.KeyCode.ToString(),
            keyCode: (int)e.KeyCode,
            modifiers: modifiers);

        RecordEvent(record);
    }

    private void RecordEvent(KeyEventRecord record)
    {
        _logManager.AddRecord(record);
        rtbLog.AppendText(record.ToLogLine() + Environment.NewLine);
        rtbLog.ScrollToCaret();
        tsslRecordCount.Text = $"Kayıt: {_logManager.Records.Count}";
    }

    private static string FormatModifiers(Keys modifiers)
    {
        var parts = new List<string>(3);
        if (modifiers.HasFlag(Keys.Control)) parts.Add("Ctrl");
        if (modifiers.HasFlag(Keys.Alt)) parts.Add("Alt");
        if (modifiers.HasFlag(Keys.Shift)) parts.Add("Shift");
        return string.Join("+", parts);
    }

    private void UpdateStatusIndicator()
    {
        if (_logManager.IsRecording)
        {
            lblStatusBadge.Text = "●  KAYIT AKTİF";
            lblStatusBadge.BackColor = Color.FromArgb(16, 185, 129);
            tsslRecordingState.Text = "Durum: Kayıt Aktif";
        }
        else
        {
            lblStatusBadge.Text = "●  KAYIT DURDURULDU";
            lblStatusBadge.BackColor = Color.FromArgb(100, 116, 139);
            tsslRecordingState.Text = "Durum: Durduruldu";
        }

        btnStart.Enabled = !_logManager.IsRecording;
        btnStop.Enabled = _logManager.IsRecording;
    }
}
