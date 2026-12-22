namespace HarborManagementSystem.Models
{
    public class KargoGemisi : Gemi
    {
        public double KargoAgirligi { get; set; }

        public KargoGemisi(string gemiAdi, string bayrak, double uzunluk,
            double tonaj, int kapasite, double kargoAgirligi)
            : base(gemiAdi, bayrak, uzunluk, tonaj, kapasite)
        {
            KargoAgirligi = kargoAgirligi;
        }

        public override string GemiTurunuGetir() => "Kargo Gemisi";
        public override bool YanasmaKontrolu(Rihtim rihtim) => rihtim is KargoRihtimi;
    }

    public class TankerGemisi : Gemi
    {
        public string YukTipi { get; set; }

        public TankerGemisi(string gemiAdi, string bayrak, double uzunluk,
            double tonaj, int kapasite, string yukTipi)
            : base(gemiAdi, bayrak, uzunluk, tonaj, kapasite)
        {
            YukTipi = yukTipi;
        }

        public override string GemiTurunuGetir() => "Tanker";
        public override bool YanasmaKontrolu(Rihtim rihtim) => rihtim is YakitRihtimi;
    }

    public class YolcuGemisi : Gemi
    {
        public int YolcuSayisi { get; set; }

        public YolcuGemisi(string gemiAdi, string bayrak, double uzunluk,
            double tonaj, int kapasite, int yolcuSayisi)
            : base(gemiAdi, bayrak, uzunluk, tonaj, kapasite)
        {
            YolcuSayisi = yolcuSayisi;
        }

        public override string GemiTurunuGetir() => "Yolcu Gemisi";
        public override bool YanasmaKontrolu(Rihtim rihtim) => rihtim is YolcuTerminali;
    }

    public class KonteynerGemisi : Gemi
    {
        public int KonteynerSayisi { get; set; }

        public KonteynerGemisi(string gemiAdi, string bayrak, double uzunluk,
            double tonaj, int kapasite, int konteynerSayisi)
            : base(gemiAdi, bayrak, uzunluk, tonaj, kapasite)
        {
            KonteynerSayisi = konteynerSayisi;
        }

        public override string GemiTurunuGetir() => "Konteyner Gemisi";
        public override bool YanasmaKontrolu(Rihtim rihtim) => rihtim is KargoRihtimi;
    }
}