using System;
using System.Drawing;
using System.Windows.Forms;
using HarborManagementSystem.Models;
using HarborManagementSystem.Services;

namespace HarborManagementSystem.Forms
{
    public partial class KoordinasyonFormu : Form
    {
        public KoordinasyonFormu()
        {
            InitializeComponent();
            btnKapat.Click += (s, e) => this.Close();
            ListeleriYukle();
        }

        private void BtnYanastur_Click(object sender, EventArgs e)
        {
            if (cmbGemi.SelectedItem == null || cmbRihtim.SelectedItem == null || cmbPersonel.SelectedItem == null)
            { GostermesajBilgi("⚠ Lütfen tüm alanları seçin.", Color.Orange); return; }

            try
            {
                var gemi = (Gemi)cmbGemi.SelectedItem;
                var rihtim = (Rihtim)cmbRihtim.SelectedItem;
                var personel = (Personel)cmbPersonel.SelectedItem;

                var kayit = LimanYoneticisi.Ornek.RihtimAta(gemi, rihtim, personel);
                GostermesajBilgi($"✅ {gemi.GemiAdi} → {rihtim.RihtimAdi} yanaşması tamamlandı.", Color.LightGreen);
                ListeleriYukle();
            }
            catch (Exception hata)
            {
                GostermesajBilgi("❌ " + hata.Message, Color.Salmon);
            }
        }

        private void BtnAyril_Click(object sender, EventArgs e)
        {
            if (listeAktif.SelectedItems.Count == 0)
            { GostermesajBilgi("⚠ Ayrılış için aktif listeden kayıt seçin.", Color.Orange); return; }

            int kayitId = int.Parse(listeAktif.SelectedItems[0].Text);
            var aktifKayitlar = LimanYoneticisi.Ornek.AktifKayitlariGetir();
            var kayit = aktifKayitlar.Find(k => k.Id == kayitId);

            if (kayit == null)
            { GostermesajBilgi("⚠ Kayıt bulunamadı.", Color.Orange); return; }

            LimanYoneticisi.Ornek.AyrilisTamamla(kayit);
            GostermesajBilgi($"🚀 {kayit.Gemi.GemiAdi} limandan ayrıldı.", Color.LightBlue);
            ListeleriYukle();
        }

        private void ListeleriYukle()
        {
            listeAktif.Items.Clear();
            foreach (var k in LimanYoneticisi.Ornek.AktifKayitlariGetir())
            {
                var satir = new ListViewItem(k.Id.ToString());
                satir.SubItems.Add(k.Gemi.GemiAdi);
                satir.SubItems.Add(k.Gemi.GemiTurunuGetir());
                satir.SubItems.Add(k.Rihtim.RihtimAdi);
                satir.SubItems.Add(k.YanasmaSaati.ToString("dd.MM.yyyy HH:mm"));
                satir.SubItems.Add(k.AtananPersonelAdi);
                satir.ForeColor = Color.LightGreen;
                listeAktif.Items.Add(satir);
            }

            listeKayit.Items.Clear();
            foreach (var k in LimanYoneticisi.Ornek.TumKayitlariGetir())
            {
                var satir = new ListViewItem(k.Id.ToString());
                satir.SubItems.Add(k.Gemi.GemiAdi);
                satir.SubItems.Add(k.Rihtim.RihtimAdi);
                satir.SubItems.Add(k.YanasmaSaati.ToString("dd.MM.yyyy HH:mm"));
                satir.SubItems.Add(k.AyrilmaSaati.HasValue
                    ? k.AyrilmaSaati.Value.ToString("dd.MM.yyyy HH:mm")
                    : "—");
                satir.SubItems.Add(k.AtananPersonelAdi);
                satir.SubItems.Add(k.AyrilmaSaati.HasValue ? "Tamamlandı" : "Aktif");
                satir.ForeColor = k.AyrilmaSaati.HasValue ? Color.Gray : Color.LightGreen;
                listeKayit.Items.Add(satir);
            }

            cmbGemi.Items.Clear();
            foreach (var g in LimanYoneticisi.Ornek.BekleyenGemileriGetir())
            {
                cmbGemi.Items.Add(g);
                cmbGemi.DisplayMember = "GemiAdi";
            }

            cmbRihtim.Items.Clear();
            foreach (var r in LimanYoneticisi.Ornek.MusaitRihtimlariGetir())
            {
                cmbRihtim.Items.Add(r);
                cmbRihtim.DisplayMember = "RihtimAdi";
            }

            cmbPersonel.Items.Clear();
            foreach (var p in LimanYoneticisi.Ornek.MusaitPersoneliGetir())
            {
                cmbPersonel.Items.Add(p);
                cmbPersonel.DisplayMember = "TamAdi";
            }
        }

        private void GostermesajBilgi(string mesaj, Color renk)
        {
            lblDurumBilgi.Text = mesaj;
            lblDurumBilgi.ForeColor = renk;
        }
    }
}