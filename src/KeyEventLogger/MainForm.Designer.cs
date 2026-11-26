namespace KeyEventLogger;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblStatusBadge = null!;

    private Panel pnlSecurityBanner = null!;
    private Label lblSecurityNotice = null!;

    private Panel pnlToolbar = null!;
    private Button btnStart = null!;
    private Button btnStop = null!;
    private Button btnClear = null!;
    private Button btnSave = null!;
    private CheckBox chkKeyDown = null!;
    private CheckBox chkKeyPress = null!;
    private CheckBox chkKeyUp = null!;

    private Panel pnlMain = null!;
    private Panel pnlLogContainer = null!;
    private Label lblLogHeader = null!;
    private RichTextBox rtbLog = null!;

    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel tsslRecordingState = null!;
    private ToolStripStatusLabel tsslFocusState = null!;
    private ToolStripStatusLabel tsslRecordCount = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        Text = "YMH219 — KeyEventLogger (Pencere Odaklı Klavye Olay Kaydedici)";
        ClientSize = new Size(1120, 700);
        MinimumSize = new Size(960, 620);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(241, 245, 249);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        KeyPreview = true;

        // Header panel
        pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 72,
            BackColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(20, 12, 20, 12)
        };

        lblTitle = new Label
        {
            Text = "KeyEventLogger",
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 10)
        };

        lblSubtitle = new Label
        {
            Text = "YMH219 Nesne Tabanlı Programlama · Pencere Odaklı Klavye Olay İzleyici",
            ForeColor = Color.FromArgb(148, 163, 184),
            Font = new Font("Segoe UI", 9F),
            AutoSize = true,
            Location = new Point(22, 42)
        };

        lblStatusBadge = new Label
        {
            Text = "●  KAYIT DURDURULDU",
            ForeColor = Color.White,
            BackColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            AutoSize = false,
            Size = new Size(195, 34),
            TextAlign = ContentAlignment.MiddleCenter,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(ClientSize.Width - 215, 19)
        };

        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Controls.Add(lblStatusBadge);

        // Security notice banner
        pnlSecurityBanner = new Panel
        {
            Dock = DockStyle.Top,
            Height = 32,
            BackColor = Color.FromArgb(239, 246, 255),
            Padding = new Padding(20, 6, 20, 6)
        };

        lblSecurityNotice = new Label
        {
            Text = "Güvenlik Sınırı: Bu uygulama yalnızca kendi penceresi aktifken tuş olaylarını yakalar; global klavye hook, arka plan veya ağ aktarımı içermez.",
            ForeColor = Color.FromArgb(30, 64, 175),
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        pnlSecurityBanner.Controls.Add(lblSecurityNotice);

        // Toolbar
        pnlToolbar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = Color.White,
            Padding = new Padding(16, 10, 16, 10)
        };

        btnStart = CreateToolbarButton("▶  Başlat", Color.FromArgb(16, 185, 129), new Point(20, 10), 110);
        btnStop = CreateToolbarButton("■  Durdur", Color.FromArgb(239, 68, 68), new Point(140, 10), 110);
        btnStop.Enabled = false;
        btnClear = CreateToolbarButton("Temizle", Color.FromArgb(100, 116, 139), new Point(260, 10), 100);
        btnSave = CreateToolbarButton(".txt Kaydet", Color.FromArgb(37, 99, 235), new Point(370, 10), 120);

        chkKeyDown = new CheckBox
        {
            Text = "KeyDown",
            Checked = true,
            AutoSize = true,
            Location = new Point(520, 18),
            ForeColor = Color.FromArgb(30, 41, 59),
            TabStop = false
        };
        chkKeyPress = new CheckBox
        {
            Text = "KeyPress",
            Checked = true,
            AutoSize = true,
            Location = new Point(615, 18),
            ForeColor = Color.FromArgb(30, 41, 59),
            TabStop = false
        };
        chkKeyUp = new CheckBox
        {
            Text = "KeyUp",
            Checked = true,
            AutoSize = true,
            Location = new Point(710, 18),
            ForeColor = Color.FromArgb(30, 41, 59),
            TabStop = false
        };

        pnlToolbar.Controls.AddRange(new Control[]
        {
            btnStart, btnStop, btnClear, btnSave, chkKeyDown, chkKeyPress, chkKeyUp
        });

        // Status strip
        statusStrip = new StatusStrip
        {
            BackColor = Color.FromArgb(226, 232, 240),
            SizingGrip = false
        };

        tsslRecordingState = new ToolStripStatusLabel("Durum: Durduruldu")
        {
            BorderSides = ToolStripStatusLabelBorderSides.Right,
            Padding = new Padding(6, 0, 12, 0)
        };
        tsslFocusState = new ToolStripStatusLabel("Pencere: Aktif")
        {
            BorderSides = ToolStripStatusLabelBorderSides.Right,
            Padding = new Padding(12, 0, 12, 0)
        };
        tsslRecordCount = new ToolStripStatusLabel("Kayıt: 0")
        {
            Spring = true,
            TextAlign = ContentAlignment.MiddleRight,
            Padding = new Padding(0, 0, 12, 0)
        };

        statusStrip.Items.AddRange(new ToolStripItem[]
        {
            tsslRecordingState, tsslFocusState, tsslRecordCount
        });

        // Main area
        pnlMain = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16, 12, 16, 12)
        };

        pnlLogContainer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12)
        };

        lblLogHeader = new Label
        {
            Text = "Klavye Olay Kayıtları",
            Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Dock = DockStyle.Top,
            Height = 28
        };

        rtbLog = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(15, 23, 42),
            ForeColor = Color.FromArgb(226, 232, 240),
            Font = new Font("Consolas", 10F, FontStyle.Regular),
            WordWrap = false,
            ScrollBars = RichTextBoxScrollBars.Both,
            TabStop = false
        };

        pnlLogContainer.Controls.Add(rtbLog);
        pnlLogContainer.Controls.Add(lblLogHeader);
        pnlMain.Controls.Add(pnlLogContainer);

        Controls.Add(pnlMain);
        Controls.Add(pnlToolbar);
        Controls.Add(pnlSecurityBanner);
        Controls.Add(pnlHeader);
        Controls.Add(statusStrip);

        ResumeLayout(false);
        PerformLayout();
    }

    private static Button CreateToolbarButton(string text, Color backColor, Point location, int width)
    {
        var btn = new Button
        {
            Text = text,
            BackColor = backColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            Size = new Size(width, 36),
            Location = location,
            Cursor = Cursors.Hand,
            TabStop = false
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }
}
