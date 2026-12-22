using System;
using System.Drawing;
using System.Windows.Forms;
using HarborManagementSystem.Models;
using HarborManagementSystem.Services;

namespace HarborManagementSystem.Forms
{
    public partial class RihtimFormu : Form
    {
        public RihtimFormu()
        {
            InitializeComponent();
            cmbRihtimTur.SelectedIndex = 0;
            btnKapat.Click += (s, e) => this.Close();
            RihtimlariYukle();
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string ad = txtAd.Text.Trim();
                if (string.IsNullOrEmpty(ad))
                { MessageBox.Show("Rıhtım adı zorunludur.", "Uyarı"); return; }

                double maxUzunluk = double.Parse(txtMaxUzunluk.Text);
                double maxTonaj = double.Parse(txtMaxTonaj.Text);
                Rihtim yeniRihtim = null;

                switch (cmbRihtimTur.SelectedItem.ToString())
                {
                    case "Kargo Rıhtımı": yeniRihtim = new KargoRihtimi(ad, maxUzunluk, maxTonaj); break;
                    case "Yolcu Terminali": yeniRihtim = new YolcuTerminali(ad, maxUzunluk, maxTonaj); break;
                    case "Yakıt Rıhtımı": yeniRihtim = new YakitRihtimi(ad, maxUzunluk, maxTonaj); break;
                }

                LimanYoneticisi.Ornek.RihtimEkle(yeniRihtim);
                RihtimlariYukle();
                txtAd.Text = txtMaxUzunluk.Text = txtMaxTonaj.Text = "";
                MessageBox.Show($"{ad} eklendi!", "Başarılı");
            }
            catch (Exception hata) { MessageBox.Show("Hata: " + hata.Message, "Hata"); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (listeGorunu.SelectedItems.Count == 0)
            { MessageBox.Show("Silmek için rıhtım seçin.", "Uyarı"); return; }

            int id = int.Parse(listeGorunu.SelectedItems[0].Text);
            try
            {
                LimanYoneticisi.Ornek.RihtimSil(id);
                RihtimlariYukle();
            }
            catch (Exception hata) { MessageBox.Show(hata.Message, "Hata"); }
        }

        private void RihtimlariYukle()
        {
            listeGorunu.Items.Clear();
            foreach (var r in LimanYoneticisi.Ornek.TumRihtimlariGetir())
            {
                var satir = new ListViewItem(r.Id.ToString());
                satir.SubItems.Add(r.RihtimAdi);
                satir.SubItems.Add(r.RihtimTurunuGetir());
                satir.SubItems.Add(r.MaxUzunluk + "m");
                satir.SubItems.Add(r.MaxTonaj + " GT");
                satir.SubItems.Add(r.DoluMu
                    ? $"DOLU ({r.MevcutGemi?.GemiAdi})"
                    : "BOŞ");
                satir.ForeColor = r.DoluMu ? Color.Salmon : Color.LightGreen;
                listeGorunu.Items.Add(satir);
            }
        }
    }
}