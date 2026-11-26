using KeyEventLogger.Models;
using KeyEventLogger.Services;
using KeyEventLogger.Utils;

namespace KeyEventLogger;

public partial class MainForm : Form
{
    private readonly KeyEventLogManager _logManager = new();
    private readonly FileExportService _exportService = new();
    private bool _isWindowActive = true;

    public MainForm()
    {
        InitializeComponent();
        Icon = AppIconFactory.CreateApplicationIcon();
        WireControlEvents();
        WireKeyboardEvents();
        UpdateStatusIndicator();
    }

    private void WireControlEvents()
    {
        btnStart.Click += BtnStart_Click;
        btnStop.Click += BtnStop_Click;
        btnClear.Click += BtnClear_Click;
        btnSave.Click += BtnSave_Click;
        chkKeyDown.CheckedChanged += EventTypeFilter_CheckedChanged;
        chkKeyPress.CheckedChanged += EventTypeFilter_CheckedChanged;
        chkKeyUp.CheckedChanged += EventTypeFilter_CheckedChanged;
        chkDateFilter.CheckedChanged += ChkDateFilter_CheckedChanged;
        btnApplyFilter.Click += BtnApplyFilter_Click;
        btnResetFilter.Click += BtnResetFilter_Click;
    }

    private void ChkDateFilter_CheckedChanged(object? sender, EventArgs e)
    {
        bool enabled = chkDateFilter.Checked;
        dtpStart.Enabled = enabled;
        dtpEnd.Enabled = enabled;
        btnApplyFilter.Enabled = enabled;
        btnResetFilter.Enabled = enabled;

        if (enabled && _logManager.Records.Count > 0)
        {
            dtpStart.Value = _logManager.Records[0].Timestamp.AddSeconds(-1);
            dtpEnd.Value = _logManager.Records[^1].Timestamp.AddSeconds(1);
        }

        RefreshLogView();
        ActiveControl = null;
    }

