using System;

namespace HarborManagementSystem.Models
{
    public abstract class Gemi : IYanasabilir, IZamanlanabilir
    {
        private string _gemiAdi;
        private int _kapasite;

        public int Id { get; set; }

        public string GemiAdi
        {
            get { return _gemiAdi; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Gemi adı boş olamaz.");
                _gemiAdi = value;
            }
        }

        public string Bayrak { get; set; }
        public double Uzunluk { get; set; }
        public double Tonaj { get; set; }

        public int Kapasite
        {
            get { return _kapasite; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Kapasite negatif olamaz.");
                _kapasite = value;
            }
        }

        public DateTime GelisSaati { get; set; }
        public DateTime? GidisSaati { get; set; }
        public YanasmaDurumu Durum { get; set; }

        protected Gemi(string gemiAdi, string bayrak, double uzunluk, double tonaj, int kapasite)
        {
            GemiAdi = gemiAdi;
            Bayrak = bayrak;
            Uzunluk = uzunluk;
            Tonaj = tonaj;
            Kapasite = kapasite;
            Durum = YanasmaDurumu.Bekliyor;
            GelisSaati = DateTime.Now;
        }

        public abstract string GemiTurunuGetir();
        public abstract bool YanasmaKontrolu(Rihtim rihtim);

        public virtual bool AktifMi()
        {
            return Durum == YanasmaDurumu.Yanasmis || Durum == YanasmaDurumu.Bekliyor;
        }

        public override string ToString()
        {
            return $"[{GemiTurunuGetir()}] {GemiAdi} — {Bayrak} | {Tonaj} GT";
        }
    }

    public enum YanasmaDurumu
    {
        Bekliyor,
        Yanasmis,
        Ayrilmis
    }
}