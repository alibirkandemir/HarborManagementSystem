using System.Drawing;
using System.Windows.Forms;

namespace HarborManagementSystem
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.pnlIstatistik = new System.Windows.Forms.Panel();
            this.lblGemilerBaslik = new System.Windows.Forms.Label();
            this.lblGemiler = new System.Windows.Forms.Label();
            this.lblYanasmisBaslik = new System.Windows.Forms.Label();
            this.lblYanasmis = new System.Windows.Forms.Label();
            this.lblMusaitBaslik = new System.Windows.Forms.Label();
            this.lblMusait = new System.Windows.Forms.Label();
            this.lblPersonelBaslik = new System.Windows.Forms.Label();
            this.lblPersonel = new System.Windows.Forms.Label();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.btnGemiler = new System.Windows.Forms.Button();
            this.btnRihtimlar = new System.Windows.Forms.Button();
            this.btnKoordinasyon = new System.Windows.Forms.Button();
            this.btnPersonel = new System.Windows.Forms.Button();
            this.btnRapor = new System.Windows.Forms.Button();
            this.pnlIstatistik.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            this.SuspendLayout();

            // lblBaslik
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 200, 255);
            this.lblBaslik.Location = new System.Drawing.Point(0, 30);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(900, 45);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "⚓ LİMAN YÖNETİM SİSTEMİ";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblAltBaslik
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 180, 210);
            this.lblAltBaslik.Location = new System.Drawing.Point(0, 78);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(900, 25);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Gemi Yanaşma Koordinasyon Platformu";
            this.lblAltBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // pnlIstatistik
            this.pnlIstatistik.BackColor = System.Drawing.Color.FromArgb(25, 40, 75);
            this.pnlIstatistik.Controls.Add(this.lblGemilerBaslik);
            this.pnlIstatistik.Controls.Add(this.lblGemiler);
            this.pnlIstatistik.Controls.Add(this.lblYanasmisBaslik);
            this.pnlIstatistik.Controls.Add(this.lblYanasmis);
            this.pnlIstatistik.Controls.Add(this.lblMusaitBaslik);
            this.pnlIstatistik.Controls.Add(this.lblMusait);
            this.pnlIstatistik.Controls.Add(this.lblPersonelBaslik);
            this.pnlIstatistik.Controls.Add(this.lblPersonel);
            this.pnlIstatistik.Location = new System.Drawing.Point(50, 120);
            this.pnlIstatistik.Name = "pnlIstatistik";
            this.pnlIstatistik.Size = new System.Drawing.Size(800, 100);
            this.pnlIstatistik.TabIndex = 2;

            // --- İstatistik Kartı 0: Toplam Gemi ---
            this.lblGemilerBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGemilerBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 180, 210);
            this.lblGemilerBaslik.Location = new System.Drawing.Point(10, 15);
            this.lblGemilerBaslik.Name = "lblGemilerBaslik";
            this.lblGemilerBaslik.Size = new System.Drawing.Size(180, 20);
            this.lblGemilerBaslik.TabIndex = 0;
            this.lblGemilerBaslik.Text = "Toplam Gemi";
            this.lblGemilerBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblGemiler.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblGemiler.ForeColor = System.Drawing.Color.FromArgb(100, 200, 255);
            this.lblGemiler.Location = new System.Drawing.Point(10, 38);
            this.lblGemiler.Name = "lblGemiler";
            this.lblGemiler.Size = new System.Drawing.Size(180, 50);
            this.lblGemiler.TabIndex = 1;
            this.lblGemiler.Text = "0";
            this.lblGemiler.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // --- İstatistik Kartı 1: Yanaşmış ---
            this.lblYanasmisBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblYanasmisBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 180, 210);
            this.lblYanasmisBaslik.Location = new System.Drawing.Point(210, 15);
            this.lblYanasmisBaslik.Name = "lblYanasmisBaslik";
            this.lblYanasmisBaslik.Size = new System.Drawing.Size(180, 20);
            this.lblYanasmisBaslik.TabIndex = 2;
            this.lblYanasmisBaslik.Text = "Yanaşmış";
            this.lblYanasmisBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblYanasmis.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblYanasmis.ForeColor = System.Drawing.Color.FromArgb(100, 200, 255);
            this.lblYanasmis.Location = new System.Drawing.Point(210, 38);
            this.lblYanasmis.Name = "lblYanasmis";
            this.lblYanasmis.Size = new System.Drawing.Size(180, 50);
            this.lblYanasmis.TabIndex = 3;
            this.lblYanasmis.Text = "0";
            this.lblYanasmis.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // --- İstatistik Kartı 2: Boş Rıhtım ---
            this.lblMusaitBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMusaitBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 180, 210);
            this.lblMusaitBaslik.Location = new System.Drawing.Point(410, 15);
            this.lblMusaitBaslik.Name = "lblMusaitBaslik";
            this.lblMusaitBaslik.Size = new System.Drawing.Size(180, 20);
            this.lblMusaitBaslik.TabIndex = 4;
            this.lblMusaitBaslik.Text = "Boş Rıhtım";
            this.lblMusaitBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblMusait.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblMusait.ForeColor = System.Drawing.Color.FromArgb(100, 200, 255);
            this.lblMusait.Location = new System.Drawing.Point(410, 38);
            this.lblMusait.Name = "lblMusait";
            this.lblMusait.Size = new System.Drawing.Size(180, 50);
            this.lblMusait.TabIndex = 5;
            this.lblMusait.Text = "0";
            this.lblMusait.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // --- İstatistik Kartı 3: Personel ---
            this.lblPersonelBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPersonelBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 180, 210);
            this.lblPersonelBaslik.Location = new System.Drawing.Point(610, 15);
            this.lblPersonelBaslik.Name = "lblPersonelBaslik";
            this.lblPersonelBaslik.Size = new System.Drawing.Size(180, 20);
            this.lblPersonelBaslik.TabIndex = 6;
            this.lblPersonelBaslik.Text = "Personel";
            this.lblPersonelBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblPersonel.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblPersonel.ForeColor = System.Drawing.Color.FromArgb(100, 200, 255);
            this.lblPersonel.Location = new System.Drawing.Point(610, 38);
            this.lblPersonel.Name = "lblPersonel";
            this.lblPersonel.Size = new System.Drawing.Size(180, 50);
            this.lblPersonel.TabIndex = 7;
            this.lblPersonel.Text = "0";
            this.lblPersonel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // pnlMenu
            this.pnlMenu.BackColor = System.Drawing.Color.Transparent;
            this.pnlMenu.Controls.Add(this.btnGemiler);
            this.pnlMenu.Controls.Add(this.btnRihtimlar);
            this.pnlMenu.Controls.Add(this.btnKoordinasyon);
            this.pnlMenu.Controls.Add(this.btnPersonel);
            this.pnlMenu.Controls.Add(this.btnRapor);
            this.pnlMenu.Location = new System.Drawing.Point(50, 250);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(800, 260);
            this.pnlMenu.TabIndex = 3;

            // btnGemiler (col=0, row=0)
            this.btnGemiler.BackColor = System.Drawing.Color.FromArgb(30, 80, 140);
            this.btnGemiler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGemiler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGemiler.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnGemiler.ForeColor = System.Drawing.Color.White;
            this.btnGemiler.Location = new System.Drawing.Point(0, 0);
            this.btnGemiler.Name = "btnGemiler";
            this.btnGemiler.Size = new System.Drawing.Size(250, 110);
            this.btnGemiler.TabIndex = 0;
            this.btnGemiler.Text = "🚢  Gemi Yönetimi";
            this.btnGemiler.UseVisualStyleBackColor = false;
            this.btnGemiler.Click += new System.EventHandler(this.btnGemiler_Click);

            // btnRihtimlar (col=1, row=0)
            this.btnRihtimlar.BackColor = System.Drawing.Color.FromArgb(20, 100, 80);
            this.btnRihtimlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRihtimlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRihtimlar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRihtimlar.ForeColor = System.Drawing.Color.White;
            this.btnRihtimlar.Location = new System.Drawing.Point(270, 0);
            this.btnRihtimlar.Name = "btnRihtimlar";
            this.btnRihtimlar.Size = new System.Drawing.Size(250, 110);
            this.btnRihtimlar.TabIndex = 1;
            this.btnRihtimlar.Text = "⚓  Rıhtım Yönetimi";
            this.btnRihtimlar.UseVisualStyleBackColor = false;
            this.btnRihtimlar.Click += new System.EventHandler(this.btnRihtimlar_Click);

            // btnKoordinasyon (col=2, row=0)
            this.btnKoordinasyon.BackColor = System.Drawing.Color.FromArgb(120, 60, 20);
            this.btnKoordinasyon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKoordinasyon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKoordinasyon.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnKoordinasyon.ForeColor = System.Drawing.Color.White;
            this.btnKoordinasyon.Location = new System.Drawing.Point(540, 0);
            this.btnKoordinasyon.Name = "btnKoordinasyon";
            this.btnKoordinasyon.Size = new System.Drawing.Size(250, 110);
            this.btnKoordinasyon.TabIndex = 2;
            this.btnKoordinasyon.Text = "📋  Yanaşma Koordinasyonu";
            this.btnKoordinasyon.UseVisualStyleBackColor = false;
            this.btnKoordinasyon.Click += new System.EventHandler(this.btnKoordinasyon_Click);

            // btnPersonel (col=0, row=1)
            this.btnPersonel.BackColor = System.Drawing.Color.FromArgb(80, 20, 100);
            this.btnPersonel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPersonel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPersonel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnPersonel.ForeColor = System.Drawing.Color.White;
            this.btnPersonel.Location = new System.Drawing.Point(0, 130);
            this.btnPersonel.Name = "btnPersonel";
            this.btnPersonel.Size = new System.Drawing.Size(250, 110);
            this.btnPersonel.TabIndex = 3;
            this.btnPersonel.Text = "👤  Personel Yönetimi";
            this.btnPersonel.UseVisualStyleBackColor = false;
            this.btnPersonel.Click += new System.EventHandler(this.btnPersonel_Click);

            // btnRapor (col=1, row=1)
            this.btnRapor.BackColor = System.Drawing.Color.FromArgb(20, 80, 40);
            this.btnRapor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRapor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapor.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRapor.ForeColor = System.Drawing.Color.White;
            this.btnRapor.Location = new System.Drawing.Point(270, 130);
            this.btnRapor.Name = "btnRapor";
            this.btnRapor.Size = new System.Drawing.Size(250, 110);
            this.btnRapor.TabIndex = 4;
            this.btnRapor.Text = "📊  Raporlar";
            this.btnRapor.UseVisualStyleBackColor = false;
            this.btnRapor.Click += new System.EventHandler(this.btnRapor_Click);

            // AnaForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 25, 50);
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblAltBaslik);
            this.Controls.Add(this.pnlIstatistik);
            this.Controls.Add(this.pnlMenu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "⚓ Liman Yönetim Sistemi";
            this.Load += new System.EventHandler(this.AnaForm_Yukle);
            this.pnlIstatistik.ResumeLayout(false);
            this.pnlMenu.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Panel pnlIstatistik;
        private System.Windows.Forms.Label lblGemilerBaslik;
        private System.Windows.Forms.Label lblGemiler;
        private System.Windows.Forms.Label lblYanasmisBaslik;
        private System.Windows.Forms.Label lblYanasmis;
        private System.Windows.Forms.Label lblMusaitBaslik;
        private System.Windows.Forms.Label lblMusait;
        private System.Windows.Forms.Label lblPersonelBaslik;
        private System.Windows.Forms.Label lblPersonel;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Button btnGemiler;
        private System.Windows.Forms.Button btnRihtimlar;
        private System.Windows.Forms.Button btnKoordinasyon;
        private System.Windows.Forms.Button btnPersonel;
        private System.Windows.Forms.Button btnRapor;
    }
}