using System;
using System.Drawing;
using System.Windows.Forms;
using HarborManagementSystem.Models;
using HarborManagementSystem.Services;

namespace HarborManagementSystem.Forms
{
    public partial class PersonelFormu : Form
    {
        public PersonelFormu()
        {
            InitializeComponent();
            cmbRol.SelectedIndex = 0;
            btnKapat.Click += (s, e) => this.Close();
            PersoneliYukle();
        }

        private void CmbRol_Degisti(object sender, EventArgs e)
        {
            bool limanMemuruMu = cmbRol.SelectedItem.ToString() == "Liman Memuru";
            lblDepartman.Visible = limanMemuruMu;
            txtDepartman.Visible = limanMemuruMu;
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string ad = txtAd.Text.Trim();
                string rozet = txtRozet.Text.Trim();

                if (string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(rozet))
                { MessageBox.Show("Ad ve rozet numarası zorunludur.", "Uyarı"); return; }

                Personel yeniPersonel = null;
                switch (cmbRol.SelectedItem.ToString())
                {
                    case "Liman Kaptanı":
                        yeniPersonel = new LimanKaptani(ad, rozet);
                        break;
                    case "Pilot":
                        yeniPersonel = new Pilot(ad, rozet);
                        break;
                    case "Liman Memuru":
                        string dep = txtDepartman.Text.Trim();
                        if (string.IsNullOrEmpty(dep))
                        { MessageBox.Show("Departman alanı zorunludur.", "Uyarı"); return; }
                        yeniPersonel = new LimanMemuru(ad, rozet, dep);
                        break;
                }

                LimanYoneticisi.Ornek.PersonelEkle(yeniPersonel);
                PersoneliYukle();
                txtAd.Text = txtRozet.Text = txtDepartman.Text = "";
                MessageBox.Show($"{ad} eklendi!", "Başarılı");
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata: " + hata.Message, "Hata");
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (listeGorunu.SelectedItems.Count == 0)
            { MessageBox.Show("Silmek için personel seçin.", "Uyarı"); return; }

            int id = int.Parse(listeGorunu.SelectedItems[0].Text);
            try
            {
                LimanYoneticisi.Ornek.PersonelSil(id);
                PersoneliYukle();
                MessageBox.Show("Personel silindi.", "Başarılı");
            }
            catch (Exception hata) { MessageBox.Show(hata.Message, "Hata"); }
        }

        private void PersoneliYukle()
        {
            listeGorunu.Items.Clear();
            foreach (var p in LimanYoneticisi.Ornek.TumPersoneliGetir())
            {
                var satir = new ListViewItem(p.Id.ToString());
                satir.SubItems.Add(p.TamAdi);
                satir.SubItems.Add(p.RolunuGetir());
                satir.SubItems.Add(p.RozetNumarasi);
                satir.SubItems.Add(p.GorevdeMi ? "Müsait" : "Görevde");
                satir.ForeColor = p.GorevdeMi ? Color.LightGreen : Color.Orange;
                listeGorunu.Items.Add(satir);
            }
        }
    }
}