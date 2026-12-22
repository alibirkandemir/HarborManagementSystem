using System.Drawing;
using System.Windows.Forms;

namespace HarborManagementSystem.Forms
{
    partial class RihtimFormu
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
            this.colMaxUzunluk = new System.Windows.Forms.ColumnHeader();
            this.colMaxTonaj = new System.Windows.Forms.ColumnHeader();
            this.colDurum = new System.Windows.Forms.ColumnHeader();
            this.lblTurBaslik = new System.Windows.Forms.Label();
            this.cmbRihtimTur = new System.Windows.Forms.ComboBox();
            this.lblAdBaslik = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblMaxBoyBaslik = new System.Windows.Forms.Label();
            this.txtMaxUzunluk = new System.Windows.Forms.TextBox();
            this.lblMaxTonajBaslik = new System.Windows.Forms.Label();
            this.txtMaxTonaj = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // listeGorunu
            this.listeGorunu.BackColor = System.Drawing.Color.FromArgb(30, 45, 80);
            this.listeGorunu.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colId, this.colAd, this.colTur,
                this.colMaxUzunluk, this.colMaxTonaj, this.colDurum });
            this.listeGorunu.ForeColor = System.Drawing.Color.White;
            this.listeGorunu.FullRowSelect = true;
            this.listeGorunu.GridLines = true;
            this.listeGorunu.Location = new System.Drawing.Point(10, 10);
            this.listeGorunu.Name = "listeGorunu";
            this.listeGorunu.Size = new System.Drawing.Size(760, 300);
            this.listeGorunu.TabIndex = 0;
            this.listeGorunu.UseCompatibleStateImageBehavior = false;
            this.listeGorunu.View = System.Windows.Forms.View.Details;

            this.colId.Text = "ID"; this.colId.Width = 40;
            this.colAd.Text = "Rıhtım Adı"; this.colAd.Width = 180;
            this.colTur.Text = "Tür"; this.colTur.Width = 140;
            this.colMaxUzunluk.Text = "Max Uzunluk"; this.colMaxUzunluk.Width = 100;
            this.colMaxTonaj.Text = "Max Tonaj"; this.colMaxTonaj.Width = 100;
            this.colDurum.Text = "Durum"; this.colDurum.Width = 160;

            // lblTurBaslik
            this.lblTurBaslik.AutoSize = true;
            this.lblTurBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTurBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 200, 255);
            this.lblTurBaslik.Location = new System.Drawing.Point(10, 333);
            this.lblTurBaslik.Name = "lblTurBaslik";
            this.lblTurBaslik.TabIndex = 1;
            this.lblTurBaslik.Text = "Tür:";

            // cmbRihtimTur
            this.cmbRihtimTur.BackColor = System.Drawing.Color.FromArgb(40, 60, 100);
            this.cmbRihtimTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRihtimTur.ForeColor = System.Drawing.Color.White;
            this.cmbRihtimTur.Items.AddRange(new object[] { "Kargo Rıhtımı", "Yolcu Terminali", "Yakıt Rıhtımı" });
            this.cmbRihtimTur.Location = new System.Drawing.Point(110, 330);
            this.cmbRihtimTur.Name = "cmbRihtimTur";
            this.cmbRihtimTur.Size = new System.Drawing.Size(150, 23);
            this.cmbRihtimTur.TabIndex = 2;

            // lblAdBaslik
            this.lblAdBaslik.AutoSize = true;
            this.lblAdBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAdBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 200, 255);
            this.lblAdBaslik.Location = new System.Drawing.Point(270, 333);
            this.lblAdBaslik.Name = "lblAdBaslik";
            this.lblAdBaslik.TabIndex = 3;
            this.lblAdBaslik.Text = "Ad:";

            // txtAd
            this.txtAd.BackColor = System.Drawing.Color.FromArgb(40, 60, 100);
            this.txtAd.ForeColor = System.Drawing.Color.White;
            this.txtAd.Location = new System.Drawing.Point(310, 330);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(150, 23);
            this.txtAd.TabIndex = 4;

            // lblMaxBoyBaslik
            this.lblMaxBoyBaslik.AutoSize = true;
            this.lblMaxBoyBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMaxBoyBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 200, 255);
            this.lblMaxBoyBaslik.Location = new System.Drawing.Point(470, 333);
            this.lblMaxBoyBaslik.Name = "lblMaxBoyBaslik";
            this.lblMaxBoyBaslik.TabIndex = 5;
            this.lblMaxBoyBaslik.Text = "Max Boy(m):";

            // txtMaxUzunluk
            this.txtMaxUzunluk.BackColor = System.Drawing.Color.FromArgb(40, 60, 100);
            this.txtMaxUzunluk.ForeColor = System.Drawing.Color.White;
            this.txtMaxUzunluk.Location = new System.Drawing.Point(480, 330);
            this.txtMaxUzunluk.Name = "txtMaxUzunluk";
            this.txtMaxUzunluk.Size = new System.Drawing.Size(100, 23);
            this.txtMaxUzunluk.TabIndex = 6;

            // lblMaxTonajBaslik
            this.lblMaxTonajBaslik.AutoSize = true;
            this.lblMaxTonajBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMaxTonajBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 200, 255);
            this.lblMaxTonajBaslik.Location = new System.Drawing.Point(590, 333);
            this.lblMaxTonajBaslik.Name = "lblMaxTonajBaslik";
            this.lblMaxTonajBaslik.TabIndex = 7;
            this.lblMaxTonajBaslik.Text = "Max Tonaj:";

            // txtMaxTonaj
            this.txtMaxTonaj.BackColor = System.Drawing.Color.FromArgb(40, 60, 100);
            this.txtMaxTonaj.ForeColor = System.Drawing.Color.White;
            this.txtMaxTonaj.Location = new System.Drawing.Point(600, 330);
            this.txtMaxTonaj.Name = "txtMaxTonaj";
            this.txtMaxTonaj.Size = new System.Drawing.Size(100, 23);
            this.txtMaxTonaj.TabIndex = 8;

            // btnEkle
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(20, 80, 120);
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(10, 390);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(145, 40);
            this.btnEkle.TabIndex = 9;
            this.btnEkle.Text = "➕ Rıhtım Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.BtnEkle_Click);

            // btnSil
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(120, 30, 30);
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(165, 390);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(145, 40);
            this.btnSil.TabIndex = 10;
            this.btnSil.Text = "🗑️ Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.BtnSil_Click);

            // btnKapat
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(60, 60, 80);
            this.btnKapat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.ForeColor = System.Drawing.Color.White;
            this.btnKapat.Location = new System.Drawing.Point(630, 390);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(145, 40);
            this.btnKapat.TabIndex = 11;
            this.btnKapat.Text = "✖ Kapat";
            this.btnKapat.UseVisualStyleBackColor = false;

            // RihtimFormu
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(20, 32, 60);
            this.ClientSize = new System.Drawing.Size(784, 451);
            this.Controls.Add(this.listeGorunu);
            this.Controls.Add(this.lblTurBaslik);
            this.Controls.Add(this.cmbRihtimTur);
            this.Controls.Add(this.lblAdBaslik);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.lblMaxBoyBaslik);
            this.Controls.Add(this.txtMaxUzunluk);
            this.Controls.Add(this.lblMaxTonajBaslik);
            this.Controls.Add(this.txtMaxTonaj);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnKapat);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "RihtimFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "⚓ Rıhtım Yönetimi";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ListView listeGorunu;
        private System.Windows.Forms.ColumnHeader colId;
        private System.Windows.Forms.ColumnHeader colAd;
        private System.Windows.Forms.ColumnHeader colTur;
        private System.Windows.Forms.ColumnHeader colMaxUzunluk;
        private System.Windows.Forms.ColumnHeader colMaxTonaj;
        private System.Windows.Forms.ColumnHeader colDurum;
        private System.Windows.Forms.Label lblTurBaslik;
        private System.Windows.Forms.ComboBox cmbRihtimTur;
        private System.Windows.Forms.Label lblAdBaslik;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblMaxBoyBaslik;
        private System.Windows.Forms.TextBox txtMaxUzunluk;
        private System.Windows.Forms.Label lblMaxTonajBaslik;
        private System.Windows.Forms.TextBox txtMaxTonaj;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnKapat;
    }
}
