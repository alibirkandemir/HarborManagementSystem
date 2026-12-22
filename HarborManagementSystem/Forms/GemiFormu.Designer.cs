using System.Drawing;
using System.Windows.Forms;

namespace HarborManagementSystem.Forms
{
    partial class GemiFormu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listeGorunu = new System.Windows.Forms.ListView();
            this.colId = new System.Windows.Forms.ColumnHeader();
            this.colAd = new System.Windows.Forms.ColumnHeader();
            this.colTur = new System.Windows.Forms.ColumnHeader();
            this.colBayrak = new System.Windows.Forms.ColumnHeader();
            this.colUzunluk = new System.Windows.Forms.ColumnHeader();
            this.colTonaj = new System.Windows.Forms.ColumnHeader();
            this.colDurum = new System.Windows.Forms.ColumnHeader();
            this.lblTurBaslik = new System.Windows.Forms.Label();
            this.cmbTur = new System.Windows.Forms.ComboBox();
            this.lblAdBaslik = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblBayrakBaslik = new System.Windows.Forms.Label();
            this.txtBayrak = new System.Windows.Forms.TextBox();
            this.lblUzunlukBaslik = new System.Windows.Forms.Label();
            this.txtUzunluk = new System.Windows.Forms.TextBox();
            this.lblTonajBaslik = new System.Windows.Forms.Label();
            this.txtTonaj = new System.Windows.Forms.TextBox();
            this.lblKapasiteBaslik = new System.Windows.Forms.Label();
            this.txtKapasite = new System.Windows.Forms.TextBox();
            this.lblEkBilgi = new System.Windows.Forms.Label();
            this.txtEkBilgi = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // listeGorunu
            this.listeGorunu.BackColor = System.Drawing.Color.FromArgb(30, 45, 80);
            this.listeGorunu.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colId, this.colAd, this.colTur, this.colBayrak,
                this.colUzunluk, this.colTonaj, this.colDurum });
            this.listeGorunu.ForeColor = System.Drawing.Color.White;
            this.listeGorunu.FullRowSelect = true;
            this.listeGorunu.GridLines = true;
            this.listeGorunu.Location = new System.Drawing.Point(10, 10);
            this.listeGorunu.Name = "listeGorunu";
            this.listeGorunu.Size = new System.Drawing.Size(860, 300);
            this.listeGorunu.TabIndex = 0;
            this.listeGorunu.UseCompatibleStateImageBehavior = false;
            this.listeGorunu.View = System.Windows.Forms.View.Details;

            // Kolonlar
            this.colId.Text = "ID"; this.colId.Width = 40;
            this.colAd.Text = "Ad"; this.colAd.Width = 160;
            this.colTur.Text = "Tür"; this.colTur.Width = 130;
            this.colBayrak.Text = "Bayrak"; this.colBayrak.Width = 90;
            this.colUzunluk.Text = "Uzunluk(m)"; this.colUzunluk.Width = 90;
            this.colTonaj.Text = "Tonaj(GT)"; this.colTonaj.Width = 90;
            this.colDurum.Text = "Durum"; this.colDurum.Width = 120;

            // lblTurBaslik
            this.lblTurBaslik.AutoSize = true;
            this.lblTurBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTurBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 200, 255);
            this.lblTurBaslik.Location = new System.Drawing.Point(10, 325);
            this.lblTurBaslik.Name = "lblTurBaslik";
            this.lblTurBaslik.Size = new System.Drawing.Size(65, 15);
            this.lblTurBaslik.TabIndex = 1;
            this.lblTurBaslik.Text = "Gemi Türü:";

            // cmbTur
            this.cmbTur.BackColor = System.Drawing.Color.FromArgb(40, 60, 100);
            this.cmbTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTur.ForeColor = System.Drawing.Color.White;
            this.cmbTur.Items.AddRange(new object[] { "Kargo", "Tanker", "Yolcu", "Konteyner" });
            this.cmbTur.Location = new System.Drawing.Point(110, 322);
            this.cmbTur.Name = "cmbTur";
            this.cmbTur.Size = new System.Drawing.Size(150, 23);
            this.cmbTur.TabIndex = 2;
            this.cmbTur.SelectedIndexChanged += new System.EventHandler(this.CmbTur_Degisti);

            // lblAdBaslik
            this.lblAdBaslik.AutoSize = true;
            this.lblAdBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAdBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 200, 255);
            this.lblAdBaslik.Location = new System.Drawing.Point(270, 325);
            this.lblAdBaslik.Name = "lblAdBaslik";
            this.lblAdBaslik.TabIndex = 3;
            this.lblAdBaslik.Text = "Ad:";

            // txtAd
            this.txtAd.BackColor = System.Drawing.Color.FromArgb(40, 60, 100);
            this.txtAd.ForeColor = System.Drawing.Color.White;
            this.txtAd.Location = new System.Drawing.Point(280, 322);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(110, 23);
            this.txtAd.TabIndex = 4;

            // lblBayrakBaslik
            this.lblBayrakBaslik.AutoSize = true;
            this.lblBayrakBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBayrakBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 200, 255);
            this.lblBayrakBaslik.Location = new System.Drawing.Point(440, 325);
            this.lblBayrakBaslik.Name = "lblBayrakBaslik";
            this.lblBayrakBaslik.TabIndex = 5;
            this.lblBayrakBaslik.Text = "Bayrak:";

            // txtBayrak
            this.txtBayrak.BackColor = System.Drawing.Color.FromArgb(40, 60, 100);
            this.txtBayrak.ForeColor = System.Drawing.Color.White;
            this.txtBayrak.Location = new System.Drawing.Point(450, 322);
            this.txtBayrak.Name = "txtBayrak";
            this.txtBayrak.Size = new System.Drawing.Size(110, 23);
            this.txtBayrak.TabIndex = 6;

            // lblUzunlukBaslik
            this.lblUzunlukBaslik.AutoSize = true;
            this.lblUzunlukBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUzunlukBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 200, 255);
            this.lblUzunlukBaslik.Location = new System.Drawing.Point(588, 325);
            this.lblUzunlukBaslik.Name = "lblUzunlukBaslik";
            this.lblUzunlukBaslik.TabIndex = 7;
            this.lblUzunlukBaslik.Text = "Uzunluk:";

            // txtUzunluk
            this.txtUzunluk.BackColor = System.Drawing.Color.FromArgb(40, 60, 100);
            this.txtUzunluk.ForeColor = System.Drawing.Color.White;
            this.txtUzunluk.Location = new System.Drawing.Point(600, 322);
            this.txtUzunluk.Name = "txtUzunluk";
            this.txtUzunluk.Size = new System.Drawing.Size(110, 23);
            this.txtUzunluk.TabIndex = 8;

            // lblTonajBaslik
            this.lblTonajBaslik.AutoSize = true;
            this.lblTonajBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTonajBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 200, 255);
            this.lblTonajBaslik.Location = new System.Drawing.Point(710, 325);
            this.lblTonajBaslik.Name = "lblTonajBaslik";
            this.lblTonajBaslik.TabIndex = 9;
            this.lblTonajBaslik.Text = "Tonaj:";

            // txtTonaj
            this.txtTonaj.BackColor = System.Drawing.Color.FromArgb(40, 60, 100);
            this.txtTonaj.ForeColor = System.Drawing.Color.White;
            this.txtTonaj.Location = new System.Drawing.Point(720, 322);
            this.txtTonaj.Name = "txtTonaj";
            this.txtTonaj.Size = new System.Drawing.Size(110, 23);
            this.txtTonaj.TabIndex = 10;

            // lblKapasiteBaslik
            this.lblKapasiteBaslik.AutoSize = true;
            this.lblKapasiteBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKapasiteBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 200, 255);
            this.lblKapasiteBaslik.Location = new System.Drawing.Point(10, 378);
            this.lblKapasiteBaslik.Name = "lblKapasiteBaslik";
            this.lblKapasiteBaslik.TabIndex = 11;
            this.lblKapasiteBaslik.Text = "Kapasite:";

            // txtKapasite
            this.txtKapasite.BackColor = System.Drawing.Color.FromArgb(40, 60, 100);
            this.txtKapasite.ForeColor = System.Drawing.Color.White;
            this.txtKapasite.Location = new System.Drawing.Point(10, 375);
            this.txtKapasite.Name = "txtKapasite";
            this.txtKapasite.Size = new System.Drawing.Size(110, 23);
            this.txtKapasite.TabIndex = 12;

            // lblEkBilgi
            this.lblEkBilgi.AutoSize = true;
            this.lblEkBilgi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEkBilgi.ForeColor = System.Drawing.Color.FromArgb(150, 200, 255);
            this.lblEkBilgi.Location = new System.Drawing.Point(170, 378);
            this.lblEkBilgi.Name = "lblEkBilgi";
            this.lblEkBilgi.TabIndex = 13;
            this.lblEkBilgi.Text = "Kargo(ton):";

            // txtEkBilgi
            this.txtEkBilgi.BackColor = System.Drawing.Color.FromArgb(40, 60, 100);
            this.txtEkBilgi.ForeColor = System.Drawing.Color.White;
            this.txtEkBilgi.Location = new System.Drawing.Point(280, 375);
            this.txtEkBilgi.Name = "txtEkBilgi";
            this.txtEkBilgi.Size = new System.Drawing.Size(110, 23);
            this.txtEkBilgi.TabIndex = 14;

            // btnEkle
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(30, 100, 60);
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(10, 430);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(140, 40);
            this.btnEkle.TabIndex = 15;
            this.btnEkle.Text = "➕ Gemi Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.BtnEkle_Click);

            // btnSil
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(120, 30, 30);
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(160, 430);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(140, 40);
            this.btnSil.TabIndex = 16;
            this.btnSil.Text = "🗑️ Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.BtnSil_Click);

            // btnKapat
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(60, 60, 80);
            this.btnKapat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnKapat.ForeColor = System.Drawing.Color.White;
            this.btnKapat.Location = new System.Drawing.Point(750, 430);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(140, 40);
            this.btnKapat.TabIndex = 17;
            this.btnKapat.Text = "✖ Kapat";
            this.btnKapat.UseVisualStyleBackColor = false;

            // GemiFormu
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(20, 32, 60);
            this.ClientSize = new System.Drawing.Size(884, 491);
            this.Controls.Add(this.listeGorunu);
            this.Controls.Add(this.lblTurBaslik);
            this.Controls.Add(this.cmbTur);
            this.Controls.Add(this.lblAdBaslik);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.lblBayrakBaslik);
            this.Controls.Add(this.txtBayrak);
            this.Controls.Add(this.lblUzunlukBaslik);
            this.Controls.Add(this.txtUzunluk);
            this.Controls.Add(this.lblTonajBaslik);
            this.Controls.Add(this.txtTonaj);
            this.Controls.Add(this.lblKapasiteBaslik);
            this.Controls.Add(this.txtKapasite);
            this.Controls.Add(this.lblEkBilgi);
            this.Controls.Add(this.txtEkBilgi);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnKapat);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "GemiFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "🚢 Gemi Yönetimi";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ListView listeGorunu;
        private System.Windows.Forms.ColumnHeader colId;
        private System.Windows.Forms.ColumnHeader colAd;
        private System.Windows.Forms.ColumnHeader colTur;
        private System.Windows.Forms.ColumnHeader colBayrak;
        private System.Windows.Forms.ColumnHeader colUzunluk;
        private System.Windows.Forms.ColumnHeader colTonaj;
        private System.Windows.Forms.ColumnHeader colDurum;
        private System.Windows.Forms.Label lblTurBaslik;
        private System.Windows.Forms.ComboBox cmbTur;
        private System.Windows.Forms.Label lblAdBaslik;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblBayrakBaslik;
        private System.Windows.Forms.TextBox txtBayrak;
        private System.Windows.Forms.Label lblUzunlukBaslik;
        private System.Windows.Forms.TextBox txtUzunluk;
        private System.Windows.Forms.Label lblTonajBaslik;
        private System.Windows.Forms.TextBox txtTonaj;
        private System.Windows.Forms.Label lblKapasiteBaslik;
        private System.Windows.Forms.TextBox txtKapasite;
        private System.Windows.Forms.Label lblEkBilgi;
        private System.Windows.Forms.TextBox txtEkBilgi;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnKapat;
    }
}