    private void BtnApplyFilter_Click(object? sender, EventArgs e)
    {
        if (dtpStart.Value > dtpEnd.Value)
        {
            MessageBox.Show(
                "Başlangıç tarihi/saati, bitiş tarihinden/saatinden büyük olamaz.",
                "Geçersiz Tarih Aralığı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        RefreshLogView();
        ActiveControl = null;
    }

    private void BtnResetFilter_Click(object? sender, EventArgs e)
    {
        chkDateFilter.Checked = false;
        dtpStart.Value = DateTime.Now.AddMinutes(-10);
        dtpEnd.Value = DateTime.Now.AddMinutes(10);
        RefreshLogView();
        ActiveControl = null;
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        var recordsToSave = GetCurrentlyVisibleRecords();
        if (recordsToSave.Count == 0)
        {
            MessageBox.Show(
                "Kaydedilecek klavye olayı bulunamadı. Önce 'Başlat' butonuna basıp birkaç tuşa basın.",
                "Kayıt Yok",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Klavye Olay Kayıtlarını Kaydet",
            Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*",
            DefaultExt = "txt",
            AddExtension = true,
            FileName = $"key_events_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            var stats = _logManager.GetStatistics(recordsToSave);
            bool isFiltered = recordsToSave.Count != _logManager.Records.Count;
            _exportService.ExportToTxt(dialog.FileName, recordsToSave, stats, isFiltered);

            MessageBox.Show(
                $"{recordsToSave.Count} adet kayıt başarıyla kaydedildi:\n{dialog.FileName}",
                "Kayıt Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (UnauthorizedAccessException ex)
        {
            MessageBox.Show(
                $"Seçilen konuma yazma izni yok:\n{ex.Message}",
                "Erişim Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (IOException ex)
        {
            MessageBox.Show(
                $"Dosya yazılırken G/Ç hatası oluştu:\n{ex.Message}",
                "Dosya Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Beklenmeyen bir hata oluştu:\n{ex.Message}",
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            ActiveControl = null;
        }
    }

    private IReadOnlyList<KeyEventRecord> GetCurrentlyVisibleRecords()
    {
        DateTime? start = chkDateFilter.Checked ? dtpStart.Value : null;
        DateTime? end = chkDateFilter.Checked ? dtpEnd.Value : null;

        return _logManager.GetFilteredRecords(
            startTime: start,
            endTime: end,
            includeKeyDown: chkKeyDown.Checked,
            includeKeyPress: chkKeyPress.Checked,
            includeKeyUp: chkKeyUp.Checked);
    }

    private void EventTypeFilter_CheckedChanged(object? sender, EventArgs e)
    {
        RefreshLogView();
        ActiveControl = null;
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
        UpdateStatisticsPanel(Array.Empty<KeyEventRecord>());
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

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (_logManager.IsRecording && _isWindowActive && ActiveControl is not DateTimePicker)
        {
            Keys keyCode = keyData & Keys.KeyCode;

            // Prevent Tab or arrow keys from moving focus away during recording
            if (keyCode is Keys.Tab or Keys.Up or Keys.Down or Keys.Left or Keys.Right)
            {
                MainForm_KeyDown(this, new KeyEventArgs(keyData));
                return true;
            }

            // Prevent Space/Enter from re-triggering a focused Button or CheckBox
            if (keyCode is Keys.Space or Keys.Enter && ActiveControl is Button or CheckBox)
            {
                ActiveControl = null;
            }
        }

        return base.ProcessCmdKey(ref msg, keyData);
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

        bool inDateRange = !chkDateFilter.Checked ||
            (record.Timestamp >= dtpStart.Value && record.Timestamp <= dtpEnd.Value);

        if (ShouldDisplayEventType(record.EventType) && inDateRange)
        {
            AppendColoredRecord(record);
            rtbLog.ScrollToCaret();
        }

        var visible = GetCurrentlyVisibleRecords();
        UpdateRecordCountLabel(visible.Count);
        UpdateStatisticsPanel(visible);
    }

    private bool ShouldDisplayEventType(KeyEventType eventType) => eventType switch
    {
        KeyEventType.KeyDown => chkKeyDown.Checked,
        KeyEventType.KeyPress => chkKeyPress.Checked,
        KeyEventType.KeyUp => chkKeyUp.Checked,
        _ => true
    };

    private void RefreshLogView()
    {
        rtbLog.SuspendLayout();
        rtbLog.Clear();

        var records = GetCurrentlyVisibleRecords();

        foreach (var record in records)
        {
            AppendColoredRecord(record);
        }

        rtbLog.ScrollToCaret();
        rtbLog.ResumeLayout();
        UpdateRecordCountLabel(records.Count);
        UpdateStatisticsPanel(records);
    }

    private void UpdateStatisticsPanel(IReadOnlyList<KeyEventRecord> records)
    {
        var stats = _logManager.GetStatistics(records);

        lblTotalEventsVal.Text = stats.TotalEvents.ToString();
        lblKeyDownVal.Text = stats.KeyDownCount.ToString();
        lblUniqueKeysVal.Text = stats.UniqueKeyCount.ToString();
        lblLastKeyVal.Text = stats.LastKeyName.Length > 10
            ? stats.LastKeyName[..10] + "…"
            : stats.LastKeyName;

        lvTopKeys.BeginUpdate();
        lvTopKeys.Items.Clear();
        for (int i = 0; i < stats.TopKeys.Count; i++)
        {
            var item = stats.TopKeys[i];
            var lvi = new ListViewItem((i + 1).ToString());
            lvi.SubItems.Add(item.KeyName);
            lvi.SubItems.Add(item.Count.ToString());
            lvi.SubItems.Add($"%{item.Percentage:F1}");
            lvTopKeys.Items.Add(lvi);
        }
        lvTopKeys.EndUpdate();
    }

    private void AppendColoredRecord(KeyEventRecord record)
    {
        string timeText = $"[{record.Timestamp:yyyy-MM-dd HH:mm:ss.fff}] ";
        string typeText = $"[{record.EventType.ToString().PadRight(8)}] ";
        string detailText = $"Tuş: {record.FormatKeyDisplay()} (Kod: {record.KeyCode}){Environment.NewLine}";

        AppendStyledSegment(timeText, Color.FromArgb(148, 163, 184));
        AppendStyledSegment(typeText, GetEventTypeColor(record.EventType));
        AppendStyledSegment(detailText, Color.FromArgb(241, 245, 249));
    }

    private void AppendStyledSegment(string text, Color color)
    {
        rtbLog.SelectionStart = rtbLog.TextLength;
        rtbLog.SelectionLength = 0;
        rtbLog.SelectionColor = color;
        rtbLog.AppendText(text);
        rtbLog.SelectionColor = rtbLog.ForeColor;
    }

    private static Color GetEventTypeColor(KeyEventType eventType) => eventType switch
    {
        KeyEventType.KeyDown => Color.FromArgb(56, 189, 248),
        KeyEventType.KeyPress => Color.FromArgb(74, 222, 128),
        KeyEventType.KeyUp => Color.FromArgb(251, 191, 36),
        _ => Color.White
    };

    private void UpdateRecordCountLabel(int? visibleCount = null)
    {
        int total = _logManager.Records.Count;
        int shown = visibleCount ?? _logManager.GetFilteredRecords(
            includeKeyDown: chkKeyDown.Checked,
            includeKeyPress: chkKeyPress.Checked,
            includeKeyUp: chkKeyUp.Checked).Count;

        tsslRecordCount.Text = shown == total
            ? $"Kayıt: {total}"
            : $"Gösterilen: {shown} / Toplam: {total}";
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

    /// <summary>
    /// README dokumantasyonu icin uygulamanin farkli durumlarindan ekran goruntusu yakalar.
    /// </summary>
    public void CaptureDocumentationScreenshots(string outputDirectory)
    {
        Directory.CreateDirectory(outputDirectory);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        Location = new Point(-2000, -2000);
        Show();
        Application.DoEvents();

        // 1. Idle / Stopped state
        SaveFormBitmap(Path.Combine(outputDirectory, "screenshot-idle.png"));

        // 2. Active recording state with sample keyboard events
        _logManager.Start();
        UpdateStatusIndicator();

        DateTime baseTime = new(2026, 11, 26, 18, 30, 0, 120);
        (string KeyName, int KeyCode, char? KeyChar, string Modifiers, int OffsetMs)[] sampleInputs =
        {
            ("Y", 89, 'Y', "Shift", 0),
            ("M", 77, 'M', "Shift", 180),
            ("H", 72, 'H', "Shift", 340),
            ("D2", 50, '2', "", 520),
            ("D1", 49, '1', "", 680),
            ("D9", 57, '9', "", 840),
            ("Space", 32, ' ', "", 1050),
            ("K", 75, 'k', "", 1240),
            ("E", 69, 'e', "", 1400),
            ("Y", 89, 'y', "", 1560),
            ("Space", 32, ' ', "", 1720),
            ("E", 69, 'e', "", 1900),
            ("V", 86, 'v', "", 2080),
            ("E", 69, 'e', "", 2240),
            ("N", 78, 'n', "", 2400),
            ("T", 84, 't', "", 2560),
            ("S", 83, null, "Ctrl", 2850),
            ("Return", 13, '\r', "", 3100)
        };

        foreach (var item in sampleInputs)
        {
            DateTime tDown = baseTime.AddMilliseconds(item.OffsetMs);
            RecordEvent(new KeyEventRecord(tDown, KeyEventType.KeyDown, item.KeyName, item.KeyCode, null, item.Modifiers));
            if (item.KeyChar.HasValue)
            {
                RecordEvent(new KeyEventRecord(tDown.AddMilliseconds(12), KeyEventType.KeyPress, item.KeyName, item.KeyChar.Value, item.KeyChar.Value));
            }
            RecordEvent(new KeyEventRecord(tDown.AddMilliseconds(65), KeyEventType.KeyUp, item.KeyName, item.KeyCode, null, item.Modifiers));
        }

        RefreshLogView();
        rtbLog.SelectionStart = 0;
        rtbLog.ScrollToCaret();
        Application.DoEvents();
        SaveFormBitmap(Path.Combine(outputDirectory, "screenshot-recording.png"));

        // 3. Date/Time range filter active
        chkDateFilter.Checked = true;
        dtpStart.Value = baseTime.AddMilliseconds(1000);
        dtpEnd.Value = baseTime.AddMilliseconds(2600);
        RefreshLogView();
        rtbLog.SelectionStart = 0;
        rtbLog.ScrollToCaret();
        Application.DoEvents();
        SaveFormBitmap(Path.Combine(outputDirectory, "screenshot-filtered.png"));

        Close();
    }

    private void SaveFormBitmap(string path)
    {
        Refresh();
        using var bitmap = new Bitmap(Width, Height);
        DrawToBitmap(bitmap, new Rectangle(0, 0, Width, Height));
        bitmap.Save(path, System.Drawing.Imaging.ImageFormat.Png);
    }
}
