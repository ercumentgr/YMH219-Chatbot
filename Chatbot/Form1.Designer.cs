namespace Chatbot;

partial class Form1
{
    private readonly RichTextBox sohbet = new()
    {
        AccessibleName = "Sohbet", Dock = DockStyle.Fill, ReadOnly = true,
        BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, DetectUrls = false
    };
    private readonly TextBox girdi = new()
    {
        AccessibleName = "Mesaj", Dock = DockStyle.Fill, Multiline = true,
        ScrollBars = ScrollBars.Vertical, MaxLength = ChatServisi.MesajSiniri
    };
    private readonly Button gonder = new()
    {
        Text = "Gönder", Width = 104, Height = 35, FlatStyle = FlatStyle.Flat,
        BackColor = Color.FromArgb(32, 77, 133), ForeColor = Color.White
    };
    private readonly Button temizle = new() { Text = "Yeni sohbet", AutoSize = true, Height = 35 };
    private readonly Label durum = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };

    private void InitializeComponent()
    {
        Text = "Yerel Sohbet Botu";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(850, 555);
        MinimumSize = new Size(670, 425);
        Font = new Font("Segoe UI", 11);
        AutoScaleMode = AutoScaleMode.Font;
        ForeColor = Color.FromArgb(23, 38, 54);
        BackColor = Color.FromArgb(240, 245, 251);

        var duzen = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, RowCount = 6, ColumnCount = 1, Padding = new Padding(23)
        };
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 29));
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 59));
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

        duzen.Controls.Add(new Label
        {
            Text = "Yerel Sohbet Botu", AutoSize = true, Font = new Font("Segoe UI", 22, FontStyle.Bold)
        }, 0, 0);
        duzen.Controls.Add(sohbet, 0, 1);
        duzen.Controls.Add(new Label { Text = "Mesaj", AutoSize = true, Margin = new Padding(3, 6, 0, 0) }, 0, 2);
        duzen.Controls.Add(girdi, 0, 3);
        var eylemler = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        eylemler.Controls.AddRange([gonder, temizle]);
        duzen.Controls.Add(eylemler, 0, 4);
        duzen.Controls.Add(durum, 0, 5);
        Controls.Add(duzen);

        gonder.Click += GonderTiklandi;
        temizle.Click += (_, _) =>
        {
            servis.Temizle();
            sohbet.Clear();
            girdi.Clear();
            DurumGoster("Yeni sohbet açıldı.");
            girdi.Focus();
        };
        girdi.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter && e.Control && gonder.Enabled)
            {
                e.SuppressKeyPress = true;
                gonder.PerformClick();
            }
        };
        DurumGoster($"Ollama  ·  {ChatServisi.Model}");
        ActiveControl = girdi;
    }
}
