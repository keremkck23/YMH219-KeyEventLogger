using KeyEventLogger.Services;

namespace KeyEventLogger;

public partial class MainForm : Form
{
    private readonly KeyEventLogManager _logManager = new();
    private readonly FileExportService _exportService = new();

    public MainForm()
    {
        InitializeComponent();
        UpdateStatusIndicator();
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
