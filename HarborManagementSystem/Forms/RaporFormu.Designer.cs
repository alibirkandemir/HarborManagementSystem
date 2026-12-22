using System.Drawing;
using System.Windows.Forms;

namespace HarborManagementSystem.Forms
{
    partial class RaporFormu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlOzet = new System.Windows.Forms.Panel();
            this.lblGemilerBaslik = new System.Windows.Forms.Label();
            this.listeGemiler = new System.Windows.Forms.ListView();
            this.colGId = new System.Windows.Forms.ColumnHeader();
            this.colGAd = new System.Windows.Forms.ColumnHeader();
            this.colGTur = new System.Windows.Forms.ColumnHeader();
            this.colGBayrak = new System.Windows.Forms.ColumnHeader();
            this.colGTonaj = new System.Windows.Forms.ColumnHeader();
            this.colGUzunluk = new System.Windows.Forms.ColumnHeader();
            this.colGDurum = new System.Windows.Forms.ColumnHeader();
            this.colGGelis = new System.Windows.Forms.ColumnHeader();
            this.lblRihtimlarBaslik = new System.Windows.Forms.Label();
            this.listeRihtimlar = new System.Windows.Forms.ListView();
            this.colRId = new System.Windows.Forms.ColumnHeader();
            this.colRAd = new System.Windows.Forms.ColumnHeader();
            this.colRTur = new System.Windows.Forms.ColumnHeader();
            this.colRMaxBoy = new System.Windows.Forms.ColumnHeader();
            this.colRMaxTonaj = new System.Windows.Forms.ColumnHeader();
            this.colRDurum = new System.Windows.Forms.ColumnHeader();
            this.btnYenile = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // pnlOzet
            this.pnlOzet.BackColor = System.Drawing.Color.FromArgb(25, 40, 75);
            this.pnlOzet.Location = new System.Drawing.Point(10, 10);
            this.pnlOzet.Name = "pnlOzet";
            this.pnlOzet.Size = new System.Drawing.Size(920, 120);
            this.pnlOzet.TabIndex = 0;

