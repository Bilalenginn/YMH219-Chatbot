using ChatbotApp.Models;
using ChatbotApp.Services;

namespace ChatbotApp
{
    /// <summary>
    /// Sohbet arayüzü. Form yalnızca kullanıcı etkileşimini yönetir;
    /// istek gönderme ve geçmiş tutma işleri ChatServisi'ndedir.
    /// </summary>
    public partial class AnaForm : Form
    {
        private const string VarsayilanModel = "qwen2.5:7b";

        private readonly ChatServisi _servis;
        private bool _mesgul;
        private bool _kaydedilmemisDegisiklik;

        public AnaForm()
        {
            InitializeComponent();
            _servis = new ChatServisi(VarsayilanModel);
            txtSistem.Text = _servis.SistemTalimati;
            cmbModel.Text = VarsayilanModel;
        }

        private async void AnaForm_Load(object? sender, EventArgs e)
        {
            SistemNotuYaz("Hoş geldiniz! Ollama üzerinde çalışan yerel bir model ile sohbet edebilirsiniz.");
            await ModelleriYukleAsync();
            txtMesaj.Focus();
        }

        // ---------- Olaylar ----------

        private async void btnGonder_Click(object? sender, EventArgs e) => await MesajGonderAsync();

        private async void txtMesaj_KeyDown(object? sender, KeyEventArgs e)
        {
            // Enter gönderir, Shift+Enter yeni satır ekler.
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await MesajGonderAsync();
            }
        }

        private async void btnYenile_Click(object? sender, EventArgs e) => await ModelleriYukleAsync();

        private void cmbModel_TextChanged(object? sender, EventArgs e) => _servis.Model = cmbModel.Text.Trim();

