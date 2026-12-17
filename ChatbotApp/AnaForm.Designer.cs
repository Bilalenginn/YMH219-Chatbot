namespace ChatbotApp
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                _servis?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlUst = new FlowLayoutPanel();
            lblModel = new Label();
            cmbModel = new ComboBox();
            btnYenile = new Button();
            btnTemizle = new Button();
            btnKaydet = new Button();
            btnYukle = new Button();
            pnlSistem = new Panel();
            lblSistem = new Label();
            txtSistem = new TextBox();
            components = new System.ComponentModel.Container();
            rtbSohbet = new RichTextBox();
            mnuSohbet = new ContextMenuStrip(components);
            mnuKopyala = new ToolStripMenuItem();
            mnuTumunuSec = new ToolStripMenuItem();
            mnuSonCevabiKopyala = new ToolStripMenuItem();
            pnlAlt = new Panel();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            statusStrip = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            pnlUst.SuspendLayout();
            pnlSistem.SuspendLayout();
            pnlAlt.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.Controls.Add(lblModel);
            pnlUst.Controls.Add(cmbModel);
            pnlUst.Controls.Add(btnYenile);
            pnlUst.Controls.Add(btnTemizle);
            pnlUst.Controls.Add(btnKaydet);
            pnlUst.Controls.Add(btnYukle);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.AutoSize = true;
            pnlUst.WrapContents = true;
            pnlUst.Padding = new Padding(6);
            //
            // lblModel
            //
            lblModel.AutoSize = true;
            lblModel.Margin = new Padding(3, 9, 3, 3);
            lblModel.Text = "Model:";
            //
            // cmbModel
            //
            cmbModel.DropDownStyle = ComboBoxStyle.DropDown;
            cmbModel.Margin = new Padding(3, 5, 6, 3);
            cmbModel.Size = new Size(200, 23);
            cmbModel.TextChanged += cmbModel_TextChanged;
            //
            // btnYenile
            //
            btnYenile.AutoSize = true;
            btnYenile.Margin = new Padding(3, 3, 24, 3);
            btnYenile.Text = "Yenile";
            btnYenile.Click += btnYenile_Click;
            //
            // btnTemizle
            //
            btnTemizle.AutoSize = true;
            btnTemizle.Text = "Geçmişi Temizle";
            btnTemizle.Click += btnTemizle_Click;
            //
            // btnKaydet
            //
            btnKaydet.AutoSize = true;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnYukle
            //
            btnYukle.AutoSize = true;
            btnYukle.Text = "Yükle";
            btnYukle.Click += btnYukle_Click;
            //
            // pnlSistem
            //
            pnlSistem.Controls.Add(txtSistem);
            pnlSistem.Controls.Add(lblSistem);
            pnlSistem.Dock = DockStyle.Top;
            pnlSistem.Height = 62;
            pnlSistem.Padding = new Padding(8, 0, 8, 6);
            //
            // lblSistem
            //
            lblSistem.Dock = DockStyle.Top;
            lblSistem.Height = 18;
            lblSistem.Text = "Sistem talimatı (botun rolü):";
            //
            // txtSistem
            //
            txtSistem.Dock = DockStyle.Fill;
            txtSistem.Multiline = true;
            txtSistem.ScrollBars = ScrollBars.Vertical;
            txtSistem.TextChanged += txtSistem_TextChanged;
            //
            // rtbSohbet
            //
            rtbSohbet.BackColor = Color.White;
            rtbSohbet.BorderStyle = BorderStyle.FixedSingle;
            rtbSohbet.Dock = DockStyle.Fill;
            rtbSohbet.Font = new Font("Segoe UI", 10.5F);
            rtbSohbet.ReadOnly = true;
            rtbSohbet.DetectUrls = true;
            rtbSohbet.ContextMenuStrip = mnuSohbet;
            //
            // mnuSohbet
            //
            mnuSohbet.Items.AddRange(new ToolStripItem[] { mnuKopyala, mnuTumunuSec, mnuSonCevabiKopyala });
            mnuSohbet.Opening += mnuSohbet_Opening;
            //
            // mnuKopyala
            //
            mnuKopyala.Text = "Kopyala";
            mnuKopyala.ShortcutKeyDisplayString = "Ctrl+C";
            mnuKopyala.Click += mnuKopyala_Click;
            //
            // mnuTumunuSec
            //
            mnuTumunuSec.Text = "Tümünü Seç";
            mnuTumunuSec.ShortcutKeyDisplayString = "Ctrl+A";
            mnuTumunuSec.Click += mnuTumunuSec_Click;
            //
            // mnuSonCevabiKopyala
            //
            mnuSonCevabiKopyala.Text = "Botun Son Cevabını Kopyala";
            mnuSonCevabiKopyala.Click += mnuSonCevabiKopyala_Click;
            //
            // pnlAlt
            //
            pnlAlt.Controls.Add(txtMesaj);
            pnlAlt.Controls.Add(btnGonder);
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Height = 76;
            pnlAlt.Padding = new Padding(8);
            //
            // txtMesaj
            //
            txtMesaj.Dock = DockStyle.Fill;
            txtMesaj.Font = new Font("Segoe UI", 10.5F);
            txtMesaj.Multiline = true;
            txtMesaj.ScrollBars = ScrollBars.Vertical;
            txtMesaj.PlaceholderText = "Mesajınızı yazın... (Enter: gönder, Shift+Enter: yeni satır)";
            txtMesaj.KeyDown += txtMesaj_KeyDown;
            //
            // btnGonder
            //
            btnGonder.Dock = DockStyle.Right;
            btnGonder.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGonder.Width = 100;
            btnGonder.Text = "Gönder";
            btnGonder.Click += btnGonder_Click;
            //
            // statusStrip
            //
            statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum });
            //
            // lblDurum
            //
            lblDurum.Text = "Hazır";
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 601);
            Controls.Add(rtbSohbet);
            Controls.Add(pnlAlt);
            Controls.Add(pnlSistem);
            Controls.Add(pnlUst);
            Controls.Add(statusStrip);
            MinimumSize = new Size(640, 480);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 Chatbot - Ollama";
            Load += AnaForm_Load;
            FormClosing += AnaForm_FormClosing;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlSistem.ResumeLayout(false);
            pnlSistem.PerformLayout();
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel pnlUst;
        private Label lblModel;
        private ComboBox cmbModel;
        private Button btnYenile;
        private Button btnTemizle;
        private Button btnKaydet;
        private Button btnYukle;
        private Panel pnlSistem;
        private Label lblSistem;
        private TextBox txtSistem;
        private RichTextBox rtbSohbet;
        private ContextMenuStrip mnuSohbet;
        private ToolStripMenuItem mnuKopyala;
        private ToolStripMenuItem mnuTumunuSec;
        private ToolStripMenuItem mnuSonCevabiKopyala;
        private Panel pnlAlt;
        private TextBox txtMesaj;
        private Button btnGonder;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblDurum;
    }
}
