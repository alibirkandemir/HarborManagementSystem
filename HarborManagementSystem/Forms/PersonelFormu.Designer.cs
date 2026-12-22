using System.Drawing;
using System.Windows.Forms;

namespace HarborManagementSystem.Forms
{
    partial class PersonelFormu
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
            this.colAdSoyad = new System.Windows.Forms.ColumnHeader();
            this.colRol = new System.Windows.Forms.ColumnHeader();
            this.colRozet = new System.Windows.Forms.ColumnHeader();
            this.colDurum = new System.Windows.Forms.ColumnHeader();
            this.lblRolBaslik = new System.Windows.Forms.Label();
            this.cmbRol = new System.Windows.Forms.ComboBox();
            this.lblAdBaslik = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblRozetBaslik = new System.Windows.Forms.Label();
            this.txtRozet = new System.Windows.Forms.TextBox();
            this.lblDepartman = new System.Windows.Forms.Label();
            this.txtDepartman = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // listeGorunu
            this.listeGorunu.BackColor = System.Drawing.Color.FromArgb(30, 45, 80);
            this.listeGorunu.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colId, this.colAdSoyad, this.colRol, this.colRozet, this.colDurum });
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
            this.colAdSoyad.Text = "Ad Soyad"; this.colAdSoyad.Width = 180;
            this.colRol.Text = "Rol"; this.colRol.Width = 160;
            this.colRozet.Text = "Rozet No"; this.colRozet.Width = 100;
            this.colDurum.Text = "Durum"; this.colDurum.Width = 120;

            // lblRolBaslik
            this.lblRolBaslik.AutoSize = true;
            this.lblRolBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRolBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 200, 255);
            this.lblRolBaslik.Location = new System.Drawing.Point(10, 333);
            this.lblRolBaslik.Name = "lblRolBaslik";
            this.lblRolBaslik.TabIndex = 1;
            this.lblRolBaslik.Text = "Rol:";

            // cmbRol
            this.cmbRol.BackColor = System.Drawing.Color.FromArgb(40, 60, 100);
            this.cmbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRol.ForeColor = System.Drawing.Color.White;
            this.cmbRol.Items.AddRange(new object[] { "Liman Kaptanı", "Pilot", "Liman Memuru" });
            this.cmbRol.Location = new System.Drawing.Point(60, 330);
            this.cmbRol.Name = "cmbRol";
            this.cmbRol.Size = new System.Drawing.Size(160, 23);
            this.cmbRol.TabIndex = 2;
            this.cmbRol.SelectedIndexChanged += new System.EventHandler(this.CmbRol_Degisti);

            // lblAdBaslik
            this.lblAdBaslik.AutoSize = true;
            this.lblAdBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAdBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 200, 255);
            this.lblAdBaslik.Location = new System.Drawing.Point(240, 333);
            this.lblAdBaslik.Name = "lblAdBaslik";
            this.lblAdBaslik.TabIndex = 3;
            this.lblAdBaslik.Text = "Ad Soyad:";

            // txtAd
            this.txtAd.BackColor = System.Drawing.Color.FromArgb(40, 60, 100);
            this.txtAd.ForeColor = System.Drawing.Color.White;
            this.txtAd.Location = new System.Drawing.Point(280, 330);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(180, 23);
            this.txtAd.TabIndex = 4;

            // lblRozetBaslik
            this.lblRozetBaslik.AutoSize = true;
            this.lblRozetBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRozetBaslik.ForeColor = System.Drawing.Color.FromArgb(150, 200, 255);
            this.lblRozetBaslik.Location = new System.Drawing.Point(460, 333);
            this.lblRozetBaslik.Name = "lblRozetBaslik";
            this.lblRozetBaslik.TabIndex = 5;
            this.lblRozetBaslik.Text = "Rozet No:";

            // txtRozet
            this.txtRozet.BackColor = System.Drawing.Color.FromArgb(40, 60, 100);
            this.txtRozet.ForeColor = System.Drawing.Color.White;
            this.txtRozet.Location = new System.Drawing.Point(490, 330);
            this.txtRozet.Name = "txtRozet";
            this.txtRozet.Size = new System.Drawing.Size(120, 23);
            this.txtRozet.TabIndex = 6;

            // lblDepartman
            this.lblDepartman.AutoSize = true;
            this.lblDepartman.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDepartman.ForeColor = System.Drawing.Color.FromArgb(150, 200, 255);
            this.lblDepartman.Location = new System.Drawing.Point(10, 375);
            this.lblDepartman.Name = "lblDepartman";
            this.lblDepartman.TabIndex = 7;
            this.lblDepartman.Text = "Departman:";
            this.lblDepartman.Visible = false;

            // txtDepartman
            this.txtDepartman.BackColor = System.Drawing.Color.FromArgb(40, 60, 100);
            this.txtDepartman.ForeColor = System.Drawing.Color.White;
            this.txtDepartman.Location = new System.Drawing.Point(110, 372);
            this.txtDepartman.Name = "txtDepartman";
            this.txtDepartman.Size = new System.Drawing.Size(150, 23);
            this.txtDepartman.TabIndex = 8;
            this.txtDepartman.Visible = false;

            // btnEkle
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(80, 20, 100);
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(10, 430);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(145, 40);
            this.btnEkle.TabIndex = 9;
            this.btnEkle.Text = "➕ Personel Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.BtnEkle_Click);

            // btnSil
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(120, 30, 30);
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(165, 430);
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
            this.btnKapat.Location = new System.Drawing.Point(625, 430);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(145, 40);
            this.btnKapat.TabIndex = 11;
            this.btnKapat.Text = "✖ Kapat";
            this.btnKapat.UseVisualStyleBackColor = false;

            // PersonelFormu
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(20, 32, 60);
            this.ClientSize = new System.Drawing.Size(784, 491);
            this.Controls.Add(this.listeGorunu);
            this.Controls.Add(this.lblRolBaslik);
            this.Controls.Add(this.cmbRol);
            this.Controls.Add(this.lblAdBaslik);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.lblRozetBaslik);
            this.Controls.Add(this.txtRozet);
            this.Controls.Add(this.lblDepartman);
            this.Controls.Add(this.txtDepartman);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnKapat);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "PersonelFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "👤 Personel Yönetimi";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ListView listeGorunu;
        private System.Windows.Forms.ColumnHeader colId;
        private System.Windows.Forms.ColumnHeader colAdSoyad;
        private System.Windows.Forms.ColumnHeader colRol;
        private System.Windows.Forms.ColumnHeader colRozet;
        private System.Windows.Forms.ColumnHeader colDurum;
        private System.Windows.Forms.Label lblRolBaslik;
        private System.Windows.Forms.ComboBox cmbRol;
        private System.Windows.Forms.Label lblAdBaslik;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblRozetBaslik;
        private System.Windows.Forms.TextBox txtRozet;
        private System.Windows.Forms.Label lblDepartman;
        private System.Windows.Forms.TextBox txtDepartman;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnKapat;
    }
}
