namespace ChatbotApp.Services
{
    /// <summary>
    /// ChatServisi içinde oluşan hataları arayüze anlaşılır bir mesajla
    /// taşımak için kullanılan özel istisna sınıfı.
    /// </summary>
    public class ChatServisiException : Exception
    {
        public ChatServisiException(string mesaj) : base(mesaj) { }

        public ChatServisiException(string mesaj, Exception icHata) : base(mesaj, icHata) { }
    }
}
