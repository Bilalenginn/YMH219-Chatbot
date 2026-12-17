# YMH219-Chatbot — LLM ile Sohbet Botu

Windows Forms ve C# ile geliştirilmiş, bilgisayarda yerel olarak çalışan bir büyük dil modeline (LLM) bağlanıp kullanıcıyla sohbet eden bir masaüstü uygulaması. Konuşma geçmişi tutulduğu için bot önceki mesajların bağlamını hatırlar. Nesne Tabanlı Programlama (YMH219) dersi ek uygulama ödevi kapsamında hazırlanmıştır.

**Öğrenci:** Bilal Engin

## Model Tercihi

Uygulama **yerel model** kullanır: [Ollama](https://ollama.com) üzerinden çalışan, ücretsiz `qwen2.5:7b` modeli (varsayılan). Ollama'da yüklü olan herhangi bir model arayüzden seçilebilir.

Bulut API'si kullanılmadığı için **API anahtarı gerekmez** ve kaynak kodda herhangi bir gizli bilgi yoktur. (İleride bulut API'si eklenirse anahtar dosyaları `.gitignore` ile zaten hariç tutulmaktadır.)

## Kullanılan Teknolojiler

- **C# / .NET 8** (`net8.0-windows`)
- **Windows Forms** — arayüz
- **HttpClient** — Ollama REST API'sine `POST /api/chat` ve `GET /api/tags` istekleri
- **System.Text.Json** — istek/yanıt gövdelerinin serileştirilmesi ve geçmişin JSON dosyasına kaydedilmesi
- **async/await** — istekler sırasında arayüz donmaz
- **Ollama** — yerel LLM sunucusu (`http://localhost:11434`)

Ek NuGet paketi kullanılmamıştır; `HttpClient`, `System.Net.Http.Json` ve `System.Text.Json` .NET ile birlikte gelir.

## Proje Yapısı

```
YMH219-Chatbot/
├── YMH219-Chatbot.sln
├── ChatbotApp/
│   ├── Program.cs                    # Giriş noktası
│   ├── AnaForm.cs                    # Arayüz olayları (yalnızca kullanıcı etkileşimi)
│   ├── AnaForm.Designer.cs           # Form kontrolleri
│   ├── Models/
│   │   ├── ChatMesaji.cs             # Tek bir mesaj (rol + içerik)
│   │   └── OllamaModelleri.cs        # Ollama istek/yanıt sınıfları
│   └── Services/
│       ├── ChatServisi.cs            # Sohbet mantığı, HTTP istekleri, geçmiş yönetimi
│       └── ChatServisiException.cs   # Kullanıcıya gösterilecek hatalar için özel istisna
└── docs/screenshots/
```

### Tasarım

- **`ChatServisi`** sohbetle ilgili her şeyi kapsüller: `HttpClient`, konuşma geçmişi (`List<ChatMesaji>`), sistem talimatı ve model adı. Geçmiş dışarıya yalnızca `IReadOnlyList` olarak açılır.
- Her istekte *sistem talimatı + tüm geçmiş* modele gönderilir; böylece bot bağlamı korur.
- Teknik hatalar (`HttpRequestException`, zaman aşımı, `JsonException` vb.) servis içinde `ChatServisiException`'a çevrilir; arayüz yalnızca bu istisnayı yakalayıp anlaşılır bir mesaj gösterir.
- İstek başarısız olursa kullanıcının mesajı geçmişten geri alınır (bağlam bozulmaz) ve mesaj kutusuna geri yazılır (kaybolmaz).
- `AnaForm` iş mantığı içermez; yalnızca servisi çağırır ve sonucu gösterir.

## Kurulum ve Çalıştırma

1. **Ollama'yı kurun:** https://ollama.com/download
2. **Bir model indirin** (terminalde):
   ```
   ollama pull qwen2.5:7b
   ```
   Daha zayıf bilgisayarlar için daha küçük bir model de kullanılabilir (ör. `ollama pull qwen2.5:1.5b`).
3. **Ollama'nın çalıştığından emin olun.** Ollama uygulaması açıkken sunucu arka planda çalışır; değilse:
   ```
   ollama serve
   ```
4. **Projeyi çalıştırın:**
   - Visual Studio 2022 ile `YMH219-Chatbot.sln` dosyasını açıp **F5**'e basın, **veya**
   - Terminalde:
     ```
     dotnet run --project ChatbotApp
     ```

Gereksinim: Windows, .NET 8 SDK.

## Özellikler

- Mesaj yazıp gönderme (**Enter** gönderir, **Shift+Enter** yeni satır), bot yanıtının renkli ve zaman damgalı gösterimi
- **Konuşma geçmişi / bağlam yönetimi:** bot önceki mesajları hatırlar
- **Model seçimi:** Ollama'da yüklü modeller açılır listeden seçilir (**Yenile** ile liste güncellenir)
- **Sistem talimatı:** botun rolü arayüzden değiştirilebilir (varsayılan: Türkçe konuşan ders asistanı)
- **Geçmişi temizleme** (onay sorularak)
- **Geçmişi kaydetme / yükleme:** konuşma JSON dosyası olarak saklanır ve tekrar açılabilir
- **Kaydedilmemiş sohbet uyarısı:** pencere kapatılırken kaydedilmemiş bir konuşma varsa kaydetmek isteyip istemediğiniz sorulur
- **Sağ tık menüsü:** sohbetten seçili metni kopyalama, tümünü seçme ve botun son cevabını tek tıkla panoya kopyalama
- **Hata yönetimi:** Ollama kapalıysa, model yüklü değilse, zaman aşımı olursa veya yanıt çözümlenemezse anlaşılır bir mesaj gösterilir (sunucunun döndürdüğü hata metni de gösterilir); uygulama çökmez
- Yanıt beklenirken butonlar devre dışı kalır ve durum çubuğunda bilgi gösterilir

## Ekran Görüntüleri

**Sohbet — bot ikinci soruda kullanıcının adını hatırlıyor (bağlam korunuyor):**

![Sohbet ekranı](docs/screenshots/sohbet.png)

**Hata durumu — Ollama sunucusuna ulaşılamadığında:**

![Hata ekranı](docs/screenshots/hata.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Yanıtlar **akış (stream) olmadan** tek parça alınır; uzun yanıtlarda bir süre beklemek gerekir.
- Yerel modelin hızı ve kalitesi bilgisayarın donanımına (RAM/GPU) bağlıdır; ilk istekte model belleğe yüklendiği için gecikme olabilir. İstek zaman aşımı 3 dakikadır.
- Geçmiş uzadıkça her istekte gönderilen veri büyür; çok uzun sohbetlerde modelin bağlam penceresi aşılabilir. Bu durumda **Geçmişi Temizle** kullanılmalıdır.
- Markdown (ör. kod blokları) biçimlendirilmeden düz metin olarak gösterilir.
- Sunucu adresi kodda `http://localhost:11434` olarak sabittir.

Olası geliştirmeler: yanıtları akış (streaming) ile kelime kelime gösterme, Markdown render, bulut API desteği (anahtar ortam değişkeninden okunarak), uzun geçmişi otomatik özetleme.

> Uygulama yalnızca yasal ve eğitsel amaçla kullanılmak üzere geliştirilmiştir.
