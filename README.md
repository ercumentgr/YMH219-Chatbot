# YMH219-Chatbot · Yerel Sohbet Botu

YMH 219 için hazırlanan Windows Forms uygulaması, Ollama üzerinden yerel bir dil modeliyle sohbet eder. Model, oturumdaki önceki mesajları kullanarak takip sorularını yanıtlayabilir.

## Kullanılan teknolojiler

C#, .NET 9, Windows Forms, `HttpClient`, `async/await` ve `System.Text.Json`. Ek NuGet paketi gerekmez. Uygulama [Ollama sohbet API'sine](https://docs.ollama.com/api/chat) JSON ile POST gönderir. Varsayılan [Qwen2.5 1.5B modeli](https://ollama.com/library/qwen2.5:1.5b) bilgisayarda çalışır ve API anahtarı gerektirmez.

## Kurulum ve çalıştırma

1. Windows'a .NET 9 SDK ve [Ollama](https://ollama.com/download/windows) kurun.
2. Ollama'yı açın. Ollama arka planda çalışmıyorsa ayrı bir terminalde `ollama serve` komutunu çalıştırın. Uygulama `127.0.0.1:11434` adresini kullanır.
3. Modeli indirin ve depo kökünden uygulamayı çalıştırın.

```powershell
ollama pull qwen2.5:1.5b
dotnet run --project Chatbot/Chatbot.csproj
```

Visual Studio 2022 17.12 veya üstünde **.NET masaüstü geliştirme** iş yüküyle `YMH219-Chatbot.sln` dosyasını açıp F5'e de basabilirsiniz.

## Temel özellikler

- Mesajı **Gönder** düğmesiyle veya **Ctrl+Enter** ile gönderme.
- Son sekiz tamamlanmış soru-cevap çiftini yeni isteklerle modele iletme.
- **Yeni sohbet** ile hem ekrandaki konuşmayı hem model bağlamını temizleme.
- Bağlantı hatası, eksik model, zaman aşımı veya geçersiz yanıtta açıklama gösterme. Hatalı bir istekten sonra yazılan mesaj korunur.

## Ekran görüntüleri

![Modelin önceki mesajdaki adı hatırladığı iki turlu sohbet](docs/sohbet.png)

![Ollama kapalıyken gösterilen bağlantı hatası](docs/baglanti-hatasi.png)

## Bilinen sınırlamalar ve geliştirme notları

Sohbet uygulama açıkken bellekte tutulur. İlk model indirme işlemi internet gerektirir. Yanıt süresi donanıma ve konuşmanın uzunluğuna bağlıdır. Modelin bağlam penceresi sınırlıdır ve küçük model hatalı yanıt verebilir. `ChatServisi` HTTP isteklerini ve konuşma bağlamını, form ise kullanıcı etkileşimini yönetir.

## Öğrenci

Ercüment Gür · 220542007
