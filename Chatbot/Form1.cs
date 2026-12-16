namespace Chatbot;

public partial class Form1 : Form
{
    private readonly ChatServisi servis = new();
    private readonly CancellationTokenSource oturum = new();

    public Form1() => InitializeComponent();

    private async void GonderTiklandi(object? sender, EventArgs e)
    {
        string metin = girdi.Text.Trim();
        if (metin.Length == 0)
        {
            DurumGoster("Bir mesaj yazın.", hata: true);
            girdi.Focus();
            return;
        }

        girdi.ReadOnly = true;
        gonder.Enabled = temizle.Enabled = false;
        DurumGoster("Yanıt hazırlanıyor…");

        try
        {
            string cevap = await servis.GonderAsync(metin, oturum.Token);
            if (IsDisposed)
                return;

            SohbeteEkle("Siz", metin, Color.FromArgb(32, 77, 133));
            SohbeteEkle("Bot", cevap, Color.FromArgb(38, 104, 77));
            girdi.Clear();
            DurumGoster("Yanıt alındı.");
        }
        catch (InvalidOperationException hata)
        {
            if (!IsDisposed)
                DurumGoster(hata.Message, hata: true);
        }
        catch (OperationCanceledException) when (IsDisposed || oturum.IsCancellationRequested)
        {
        }
        finally
        {
            if (!IsDisposed)
            {
                girdi.ReadOnly = false;
                gonder.Enabled = temizle.Enabled = true;
                girdi.Focus();
            }
        }
    }

    private void SohbeteEkle(string yazar, string mesaj, Color renk)
    {
        sohbet.SelectionStart = sohbet.TextLength;
        sohbet.SelectionColor = renk;
        sohbet.AppendText(yazar + Environment.NewLine);
        sohbet.SelectionColor = ForeColor;
        sohbet.AppendText(mesaj + Environment.NewLine + Environment.NewLine);
        sohbet.ScrollToCaret();
    }

    private void DurumGoster(string metin, bool hata = false)
    {
        durum.Text = metin;
        durum.ForeColor = hata ? Color.FromArgb(156, 35, 47) : Color.FromArgb(56, 76, 97);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        oturum.Cancel();
        oturum.Dispose();
        base.OnFormClosed(e);
    }
}
