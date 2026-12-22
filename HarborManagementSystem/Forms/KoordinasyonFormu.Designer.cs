using System.Drawing;
using System.Windows.Forms;

namespace HarborManagementSystem.Forms
{
    partial class KoordinasyonFormu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblAktifBaslik = new System.Windows.Forms.Label();
            this.listeAktif = new System.Windows.Forms.ListView();
            this.colAKayitId = new System.Windows.Forms.ColumnHeader();
            this.colAGemi = new System.Windows.Forms.ColumnHeader();
            this.colAGemiTur = new System.Windows.Forms.ColumnHeader();
            this.colARihtim = new System.Windows.Forms.ColumnHeader();
            this.colAYanasmaSaati = new System.Windows.Forms.ColumnHeader();
            this.colAPersonel = new System.Windows.Forms.ColumnHeader();
            this.lblYeniBaslik = new System.Windows.Forms.Label();
            this.pnlAtama = new System.Windows.Forms.Panel();
            this.lblGemiBaslik = new System.Windows.Forms.Label();
            this.cmbGemi = new System.Windows.Forms.ComboBox();
            this.lblRihtimBaslik = new System.Windows.Forms.Label();
            this.cmbRihtim = new System.Windows.Forms.ComboBox();
            this.lblSorumluBaslik = new System.Windows.Forms.Label();
            this.cmbPersonel = new System.Windows.Forms.ComboBox();
            this.btnYanastur = new System.Windows.Forms.Button();
            this.btnAyril = new System.Windows.Forms.Button();
            this.lblDurumBilgi = new System.Windows.Forms.Label();
            this.lblTumKayitlarBaslik = new System.Windows.Forms.Label();
            this.listeKayit = new System.Windows.Forms.ListView();
            this.colKId = new System.Windows.Forms.ColumnHeader();
            this.colKGemi = new System.Windows.Forms.ColumnHeader();
            this.colKRihtim = new System.Windows.Forms.ColumnHeader();
            this.colKYanasma = new System.Windows.Forms.ColumnHeader();
            this.colKAyrilik = new System.Windows.Forms.ColumnHeader();
            this.colKSorumlu = new System.Windows.Forms.ColumnHeader();
            this.colKDurum = new System.Windows.Forms.ColumnHeader();
            this.btnKapat = new System.Windows.Forms.Button();
            this.pnlAtama.SuspendLayout();
            this.SuspendLayout();