            // lblGemilerBaslik
            this.lblGemilerBaslik.AutoSize = true;
            this.lblGemilerBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblGemilerBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 200, 255);
            this.lblGemilerBaslik.Location = new System.Drawing.Point(10, 145);
            this.lblGemilerBaslik.Name = "lblGemilerBaslik";
            this.lblGemilerBaslik.TabIndex = 1;
            this.lblGemilerBaslik.Text = "🚢 Gemi Durumları";

            // listeGemiler
            this.listeGemiler.BackColor = System.Drawing.Color.FromArgb(30, 45, 80);
            this.listeGemiler.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colGId, this.colGAd, this.colGTur, this.colGBayrak,
                this.colGTonaj, this.colGUzunluk, this.colGDurum, this.colGGelis });
            this.listeGemiler.ForeColor = System.Drawing.Color.White;
            this.listeGemiler.FullRowSelect = true;
            this.listeGemiler.GridLines = true;
            this.listeGemiler.Location = new System.Drawing.Point(10, 170);
            this.listeGemiler.Name = "listeGemiler";
            this.listeGemiler.Size = new System.Drawing.Size(920, 190);
            this.listeGemiler.TabIndex = 2;
            this.listeGemiler.UseCompatibleStateImageBehavior = false;
            this.listeGemiler.View = System.Windows.Forms.View.Details;

            this.colGId.Text = "ID"; this.colGId.Width = 45;
            this.colGAd.Text = "Gemi Adı"; this.colGAd.Width = 160;
            this.colGTur.Text = "Tür"; this.colGTur.Width = 130;
            this.colGBayrak.Text = "Bayrak"; this.colGBayrak.Width = 80;
            this.colGTonaj.Text = "Tonaj(GT)"; this.colGTonaj.Width = 90;
            this.colGUzunluk.Text = "Uzunluk(m)"; this.colGUzunluk.Width = 90;
            this.colGDurum.Text = "Durum"; this.colGDurum.Width = 100;
            this.colGGelis.Text = "Geliş Saati"; this.colGGelis.Width = 130;

            // lblRihtimlarBaslik
            this.lblRihtimlarBaslik.AutoSize = true;
            this.lblRihtimlarBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRihtimlarBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 200, 255);
            this.lblRihtimlarBaslik.Location = new System.Drawing.Point(10, 375);
            this.lblRihtimlarBaslik.Name = "lblRihtimlarBaslik";
            this.lblRihtimlarBaslik.TabIndex = 3;
            this.lblRihtimlarBaslik.Text = "⚓ Rıhtım Durumları";

            // listeRihtimlar
            this.listeRihtimlar.BackColor = System.Drawing.Color.FromArgb(30, 45, 80);
            this.listeRihtimlar.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colRId, this.colRAd, this.colRTur,
                this.colRMaxBoy, this.colRMaxTonaj, this.colRDurum });
            this.listeRihtimlar.ForeColor = System.Drawing.Color.White;
            this.listeRihtimlar.FullRowSelect = true;
            this.listeRihtimlar.GridLines = true;
            this.listeRihtimlar.Location = new System.Drawing.Point(10, 400);
            this.listeRihtimlar.Name = "listeRihtimlar";
            this.listeRihtimlar.Size = new System.Drawing.Size(920, 190);
            this.listeRihtimlar.TabIndex = 4;
            this.listeRihtimlar.UseCompatibleStateImageBehavior = false;
            this.listeRihtimlar.View = System.Windows.Forms.View.Details;

            this.colRId.Text = "ID"; this.colRId.Width = 45;
            this.colRAd.Text = "Rıhtım Adı"; this.colRAd.Width = 180;
            this.colRTur.Text = "Tür"; this.colRTur.Width = 150;
            this.colRMaxBoy.Text = "Max Boy(m)"; this.colRMaxBoy.Width = 100;
            this.colRMaxTonaj.Text = "Max Tonaj"; this.colRMaxTonaj.Width = 100;
            this.colRDurum.Text = "Durum"; this.colRDurum.Width = 200;

            // btnYenile
            this.btnYenile.BackColor = System.Drawing.Color.FromArgb(30, 80, 140);
            this.btnYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYenile.ForeColor = System.Drawing.Color.White;
            this.btnYenile.Location = new System.Drawing.Point(745, 608);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(85, 38);
            this.btnYenile.TabIndex = 5;
            this.btnYenile.Text = "🔄 Yenile";
            this.btnYenile.UseVisualStyleBackColor = false;
            this.btnYenile.Click += (s, e) => RaporuYukle();

            // btnKapat
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(60, 60, 80);
            this.btnKapat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.ForeColor = System.Drawing.Color.White;
            this.btnKapat.Location = new System.Drawing.Point(840, 608);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(90, 38);
            this.btnKapat.TabIndex = 6;
            this.btnKapat.Text = "✖ Kapat";
            this.btnKapat.UseVisualStyleBackColor = false;

            // RaporFormu
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(20, 32, 60);
            this.ClientSize = new System.Drawing.Size(944, 661);
            this.Controls.Add(this.pnlOzet);
            this.Controls.Add(this.lblGemilerBaslik);
            this.Controls.Add(this.listeGemiler);
            this.Controls.Add(this.lblRihtimlarBaslik);
            this.Controls.Add(this.listeRihtimlar);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.btnKapat);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "RaporFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "📊 Liman Durum Raporu";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel pnlOzet;
        private System.Windows.Forms.Label lblGemilerBaslik;
        private System.Windows.Forms.ListView listeGemiler;
        private System.Windows.Forms.ColumnHeader colGId;
        private System.Windows.Forms.ColumnHeader colGAd;
        private System.Windows.Forms.ColumnHeader colGTur;
        private System.Windows.Forms.ColumnHeader colGBayrak;
        private System.Windows.Forms.ColumnHeader colGTonaj;
        private System.Windows.Forms.ColumnHeader colGUzunluk;
        private System.Windows.Forms.ColumnHeader colGDurum;
        private System.Windows.Forms.ColumnHeader colGGelis;
        private System.Windows.Forms.Label lblRihtimlarBaslik;
        private System.Windows.Forms.ListView listeRihtimlar;
        private System.Windows.Forms.ColumnHeader colRId;
        private System.Windows.Forms.ColumnHeader colRAd;
        private System.Windows.Forms.ColumnHeader colRTur;
        private System.Windows.Forms.ColumnHeader colRMaxBoy;
        private System.Windows.Forms.ColumnHeader colRMaxTonaj;
        private System.Windows.Forms.ColumnHeader colRDurum;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Button btnKapat;
    }
}
