using System;

namespace HarborManagementSystem.Models
{
    public class YanasmaKaydi : IAtanabilir
    {
        public int Id { get; set; }
        public Gemi Gemi { get; set; }
        public Rihtim Rihtim { get; set; }
        public DateTime YanasmaSaati { get; set; }
        public DateTime? AyrilmaSaati { get; set; }
        private Personel _atananPersonel;

        public string AtananPersonelAdi =>
            _atananPersonel?.TamAdi ?? "Atanmadı";

        public YanasmaKaydi(Gemi gemi, Rihtim rihtim)
        {
            Gemi = gemi;
            Rihtim = rihtim;
            YanasmaSaati = DateTime.Now;
        }

        public void PersonelAta(Personel personel)
        {
            _atananPersonel = personel;
        }

        public void YanasmaySonlandir()
        {
            AyrilmaSaati = DateTime.Now;
            Gemi.Durum = YanasmaDurumu.Ayrilmis;
            Gemi.GidisSaati = AyrilmaSaati;
            Rihtim.DoluMu = false;
            Rihtim.MevcutGemi = null;
        }

        public override string ToString()
        {
            return $"{Gemi.GemiAdi} → {Rihtim.RihtimAdi} | {YanasmaSaati:dd.MM.yyyy HH:mm} | Sorumlu: {AtananPersonelAdi}";
        }
    }
}