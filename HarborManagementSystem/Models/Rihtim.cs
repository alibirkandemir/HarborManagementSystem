namespace HarborManagementSystem.Models
{
    public abstract class Rihtim
    {
        public int Id { get; set; }
        public string RihtimAdi { get; set; }
        public double MaxUzunluk { get; set; }
        public double MaxTonaj { get; set; }
        public bool DoluMu { get; set; }
        public Gemi MevcutGemi { get; set; }

        protected Rihtim(string rihtimAdi, double maxUzunluk, double maxTonaj)
        {
            RihtimAdi = rihtimAdi;
            MaxUzunluk = maxUzunluk;
            MaxTonaj = maxTonaj;
            DoluMu = false;
            MevcutGemi = null;
        }

        public abstract string RihtimTurunuGetir();

        public virtual bool GemiIcinUygunMu(Gemi gemi)
        {
            return !DoluMu
                && gemi.Uzunluk <= MaxUzunluk
                && gemi.Tonaj <= MaxTonaj;
        }

        public override string ToString()
        {
            string durum = DoluMu ? $"DOLU ({MevcutGemi?.GemiAdi})" : "BOŞ";
            return $"{RihtimAdi} [{RihtimTurunuGetir()}] — {durum}";
        }
    }

    public class KargoRihtimi : Rihtim
    {
        public KargoRihtimi(string rihtimAdi, double maxUzunluk, double maxTonaj)
            : base(rihtimAdi, maxUzunluk, maxTonaj) { }

        public override string RihtimTurunuGetir() => "Kargo Rıhtımı";
    }

    public class YolcuTerminali : Rihtim
    {
        public YolcuTerminali(string rihtimAdi, double maxUzunluk, double maxTonaj)
            : base(rihtimAdi, maxUzunluk, maxTonaj) { }

        public override string RihtimTurunuGetir() => "Yolcu Terminali";
    }

    public class YakitRihtimi : Rihtim
    {
        public YakitRihtimi(string rihtimAdi, double maxUzunluk, double maxTonaj)
            : base(rihtimAdi, maxUzunluk, maxTonaj) { }

        public override string RihtimTurunuGetir() => "Yakıt Rıhtımı";
    }
}