        private void txtSistem_TextChanged(object? sender, EventArgs e) => _servis.SistemTalimati = txtSistem.Text;

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            if (_servis.Gecmis.Count > 0 &&
                MessageBox.Show("Konuşma geçmişi silinsin mi?", "Geçmişi Temizle",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            _servis.GecmisiTemizle();
            _kaydedilmemisDegisiklik = false;
            rtbSohbet.Clear();
            SistemNotuYaz("Geçmiş temizlendi. Bot önceki mesajları artık hatırlamıyor.");
            DurumYaz("Geçmiş temizlendi");
        }

        private async void btnKaydet_Click(object? sender, EventArgs e)
        {
            if (_servis.Gecmis.Count == 0)
            {
                MessageBox.Show("Kaydedilecek bir konuşma yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await GecmisiKaydetAsync();
        }

        private async void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.UserClosing ||
                !_kaydedilmemisDegisiklik || _servis.Gecmis.Count == 0) return;

            var secim = MessageBox.Show(
                "Kaydedilmemiş bir sohbet var. Kapatmadan önce kaydetmek ister misiniz?",
                "Çıkış", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (secim == DialogResult.No) return;

            // Evet veya İptal: şimdilik kapanmayı durdur.
            e.Cancel = true;
            if (secim == DialogResult.Yes && await GecmisiKaydetAsync())
                Close(); // Kaydedildi; bayrak temizlendiği için tekrar sorulmaz.
        }

        /// <summary>Kaydetme penceresini açar; başarıyla kaydedilirse true döner.</summary>
        private async Task<bool> GecmisiKaydetAsync()
        {
            using var dlg = new SaveFileDialog
            {
                Filter = "Sohbet geçmişi (*.json)|*.json",
                FileName = $"sohbet_gecmisi_{DateTime.Now:yyyyMMdd_HHmm}.json"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return false;

            try
            {
                await _servis.GecmisiKaydetAsync(dlg.FileName);
                _kaydedilmemisDegisiklik = false;
                DurumYaz($"Geçmiş kaydedildi: {Path.GetFileName(dlg.FileName)}");
                return true;
            }
            catch (ChatServisiException ex)
            {
                HataGoster(ex.Message);
                return false;
            }
        }

        private async void btnYukle_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog { Filter = "Sohbet geçmişi (*.json)|*.json" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                await _servis.GecmisiYukleAsync(dlg.FileName);
                _kaydedilmemisDegisiklik = false;
                rtbSohbet.Clear();
                SistemNotuYaz($"'{Path.GetFileName(dlg.FileName)}' dosyasından {_servis.Gecmis.Count} mesaj yüklendi.");
                foreach (var m in _servis.Gecmis)
                {
                    if (m.Rol == ChatMesaji.RolKullanici) KullaniciMesajiYaz(m.Icerik);
                    else BotMesajiYaz(m.Icerik);
                }
                DurumYaz("Geçmiş yüklendi");
            }
            catch (ChatServisiException ex)
            {
                HataGoster(ex.Message);
            }
        }

        private void mnuSohbet_Opening(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            mnuKopyala.Enabled = rtbSohbet.SelectionLength > 0;
            mnuSonCevabiKopyala.Enabled = SonBotCevabi() != null;
        }

        private void mnuKopyala_Click(object? sender, EventArgs e) => rtbSohbet.Copy();

        private void mnuTumunuSec_Click(object? sender, EventArgs e) => rtbSohbet.SelectAll();

        private void mnuSonCevabiKopyala_Click(object? sender, EventArgs e)
        {
            string? cevap = SonBotCevabi();
            if (cevap == null) return;
            Clipboard.SetText(cevap);
            DurumYaz("Botun son cevabı panoya kopyalandı");
        }

        private string? SonBotCevabi() =>
            _servis.Gecmis.LastOrDefault(m => m.Rol == ChatMesaji.RolAsistan)?.Icerik;

        // ---------- İş akışı ----------

        private async Task MesajGonderAsync()
        {
            string metin = txtMesaj.Text.Trim();
            if (_mesgul || metin.Length == 0) return;

            MesgulAyarla(true, $"{_servis.Model} yanıt üretiyor...");
            KullaniciMesajiYaz(metin);
            txtMesaj.Clear();

            try
            {
                string cevap = await _servis.MesajGonderAsync(metin);
                BotMesajiYaz(cevap);
                _kaydedilmemisDegisiklik = true;
                DurumYaz($"Hazır — geçmişte {_servis.Gecmis.Count} mesaj var");
            }
            catch (ChatServisiException ex)
            {
                HataYaz(ex.Message);
                // Gönderilemeyen mesaj kaybolmasın.
                txtMesaj.Text = metin;
                DurumYaz("Hata oluştu");
            }
            finally
            {
                MesgulAyarla(false);
                txtMesaj.Focus();
            }
        }

        private async Task ModelleriYukleAsync()
        {
            string secili = cmbModel.Text;
            btnYenile.Enabled = false;
            DurumYaz("Modeller sorgulanıyor...");
            try
            {
                var modeller = await _servis.ModelleriGetirAsync();
                cmbModel.Items.Clear();
                cmbModel.Items.AddRange(modeller.ToArray());

                if (modeller.Count == 0)
                {
                    HataYaz("Ollama çalışıyor ancak yüklü model yok. Örn: 'ollama pull qwen2.5:7b'");
                }
                else
                {
                    cmbModel.Text = modeller.Contains(secili) ? secili : modeller[0];
                    DurumYaz($"Ollama bağlı — {modeller.Count} model bulundu");
                }
            }
            catch (ChatServisiException ex)
            {
                HataYaz(ex.Message);
                DurumYaz("Ollama'ya bağlanılamadı");
            }
            finally
            {
                btnYenile.Enabled = true;
            }
        }

        // ---------- Arayüz yardımcıları ----------

        private void MesgulAyarla(bool mesgul, string? durum = null)
        {
            _mesgul = mesgul;
            btnGonder.Enabled = !mesgul;
            btnTemizle.Enabled = !mesgul;
            btnYukle.Enabled = !mesgul;
            cmbModel.Enabled = !mesgul;
            btnGonder.Text = mesgul ? "Bekleyin..." : "Gönder";
            UseWaitCursor = mesgul;
            if (durum != null) DurumYaz(durum);
        }

        private void KullaniciMesajiYaz(string metin) =>
            SatirEkle("Sen", metin, Color.FromArgb(25, 90, 170));

        private void BotMesajiYaz(string metin) =>
            SatirEkle("Bot", metin, Color.FromArgb(20, 130, 70));

        private void HataYaz(string metin) =>
            SatirEkle("Hata", metin, Color.Firebrick);

        private void SistemNotuYaz(string metin)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Italic);
            rtbSohbet.SelectionColor = Color.Gray;
            rtbSohbet.AppendText(metin + Environment.NewLine + Environment.NewLine);
            rtbSohbet.ScrollToCaret();
        }

        private void SatirEkle(string kim, string metin, Color renk)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Bold);
            rtbSohbet.SelectionColor = renk;
            rtbSohbet.AppendText($"{kim} ({DateTime.Now:HH:mm}):" + Environment.NewLine);

            rtbSohbet.SelectionFont = rtbSohbet.Font;
            rtbSohbet.SelectionColor = kim == "Hata" ? renk : Color.Black;
            rtbSohbet.AppendText(metin + Environment.NewLine + Environment.NewLine);
            rtbSohbet.ScrollToCaret();
        }

        private void DurumYaz(string metin) => lblDurum.Text = metin;

        private void HataGoster(string metin) =>
            MessageBox.Show(metin, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
