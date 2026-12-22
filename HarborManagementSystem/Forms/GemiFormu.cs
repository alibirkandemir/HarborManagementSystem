using System;
using System.Drawing;
using System.Windows.Forms;
using HarborManagementSystem.Models;
using HarborManagementSystem.Services;

namespace HarborManagementSystem.Forms
{
    public partial class GemiFormu : Form
    {
        public GemiFormu()
        {
            InitializeComponent();
            cmbTur.SelectedIndex = 0;
            btnKapat.Click += (s, e) => this.Close();
            GemileriYukle();
        }

        private void CmbTur_Degisti(object sender, EventArgs e)
        {
            switch (cmbTur.SelectedItem.ToString())
            {
                case "Kargo": lblEkBilgi.Text = "Kargo(ton):"; break;
                case "Tanker": lblEkBilgi.Text = "Yük Tipi:"; break;
                case "Yolcu": lblEkBilgi.Text = "Yolcu Sayısı:"; break;
                case "Konteyner": lblEkBilgi.Text = "Konteyner(TEU):"; break;
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string ad = txtAd.Text.Trim();
                string bayrak = txtBayrak.Text.Trim();

                if (string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(bayrak))
                { MessageBox.Show("Gemi adı ve bayrak zorunludur.", "Uyarı"); return; }

                double uzunluk = double.Parse(txtUzunluk.Text);
                double tonaj = double.Parse(txtTonaj.Text);
                int kapasite = int.Parse(txtKapasite.Text);
                string ekBilgi = txtEkBilgi.Text.Trim();
                Gemi yeniGemi = null;

                switch (cmbTur.SelectedItem.ToString())
                {
                    case "Kargo":
                        yeniGemi = new KargoGemisi(ad, bayrak, uzunluk, tonaj, kapasite, double.Parse(ekBilgi));
                        break;
                    case "Tanker":
                        yeniGemi = new TankerGemisi(ad, bayrak, uzunluk, tonaj, kapasite, ekBilgi);
                        break;
                    case "Yolcu":
                        yeniGemi = new YolcuGemisi(ad, bayrak, uzunluk, tonaj, kapasite, int.Parse(ekBilgi));
                        break;
                    case "Konteyner":
                        yeniGemi = new KonteynerGemisi(ad, bayrak, uzunluk, tonaj, kapasite, int.Parse(ekBilgi));
                        break;
                }

                LimanYoneticisi.Ornek.GemiEkle(yeniGemi);
                GemileriYukle();
                AlanlariTemizle();
                MessageBox.Show($"{ad} başarıyla eklendi!", "Başarılı");
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata: " + hata.Message, "Hata");
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (listeGorunu.SelectedItems.Count == 0)
            { MessageBox.Show("Silmek için gemi seçin.", "Uyarı"); return; }

            int id = int.Parse(listeGorunu.SelectedItems[0].Text);
            try
            {
                LimanYoneticisi.Ornek.GemiSil(id);
                GemileriYukle();
                MessageBox.Show("Gemi silindi.", "Başarılı");
            }
            catch (Exception hata) { MessageBox.Show(hata.Message, "Hata"); }
        }

        private void GemileriYukle()
        {
            listeGorunu.Items.Clear();
            foreach (var g in LimanYoneticisi.Ornek.TumGemileriGetir())
            {
                var satir = new ListViewItem(g.Id.ToString());
                satir.SubItems.Add(g.GemiAdi);
                satir.SubItems.Add(g.GemiTurunuGetir());
                satir.SubItems.Add(g.Bayrak);
                satir.SubItems.Add(g.Uzunluk.ToString());
                satir.SubItems.Add(g.Tonaj.ToString());
                satir.SubItems.Add(g.Durum.ToString());

                if (g.Durum == YanasmaDurumu.Yanasmis)
                    satir.ForeColor = Color.LightGreen;
                else if (g.Durum == YanasmaDurumu.Bekliyor)
                    satir.ForeColor = Color.Yellow;
                else if (g.Durum == YanasmaDurumu.Ayrilmis)
                    satir.ForeColor = Color.Gray;
                else
                    satir.ForeColor = Color.White;
                listeGorunu.Items.Add(satir);
            }
        }

        private void AlanlariTemizle()
        {
            txtAd.Text = txtBayrak.Text = txtUzunluk.Text =
            txtTonaj.Text = txtKapasite.Text = txtEkBilgi.Text = "";
        }
    }
}