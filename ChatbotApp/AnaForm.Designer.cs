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
            pnlUst = new Panel();
            lblModel = new Label();
            cmbModel = new ComboBox();
            btnYenile = new Button();
            btnTemizle = new Button();
            btnKaydet = new Button();
            btnYukle = new Button();
            pnlSistem = new Panel();
            lblSistem = new Label();
            txtSistem = new TextBox();
            rtbSohbet = new RichTextBox();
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
            pnlUst.Height = 44;
            pnlUst.Padding = new Padding(8);
            //
            // lblModel
            //
            lblModel.AutoSize = true;
            lblModel.Location = new Point(10, 13);
            lblModel.Text = "Model:";
            //
            // cmbModel
            //
            cmbModel.DropDownStyle = ComboBoxStyle.DropDown;
            cmbModel.Location = new Point(64, 9);
            cmbModel.Size = new Size(200, 23);
            cmbModel.TextChanged += cmbModel_TextChanged;
            //
            // btnYenile
            //
            btnYenile.Location = new Point(270, 8);
            btnYenile.Size = new Size(80, 27);
            btnYenile.Text = "Yenile";
            btnYenile.Click += btnYenile_Click;
            //
            // btnTemizle
            //
            btnTemizle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTemizle.Location = new Point(504, 8);
            btnTemizle.Size = new Size(120, 27);
            btnTemizle.Text = "Geçmişi Temizle";
            btnTemizle.Click += btnTemizle_Click;
            //
            // btnKaydet
            //
            btnKaydet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKaydet.Location = new Point(630, 8);
            btnKaydet.Size = new Size(70, 27);
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnYukle
            //
            btnYukle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYukle.Location = new Point(706, 8);
            btnYukle.Size = new Size(70, 27);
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

        private Panel pnlUst;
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
        private Panel pnlAlt;
        private TextBox txtMesaj;
        private Button btnGonder;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblDurum;
    }
}
