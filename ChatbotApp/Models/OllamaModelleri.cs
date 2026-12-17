using System.Text.Json.Serialization;

namespace ChatbotApp.Models
{
    /// <summary>/api/chat uç noktasına gönderilen istek gövdesi.</summary>
    internal class OllamaChatIstegi
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("messages")]
        public List<ChatMesaji> Mesajlar { get; set; } = new();

        [JsonPropertyName("stream")]
        public bool Stream { get; set; } = false;
    }

    /// <summary>/api/chat uç noktasından dönen yanıt (stream=false).</summary>
    internal class OllamaChatYaniti
    {
        [JsonPropertyName("model")]
        public string? Model { get; set; }

        [JsonPropertyName("message")]
        public ChatMesaji? Mesaj { get; set; }

        [JsonPropertyName("done")]
        public bool Tamamlandi { get; set; }

        [JsonPropertyName("error")]
        public string? Hata { get; set; }
    }

    /// <summary>/api/tags uç noktasından dönen yüklü model listesi.</summary>
    internal class OllamaModelListesi
    {
        [JsonPropertyName("models")]
        public List<OllamaModelBilgisi> Modeller { get; set; } = new();
    }

    internal class OllamaModelBilgisi
    {
        [JsonPropertyName("name")]
        public string Ad { get; set; } = string.Empty;
    }
}