            // lblAktifBaslik
            this.lblAktifBaslik.AutoSize = true;
            this.lblAktifBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAktifBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 200, 255);
            this.lblAktifBaslik.Location = new System.Drawing.Point(10, 10);
            this.lblAktifBaslik.Name = "lblAktifBaslik";
            this.lblAktifBaslik.TabIndex = 0;
            this.lblAktifBaslik.Text = "📌 Aktif Yanaşmalar";

            // listeAktif
            this.listeAktif.BackColor = System.Drawing.Color.FromArgb(30, 45, 80);
            this.listeAktif.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colAKayitId, this.colAGemi, this.colAGemiTur,
                this.colARihtim, this.colAYanasmaSaati, this.colAPersonel });
            this.listeAktif.ForeColor = System.Drawing.Color.White;
            this.listeAktif.FullRowSelect = true;
            this.listeAktif.GridLines = true;
            this.listeAktif.Location = new System.Drawing.Point(10, 35);
            this.listeAktif.Name = "listeAktif";
            this.listeAktif.Size = new System.Drawing.Size(920, 160);
            this.listeAktif.TabIndex = 1;
            this.listeAktif.UseCompatibleStateImageBehavior = false;
            this.listeAktif.View = System.Windows.Forms.View.Details;

            this.colAKayitId.Text = "Kayıt ID"; this.colAKayitId.Width = 70;
            this.colAGemi.Text = "Gemi Adı"; this.colAGemi.Width = 160;
            this.colAGemiTur.Text = "Gemi Türü"; this.colAGemiTur.Width = 120;
            this.colARihtim.Text = "Rıhtım"; this.colARihtim.Width = 150;
            this.colAYanasmaSaati.Text = "Yanaşma Saati"; this.colAYanasmaSaati.Width = 140;
            this.colAPersonel.Text = "Sorumlu Personel"; this.colAPersonel.Width = 150;

            // lblYeniBaslik
            this.lblYeniBaslik.AutoSize = true;
            this.lblYeniBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblYeniBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 200, 255);
            this.lblYeniBaslik.Location = new System.Drawing.Point(10, 210);
            this.lblYeniBaslik.Name = "lblYeniBaslik";
            this.lblYeniBaslik.TabIndex = 2;
            this.lblYeniBaslik.Text = "🚢 Yeni Yanaşma Ata";

            // pnlAtama
            this.pnlAtama.BackColor = System.Drawing.Color.FromArgb(25, 40, 75);
            this.pnlAtama.Controls.Add(this.lblGemiBaslik);
            this.pnlAtama.Controls.Add(this.cmbGemi);
            this.pnlAtama.Controls.Add(this.lblRihtimBaslik);
            this.pnlAtama.Controls.Add(this.cmbRihtim);
            this.pnlAtama.Controls.Add(this.lblSorumluBaslik);
            this.pnlAtama.Controls.Add(this.cmbPersonel);
            this.pnlAtama.Controls.Add(this.btnYanastur);
            this.pnlAtama.Controls.Add(this.btnAyril);
            this.pnlAtama.Controls.Add(this.lblDurumBilgi);
            this.pnlAtama.Location = new System.Drawing.Point(10, 235);
            this.pnlAtama.Name = "pnlAtama";
            this.pnlAtama.Size = new System.Drawing.Size(920, 90);
            this.pnlAtama.TabIndex = 3;

            // lblGemiBaslik
            this.lblGemiBaslik.AutoSize = true;
            this.lblGemiBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGemiBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 200, 255);
            this.lblGemiBaslik.Location = new System.Drawing.Point(10, 15);
            this.lblGemiBaslik.Name = "lblGemiBaslik";
            this.lblGemiBaslik.TabIndex = 0;
            this.lblGemiBaslik.Text = "Gemi:";

            // cmbGemi
            this.cmbGemi.BackColor = System.Drawing.Color.FromArgb(40, 60, 100);
            this.cmbGemi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGemi.ForeColor = System.Drawing.Color.White;
            this.cmbGemi.Location = new System.Drawing.Point(60, 12);
            this.cmbGemi.Name = "cmbGemi";
            this.cmbGemi.Size = new System.Drawing.Size(220, 23);
            this.cmbGemi.TabIndex = 1;

            // lblRihtimBaslik
            this.lblRihtimBaslik.AutoSize = true;
            this.lblRihtimBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRihtimBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 200, 255);
            this.lblRihtimBaslik.Location = new System.Drawing.Point(300, 15);
            this.lblRihtimBaslik.Name = "lblRihtimBaslik";
            this.lblRihtimBaslik.TabIndex = 2;
            this.lblRihtimBaslik.Text = "Rıhtım:";

            // cmbRihtim
            this.cmbRihtim.BackColor = System.Drawing.Color.FromArgb(40, 60, 100);
            this.cmbRihtim.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRihtim.ForeColor = System.Drawing.Color.White;
            this.cmbRihtim.Location = new System.Drawing.Point(355, 12);
            this.cmbRihtim.Name = "cmbRihtim";
            this.cmbRihtim.Size = new System.Drawing.Size(220, 23);
            this.cmbRihtim.TabIndex = 3;

            // lblSorumluBaslik
            this.lblSorumluBaslik.AutoSize = true;
            this.lblSorumluBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSorumluBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 200, 255);
            this.lblSorumluBaslik.Location = new System.Drawing.Point(590, 15);
            this.lblSorumluBaslik.Name = "lblSorumluBaslik";
            this.lblSorumluBaslik.TabIndex = 4;
            this.lblSorumluBaslik.Text = "Sorumlu:";

            // cmbPersonel
            this.cmbPersonel.BackColor = System.Drawing.Color.FromArgb(40, 60, 100);
            this.cmbPersonel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPersonel.ForeColor = System.Drawing.Color.White;
            this.cmbPersonel.Location = new System.Drawing.Point(650, 12);
            this.cmbPersonel.Name = "cmbPersonel";
            this.cmbPersonel.Size = new System.Drawing.Size(220, 23);
            this.cmbPersonel.TabIndex = 5;

            // btnYanastur
            this.btnYanastur.BackColor = System.Drawing.Color.FromArgb(20, 100, 60);
            this.btnYanastur.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYanastur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYanastur.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnYanastur.ForeColor = System.Drawing.Color.White;
            this.btnYanastur.Location = new System.Drawing.Point(10, 50);
            this.btnYanastur.Name = "btnYanastur";
            this.btnYanastur.Size = new System.Drawing.Size(160, 35);
            this.btnYanastur.TabIndex = 6;
            this.btnYanastur.Text = "⚓ Yanaştır";
            this.btnYanastur.UseVisualStyleBackColor = false;
            this.btnYanastur.Click += new System.EventHandler(this.BtnYanastur_Click);

            // btnAyril
            this.btnAyril.BackColor = System.Drawing.Color.FromArgb(120, 60, 20);
            this.btnAyril.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAyril.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAyril.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAyril.ForeColor = System.Drawing.Color.White;
            this.btnAyril.Location = new System.Drawing.Point(185, 50);
            this.btnAyril.Name = "btnAyril";
            this.btnAyril.Size = new System.Drawing.Size(160, 35);
            this.btnAyril.TabIndex = 7;
            this.btnAyril.Text = "🚀 Ayrılış Yap";
            this.btnAyril.UseVisualStyleBackColor = false;
            this.btnAyril.Click += new System.EventHandler(this.BtnAyril_Click);

            // lblDurumBilgi
            this.lblDurumBilgi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblDurumBilgi.ForeColor = System.Drawing.Color.LightGreen;
            this.lblDurumBilgi.Location = new System.Drawing.Point(360, 55);
            this.lblDurumBilgi.Name = "lblDurumBilgi";
            this.lblDurumBilgi.Size = new System.Drawing.Size(550, 25);
            this.lblDurumBilgi.TabIndex = 8;
            this.lblDurumBilgi.Text = "";

            // lblTumKayitlarBaslik
            this.lblTumKayitlarBaslik.AutoSize = true;
            this.lblTumKayitlarBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTumKayitlarBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 200, 255);
            this.lblTumKayitlarBaslik.Location = new System.Drawing.Point(10, 340);
            this.lblTumKayitlarBaslik.Name = "lblTumKayitlarBaslik";
            this.lblTumKayitlarBaslik.TabIndex = 4;
            this.lblTumKayitlarBaslik.Text = "📋 Tüm Yanaşma Kayıtları";

            // listeKayit
            this.listeKayit.BackColor = System.Drawing.Color.FromArgb(30, 45, 80);
            this.listeKayit.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colKId, this.colKGemi, this.colKRihtim,
                this.colKYanasma, this.colKAyrilik, this.colKSorumlu, this.colKDurum });
            this.listeKayit.ForeColor = System.Drawing.Color.White;
            this.listeKayit.FullRowSelect = true;
            this.listeKayit.GridLines = true;
            this.listeKayit.Location = new System.Drawing.Point(10, 365);
            this.listeKayit.Name = "listeKayit";
            this.listeKayit.Size = new System.Drawing.Size(920, 180);
            this.listeKayit.TabIndex = 5;
            this.listeKayit.UseCompatibleStateImageBehavior = false;
            this.listeKayit.View = System.Windows.Forms.View.Details;

            this.colKId.Text = "ID"; this.colKId.Width = 50;
            this.colKGemi.Text = "Gemi"; this.colKGemi.Width = 150;
            this.colKRihtim.Text = "Rıhtım"; this.colKRihtim.Width = 150;
            this.colKYanasma.Text = "Yanaşma"; this.colKYanasma.Width = 130;
            this.colKAyrilik.Text = "Ayrılış"; this.colKAyrilik.Width = 130;
            this.colKSorumlu.Text = "Sorumlu"; this.colKSorumlu.Width = 140;
            this.colKDurum.Text = "Durum"; this.colKDurum.Width = 80;

            // btnKapat
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(60, 60, 80);
            this.btnKapat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.ForeColor = System.Drawing.Color.White;
            this.btnKapat.Location = new System.Drawing.Point(800, 560);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(140, 40);
            this.btnKapat.TabIndex = 6;
            this.btnKapat.Text = "✖ Kapat";
            this.btnKapat.UseVisualStyleBackColor = false;

            // KoordinasyonFormu
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(20, 32, 60);
            this.ClientSize = new System.Drawing.Size(950, 620);
            this.Controls.Add(this.lblAktifBaslik);
            this.Controls.Add(this.listeAktif);
            this.Controls.Add(this.lblYeniBaslik);
            this.Controls.Add(this.pnlAtama);
            this.Controls.Add(this.lblTumKayitlarBaslik);
            this.Controls.Add(this.listeKayit);
            this.Controls.Add(this.btnKapat);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "KoordinasyonFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "📋 Yanaşma Koordinasyonu";
            this.pnlAtama.ResumeLayout(false);
            this.pnlAtama.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblAktifBaslik;
        private System.Windows.Forms.ListView listeAktif;
        private System.Windows.Forms.ColumnHeader colAKayitId;
        private System.Windows.Forms.ColumnHeader colAGemi;
        private System.Windows.Forms.ColumnHeader colAGemiTur;
        private System.Windows.Forms.ColumnHeader colARihtim;
        private System.Windows.Forms.ColumnHeader colAYanasmaSaati;
        private System.Windows.Forms.ColumnHeader colAPersonel;
        private System.Windows.Forms.Label lblYeniBaslik;
        private System.Windows.Forms.Panel pnlAtama;
        private System.Windows.Forms.Label lblGemiBaslik;
        private System.Windows.Forms.ComboBox cmbGemi;
        private System.Windows.Forms.Label lblRihtimBaslik;
        private System.Windows.Forms.ComboBox cmbRihtim;
        private System.Windows.Forms.Label lblSorumluBaslik;
        private System.Windows.Forms.ComboBox cmbPersonel;
        private System.Windows.Forms.Button btnYanastur;
        private System.Windows.Forms.Button btnAyril;
        private System.Windows.Forms.Label lblDurumBilgi;
        private System.Windows.Forms.Label lblTumKayitlarBaslik;
        private System.Windows.Forms.ListView listeKayit;
        private System.Windows.Forms.ColumnHeader colKId;
        private System.Windows.Forms.ColumnHeader colKGemi;
        private System.Windows.Forms.ColumnHeader colKRihtim;
        private System.Windows.Forms.ColumnHeader colKYanasma;
        private System.Windows.Forms.ColumnHeader colKAyrilik;
        private System.Windows.Forms.ColumnHeader colKSorumlu;
        private System.Windows.Forms.ColumnHeader colKDurum;
        private System.Windows.Forms.Button btnKapat;
    }
}
