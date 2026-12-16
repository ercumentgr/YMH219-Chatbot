using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Chatbot;

internal sealed class ChatServisi
{
    public const string Model = "qwen2.5:1.5b";
    public const int MesajSiniri = 1000;
    private const int GecmisSiniri = 16;

    private static readonly HttpClient Istemci = new(new SocketsHttpHandler { UseProxy = false })
    {
        BaseAddress = new Uri("http://127.0.0.1:11434/"),
        Timeout = TimeSpan.FromMinutes(2)
    };

    private readonly List<Mesaj> gecmis = [];
    private sealed record Mesaj(string Role, string Content);
    private sealed record SohbetYaniti(Mesaj? Message);

    public async Task<string> GonderAsync(string metin, CancellationToken token)
    {
        var kullanici = new Mesaj("user", metin);
        Mesaj[] mesajlar = [.. gecmis, kullanici];
        var istek = new { model = Model, messages = mesajlar, stream = false,
            options = new { num_ctx = 8192, num_predict = 256 } };

        try
        {
            using var yanit = await Istemci.PostAsJsonAsync("api/chat", istek, token);
            if (yanit.StatusCode == HttpStatusCode.NotFound)
                throw new InvalidOperationException($"Model bulunamadı. Terminalde ollama pull {Model} komutunu çalıştırın.");
            if (!yanit.IsSuccessStatusCode)
                throw new InvalidOperationException($"Ollama isteği tamamlayamadı (HTTP {(int)yanit.StatusCode}).");

            var veri = await yanit.Content.ReadFromJsonAsync<SohbetYaniti>(cancellationToken: token);
            if (veri?.Message is not { Role: "assistant" } bot || string.IsNullOrWhiteSpace(bot.Content))
                throw new InvalidOperationException("Ollama boş veya geçersiz yanıt verdi.");

            gecmis.Add(kullanici);
            gecmis.Add(bot);
            if (gecmis.Count > GecmisSiniri)
                gecmis.RemoveRange(0, gecmis.Count - GecmisSiniri);

            return bot.Content.Trim();
        }
        catch (HttpRequestException hata)
        {
            throw new InvalidOperationException("Ollama’ya bağlanılamadı. Ollama’yı açın veya ollama serve komutunu çalıştırın.", hata);
        }
        catch (OperationCanceledException hata) when (!token.IsCancellationRequested)
        {
            throw new InvalidOperationException("Yanıt zaman aşımına uğradı. Yeniden deneyin.", hata);
        }
        catch (JsonException hata)
        {
            throw new InvalidOperationException("Ollama’dan gelen yanıt okunamadı.", hata);
        }
    }

    public void Temizle() => gecmis.Clear();
}
