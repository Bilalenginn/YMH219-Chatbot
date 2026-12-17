using System.Text.Json.Serialization;

namespace ChatbotApp.Models
{
    /// <summary>
    /// Sohbetteki tek bir mesajı temsil eder.
    /// Rol değerleri Ollama API'si ile uyumludur: "system", "user", "assistant".
    /// </summary>
    public class ChatMesaji
    {
        public const string RolSistem = "system";
        public const string RolKullanici = "user";
        public const string RolAsistan = "assistant";

        [JsonPropertyName("role")]
        public string Rol { get; set; } = RolKullanici;

        [JsonPropertyName("content")]
        public string Icerik { get; set; } = string.Empty;

        public ChatMesaji() { }

        public ChatMesaji(string rol, string icerik)
        {
            Rol = rol;
            Icerik = icerik;
        }
    }
}
