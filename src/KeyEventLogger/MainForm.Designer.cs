#nullable enable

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
    private Panel pnlStatsContainer = null!;
    private Label lblStatsHeader = null!;
    private Label lblTotalEventsVal = null!;
    private Label lblKeyDownVal = null!;
    private Label lblUniqueKeysVal = null!;
    private Label lblLastKeyVal = null!;
    private Label lblTopKeysHeader = null!;
    private ListView lvTopKeys = null!;

    private Panel pnlLogContainer = null!;
    private Label lblLogHeader = null!;
    private Panel pnlFilter = null!;
    private CheckBox chkDateFilter = null!;
    private DateTimePicker dtpStart = null!;
    private Label lblFilterTo = null!;
    private DateTimePicker dtpEnd = null!;
    private Button btnApplyFilter = null!;
    private Button btnResetFilter = null!;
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

        var pnlBadgeHost = new Panel
        {
            Dock = DockStyle.Right,
            Width = 220,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 8, 4, 8)
        };

        lblStatusBadge = new Label
        {
            Text = "●  KAYIT DURDURULDU",
            ForeColor = Color.White,
            BackColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };
        pnlBadgeHost.Controls.Add(lblStatusBadge);

        pnlHeader.Controls.Add(pnlBadgeHost);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSubtitle);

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

        pnlFilter = new Panel
        {
            Dock = DockStyle.Top,
            Height = 42,
            BackColor = Color.FromArgb(248, 250, 252),
            Padding = new Padding(8, 6, 8, 6)
        };

        chkDateFilter = new CheckBox
        {
            Text = "Tarih/Saat Filtresi:",
            AutoSize = true,
            Location = new Point(8, 11),
            ForeColor = Color.FromArgb(30, 41, 59),
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            TabStop = false
        };

        dtpStart = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd.MM.yyyy HH:mm:ss",
            Width = 152,
            Location = new Point(142, 8),
            Font = new Font("Segoe UI", 8.5F),
            Enabled = false,
            Value = DateTime.Now.AddMinutes(-10),
            TabStop = false
        };

        lblFilterTo = new Label
        {
            Text = "—",
            AutoSize = true,
            Location = new Point(299, 11),
            ForeColor = Color.FromArgb(100, 116, 139)
        };

        dtpEnd = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd.MM.yyyy HH:mm:ss",
            Width = 152,
            Location = new Point(318, 8),
            Font = new Font("Segoe UI", 8.5F),
            Enabled = false,
            Value = DateTime.Now.AddMinutes(10),
            TabStop = false
        };

        btnApplyFilter = new Button
        {
            Text = "Filtrele",
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold),
            Size = new Size(72, 26),
            Location = new Point(480, 7),
            Enabled = false,
            Cursor = Cursors.Hand,
            TabStop = false
        };
        btnApplyFilter.FlatAppearance.BorderSize = 0;

        btnResetFilter = new Button
        {
            Text = "Sıfırla",
            BackColor = Color.FromArgb(148, 163, 184),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold),
            Size = new Size(68, 26),
            Location = new Point(558, 7),
            Enabled = false,
            Cursor = Cursors.Hand,
            TabStop = false
        };
        btnResetFilter.FlatAppearance.BorderSize = 0;

        pnlFilter.Controls.AddRange(new Control[]
        {
            chkDateFilter, dtpStart, lblFilterTo, dtpEnd, btnApplyFilter, btnResetFilter
        });

        pnlLogContainer.Controls.Add(rtbLog);
        pnlLogContainer.Controls.Add(pnlFilter);
        pnlLogContainer.Controls.Add(lblLogHeader);

        // Right statistics panel
        pnlStatsContainer = new Panel
        {
            Dock = DockStyle.Right,
            Width = 310,
            BackColor = Color.White,
            Padding = new Padding(14)
        };

        lblStatsHeader = new Label
        {
            Text = "Canlı Tuş İstatistikleri",
            Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Dock = DockStyle.Top,
            Height = 28
        };

        var pnlCards = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 148,
            ColumnCount = 2,
            RowCount = 2,
            Padding = new Padding(0, 4, 0, 8)
        };
        pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pnlCards.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        pnlCards.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        pnlCards.Controls.Add(CreateStatCard("Toplam Olay", out lblTotalEventsVal, Color.FromArgb(37, 99, 235)), 0, 0);
        pnlCards.Controls.Add(CreateStatCard("Tuş Basımı", out lblKeyDownVal, Color.FromArgb(16, 185, 129)), 1, 0);
        pnlCards.Controls.Add(CreateStatCard("Benzersiz Tuş", out lblUniqueKeysVal, Color.FromArgb(124, 58, 237)), 0, 1);
        pnlCards.Controls.Add(CreateStatCard("Son Tuş", out lblLastKeyVal, Color.FromArgb(217, 119, 6)), 1, 1);

        lblTopKeysHeader = new Label
        {
            Text = "En Sık Kullanılan Tuşlar",
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85),
            Dock = DockStyle.Top,
            Height = 28,
            TextAlign = ContentAlignment.BottomLeft,
            Padding = new Padding(0, 0, 0, 4)
        };

        lvTopKeys = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            HeaderStyle = ColumnHeaderStyle.Nonclickable,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 9F),
            TabStop = false
        };
        lvTopKeys.Columns.Add("#", 34, HorizontalAlignment.Center);
        lvTopKeys.Columns.Add("Tuş", 112, HorizontalAlignment.Left);
        lvTopKeys.Columns.Add("Adet", 60, HorizontalAlignment.Right);
        lvTopKeys.Columns.Add("Oran", 68, HorizontalAlignment.Right);

        pnlStatsContainer.Controls.Add(lvTopKeys);
        pnlStatsContainer.Controls.Add(lblTopKeysHeader);
        pnlStatsContainer.Controls.Add(pnlCards);
        pnlStatsContainer.Controls.Add(lblStatsHeader);

        var pnlSpacer = new Panel
        {
            Dock = DockStyle.Right,
            Width = 12,
            BackColor = Color.FromArgb(241, 245, 249)
        };

        pnlMain.Controls.Add(pnlLogContainer);
        pnlMain.Controls.Add(pnlSpacer);
        pnlMain.Controls.Add(pnlStatsContainer);

        Controls.Add(pnlMain);
        Controls.Add(pnlToolbar);
        Controls.Add(pnlSecurityBanner);
        Controls.Add(pnlHeader);
        Controls.Add(statusStrip);

        ResumeLayout(false);
        PerformLayout();
    }

    private static Panel CreateStatCard(string title, out Label valueLabel, Color accentColor)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(3),
            BackColor = Color.FromArgb(248, 250, 252),
            Padding = new Padding(8, 6, 8, 6)
        };

        var lblTitleText = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 18,
            ForeColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI", 8F, FontStyle.Regular)
        };

        valueLabel = new Label
        {
            Text = title == "Son Tuş" ? "-" : "0",
            Dock = DockStyle.Fill,
            ForeColor = accentColor,
            Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        card.Controls.Add(valueLabel);
        card.Controls.Add(lblTitleText);
        return card;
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
