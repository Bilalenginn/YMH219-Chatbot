using System.Net.Http.Json;
using System.Text.Json;
using ChatbotApp.Models;

namespace ChatbotApp.Services
{
    /// <summary>
    /// Yerel Ollama sunucusu ile konuşan sohbet servisi.
    /// HTTP istekleri, JSON dönüşümü ve konuşma geçmişi (bağlam) bu sınıfta kapsüllenir;
    /// arayüz yalnızca public metotları kullanır.
    /// </summary>
    public class ChatServisi : IDisposable
    {
        public const string VarsayilanAdres = "http://localhost:11434";
        public const string VarsayilanSistemTalimati =
            "Sen Türkçe konuşan, yardımsever bir ders asistanısın. " +
            "Nesne Tabanlı Programlama ve C# konularında kısa, açık ve doğru cevaplar ver.";

        private static readonly JsonSerializerOptions DosyaJsonAyarlari = new() { WriteIndented = true };

        private readonly HttpClient _http;
        private readonly List<ChatMesaji> _gecmis = new();

        /// <summary>Kullanılacak model adı (ör. qwen2.5:7b).</summary>
        public string Model { get; set; }

        /// <summary>Bota verilen rol/sistem talimatı. Her istekte geçmişin başına eklenir.</summary>
        public string SistemTalimati { get; set; } = VarsayilanSistemTalimati;

        /// <summary>Konuşma geçmişi; dışarıya yalnızca okunur olarak açılır.</summary>
        public IReadOnlyList<ChatMesaji> Gecmis => _gecmis.AsReadOnly();

        public ChatServisi(string model, string sunucuAdresi = VarsayilanAdres)
        {
            Model = model;
            _http = new HttpClient
            {
                BaseAddress = new Uri(sunucuAdresi),
                // Yerel modeller ilk yüklemede yavaş olabilir.
                Timeout = TimeSpan.FromMinutes(3)
            };
        }

        /// <summary>
        /// Kullanıcı mesajını geçmişe ekler, tüm geçmişi modele gönderir ve yanıtı döndürür.
        /// Hata durumunda kullanıcı mesajı geçmişten geri alınır ve ChatServisiException fırlatılır.
        /// </summary>
        public async Task<string> MesajGonderAsync(string kullaniciMesaji, CancellationToken iptal = default)
        {
            if (string.IsNullOrWhiteSpace(kullaniciMesaji))
                throw new ArgumentException("Mesaj boş olamaz.", nameof(kullaniciMesaji));
            if (string.IsNullOrWhiteSpace(Model))
                throw new ChatServisiException("Lütfen bir model seçin.");

            var mesaj = new ChatMesaji(ChatMesaji.RolKullanici, kullaniciMesaji.Trim());
            _gecmis.Add(mesaj);

            try
            {
                var istek = new OllamaChatIstegi
                {
                    Model = Model,
                    Mesajlar = IstekMesajlariniOlustur(),
                    Stream = false
                };

                using var yanit = await _http.PostAsJsonAsync("/api/chat", istek, iptal);
                string govde = await yanit.Content.ReadAsStringAsync(iptal);

                if (!yanit.IsSuccessStatusCode)
                {
                    string ayrinti = HataAyrintisiniAl(govde);
                    throw new ChatServisiException($"Sunucu hata döndürdü ({(int)yanit.StatusCode}): {ayrinti}");
                }

                OllamaChatYaniti? sonuc = JsonSerializer.Deserialize<OllamaChatYaniti>(govde);
                string? cevap = sonuc?.Mesaj?.Icerik;
                if (string.IsNullOrWhiteSpace(cevap))
                    throw new ChatServisiException("Modelden boş bir yanıt geldi.");

                cevap = cevap.Trim();
                _gecmis.Add(new ChatMesaji(ChatMesaji.RolAsistan, cevap));
                return cevap;
            }
            catch (Exception ex)
            {
                // Başarısız mesaj bağlamı bozmasın diye geçmişten çıkarılır.
                _gecmis.Remove(mesaj);
                throw HatayiCevir(ex);
            }
        }

