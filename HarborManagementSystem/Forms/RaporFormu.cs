using System;
using System.Drawing;
using System.Windows.Forms;
using HarborManagementSystem.Services;

namespace HarborManagementSystem.Forms
{
    public partial class RaporFormu : Form
    {
        public RaporFormu()
        {
            InitializeComponent();
            btnKapat.Click += (s, e) => this.Close();
            RaporuYukle();
        }

        private void RaporuYukle()
        {
            var ozet = LimanYoneticisi.Ornek.OzetiGetir();
            pnlOzet.Controls.Clear();
            OzetKartiOlustur(0, "Toplam Gemi", ozet.ToplamGemi.ToString(), Color.FromArgb(100, 200, 255));
            OzetKartiOlustur(1, "Yanaşmış", ozet.YanasmisGemi.ToString(), Color.LightGreen);
            OzetKartiOlustur(2, "Bekleyen", ozet.BekleyenGemi.ToString(), Color.Yellow);
            OzetKartiOlustur(3, "Ayrılmış", ozet.AyrilmisGemi.ToString(), Color.Gray);
            OzetKartiOlustur(4, "Boş Rıhtım", ozet.MusaitRihtim.ToString(), Color.LightGreen);
            OzetKartiOlustur(5, "Dolu Rıhtım", ozet.DoluRihtim.ToString(), Color.Salmon);
            OzetKartiOlustur(6, "Toplam Yanaşma", ozet.ToplamYanasma.ToString(), Color.FromArgb(200, 150, 255));

            listeGemiler.Items.Clear();
            foreach (var g in LimanYoneticisi.Ornek.TumGemileriGetir())
            {
                var satir = new ListViewItem(g.Id.ToString());
                satir.SubItems.Add(g.GemiAdi);
                satir.SubItems.Add(g.GemiTurunuGetir());
                satir.SubItems.Add(g.Bayrak);
                satir.SubItems.Add(g.Tonaj.ToString("N0"));
                satir.SubItems.Add(g.Uzunluk.ToString());
                satir.SubItems.Add(g.Durum.ToString());
                satir.SubItems.Add(g.GelisSaati.ToString("dd.MM.yyyy HH:mm"));
                if (g.Durum == Models.YanasmaDurumu.Yanasmis)
                    satir.ForeColor = Color.LightGreen;
                else if (g.Durum == Models.YanasmaDurumu.Bekliyor)
                    satir.ForeColor = Color.Yellow;
                else if (g.Durum == Models.YanasmaDurumu.Ayrilmis)
                    satir.ForeColor = Color.Gray;
                else
                    satir.ForeColor = Color.White;
                listeGemiler.Items.Add(satir);
            }

            listeRihtimlar.Items.Clear();
            foreach (var r in LimanYoneticisi.Ornek.TumRihtimlariGetir())
            {
                var satir = new ListViewItem(r.Id.ToString());
                satir.SubItems.Add(r.RihtimAdi);
                satir.SubItems.Add(r.RihtimTurunuGetir());
                satir.SubItems.Add(r.MaxUzunluk + "m");
                satir.SubItems.Add(r.MaxTonaj.ToString("N0") + " GT");
                satir.SubItems.Add(r.DoluMu
                    ? $"⛔ DOLU — {r.MevcutGemi?.GemiAdi}"
                    : "✅ BOŞ");
                satir.ForeColor = r.DoluMu ? Color.Salmon : Color.LightGreen;
                listeRihtimlar.Items.Add(satir);
            }
        }

        private void OzetKartiOlustur(int indeks, string baslik, string deger, Color renk)
        {
            int genislik = 130;
            int x = indeks * (genislik + 2);

            var lblBaslik = new Label
            {
                Text = baslik,
                Location = new Point(x + 5, 12),
                Size = new Size(genislik, 20),
                ForeColor = Color.FromArgb(180, 200, 220),
                Font = new Font("Segoe UI", 8),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblDeger = new Label
            {
                Text = deger,
                Location = new Point(x + 5, 38),
                Size = new Size(genislik, 55),
                ForeColor = renk,
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlOzet.Controls.Add(lblBaslik);
            pnlOzet.Controls.Add(lblDeger);
        }
    }
}