        /// <summary>Sunucuda yüklü modellerin adlarını getirir (GET /api/tags).</summary>
        public async Task<List<string>> ModelleriGetirAsync(CancellationToken iptal = default)
        {
            try
            {
                var liste = await _http.GetFromJsonAsync<OllamaModelListesi>("/api/tags", iptal);
                return liste?.Modeller.Select(m => m.Ad).OrderBy(a => a).ToList() ?? new List<string>();
            }
            catch (Exception ex)
            {
                throw HatayiCevir(ex);
            }
        }

        /// <summary>Konuşma geçmişini temizler (sistem talimatı korunur).</summary>
        public void GecmisiTemizle() => _gecmis.Clear();

        /// <summary>Konuşma geçmişini JSON dosyasına kaydeder.</summary>
        public async Task GecmisiKaydetAsync(string dosyaYolu)
        {
            try
            {
                await using var akis = File.Create(dosyaYolu);
                await JsonSerializer.SerializeAsync(akis, _gecmis, DosyaJsonAyarlari);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new ChatServisiException($"Geçmiş kaydedilemedi: {ex.Message}", ex);
            }
        }

        /// <summary>JSON dosyasından konuşma geçmişini yükler; mevcut geçmişin yerine geçer.</summary>
        public async Task GecmisiYukleAsync(string dosyaYolu)
        {
            try
            {
                await using var akis = File.OpenRead(dosyaYolu);
                var mesajlar = await JsonSerializer.DeserializeAsync<List<ChatMesaji>>(akis)
                               ?? new List<ChatMesaji>();

                _gecmis.Clear();
                _gecmis.AddRange(mesajlar.Where(m =>
                    (m.Rol == ChatMesaji.RolKullanici || m.Rol == ChatMesaji.RolAsistan) &&
                    !string.IsNullOrWhiteSpace(m.Icerik)));
            }
            catch (JsonException ex)
            {
                throw new ChatServisiException("Dosya geçerli bir sohbet geçmişi içermiyor.", ex);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new ChatServisiException($"Geçmiş okunamadı: {ex.Message}", ex);
            }
        }

        /// <summary>Sistem talimatı + konuşma geçmişinden istek mesaj listesini oluşturur.</summary>
        private List<ChatMesaji> IstekMesajlariniOlustur()
        {
            var mesajlar = new List<ChatMesaji>();
            if (!string.IsNullOrWhiteSpace(SistemTalimati))
                mesajlar.Add(new ChatMesaji(ChatMesaji.RolSistem, SistemTalimati.Trim()));
            mesajlar.AddRange(_gecmis);
            return mesajlar;
        }

        /// <summary>
        /// Hata yanıtının gövdesinden okunabilir bir açıklama çıkarır.
        /// Ollama genelde {"error": "..."} döndürür; gövde JSON değilse metnin kendisi kullanılır.
        /// </summary>
        private static string HataAyrintisiniAl(string govde)
        {
            if (string.IsNullOrWhiteSpace(govde))
                return "Ayrıntı yok.";

            try
            {
                var sonuc = JsonSerializer.Deserialize<OllamaChatYaniti>(govde);
                if (!string.IsNullOrWhiteSpace(sonuc?.Hata))
                    return sonuc.Hata;
            }
            catch (JsonException)
            {
                // Gövde JSON değil; düz metin olarak gösterilecek.
            }

            return govde.Length > 300 ? govde[..300] + "..." : govde;
        }

        /// <summary>Teknik istisnaları kullanıcıya gösterilebilecek mesajlara çevirir.</summary>
        private Exception HatayiCevir(Exception ex) => ex switch
        {
            ChatServisiException => ex,
            OperationCanceledException when ex.InnerException is TimeoutException =>
                new ChatServisiException("Model zamanında yanıt vermedi (zaman aşımı). Daha küçük bir model deneyin.", ex),
            OperationCanceledException =>
                new ChatServisiException("İstek iptal edildi.", ex),
            HttpRequestException =>
                new ChatServisiException(
                    $"Ollama sunucusuna ulaşılamadı ({_http.BaseAddress}).\n" +
                    "Ollama'nın kurulu ve çalışır durumda olduğundan emin olun (ör. 'ollama serve').", ex),
            JsonException or NotSupportedException =>
                new ChatServisiException("Sunucudan gelen yanıt çözümlenemedi.", ex),
            _ => new ChatServisiException($"Beklenmeyen hata: {ex.Message}", ex)
        };

        public void Dispose() => _http.Dispose();
    }
}
