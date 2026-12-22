using System;
using System.Collections.Generic;
using System.Linq;
using HarborManagementSystem.Models;

namespace HarborManagementSystem.Services
{
    public class LimanYoneticisi
    {
        // --- Singleton ---
        private static LimanYoneticisi _ornek;
        public static LimanYoneticisi Ornek
        {
            get
            {
                if (_ornek == null)
                    _ornek = new LimanYoneticisi();
                return _ornek;
            }
        }

        private List<Gemi> _gemiler;
        private List<Rihtim> _rihtimlar;
        private List<Personel> _personelListesi;
        private List<YanasmaKaydi> _yanasmaKayitlari;
        private int _gemiIdSayaci = 1;
        private int _rihtimIdSayaci = 1;
        private int _personelIdSayaci = 1;
        private int _kayitIdSayaci = 1;

        private LimanYoneticisi()
        {
            _gemiler = new List<Gemi>();
            _rihtimlar = new List<Rihtim>();
            _personelListesi = new List<Personel>();
            _yanasmaKayitlari = new List<YanasmaKaydi>();
            OrnekVerileriYukle();
        }

        // =============================================
        // GEMİ İŞLEMLERİ
        // =============================================

        public void GemiEkle(Gemi gemi)
        {
            gemi.Id = _gemiIdSayaci++;
            _gemiler.Add(gemi);
        }

        public bool GemiSil(int id)
        {
            var gemi = IdileGemiGetir(id);
            if (gemi == null) return false;
            if (gemi.Durum == YanasmaDurumu.Yanasmis)
                throw new InvalidOperationException("Yanaşmış gemi silinemez. Önce ayrılış yapın.");
            _gemiler.Remove(gemi);
            return true;
        }

        public Gemi IdileGemiGetir(int id) =>
            _gemiler.FirstOrDefault(g => g.Id == id);

        public List<Gemi> TumGemileriGetir() => _gemiler.ToList();

        public List<Gemi> BekleyenGemileriGetir() =>
            _gemiler.Where(g => g.Durum == YanasmaDurumu.Bekliyor).ToList();

        public List<Gemi> YanasmisGemileriGetir() =>
            _gemiler.Where(g => g.Durum == YanasmaDurumu.Yanasmis).ToList();

        // =============================================
        // RIHTIM İŞLEMLERİ
        // =============================================

        public void RihtimEkle(Rihtim rihtim)
        {
            rihtim.Id = _rihtimIdSayaci++;
            _rihtimlar.Add(rihtim);
        }

        public bool RihtimSil(int id)
        {
            var rihtim = IdileRihtimGetir(id);
            if (rihtim == null) return false;
            if (rihtim.DoluMu)
                throw new InvalidOperationException("Dolu rıhtım silinemez.");
            _rihtimlar.Remove(rihtim);
            return true;
        }

        public Rihtim IdileRihtimGetir(int id) =>
            _rihtimlar.FirstOrDefault(r => r.Id == id);

        public List<Rihtim> TumRihtimlariGetir() => _rihtimlar.ToList();

        public List<Rihtim> MusaitRihtimlariGetir() =>
            _rihtimlar.Where(r => !r.DoluMu).ToList();

        public List<Rihtim> DoluRihtimlariGetir() =>
            _rihtimlar.Where(r => r.DoluMu).ToList();

        // =============================================
        // PERSONEL İŞLEMLERİ
        // =============================================

        public void PersonelEkle(Personel personel)
        {
            personel.Id = _personelIdSayaci++;
            _personelListesi.Add(personel);
        }

        public bool PersonelSil(int id)
        {
            var p = IdilePersonelGetir(id);
            if (p == null) return false;
            _personelListesi.Remove(p);
            return true;
        }

        public Personel IdilePersonelGetir(int id) =>
            _personelListesi.FirstOrDefault(p => p.Id == id);

        public List<Personel> TumPersoneliGetir() => _personelListesi.ToList();

        public List<Personel> MusaitPersoneliGetir() =>
            _personelListesi.Where(p => p.GorevdeMi).ToList();

        // =============================================
        // YANAŞMA KOORDİNASYONU
        // =============================================

        public YanasmaKaydi RihtimAta(Gemi gemi, Rihtim rihtim, Personel sorumlu)
        {
            if (gemi.Durum == YanasmaDurumu.Yanasmis)
                throw new InvalidOperationException($"{gemi.GemiAdi} zaten yanaşmış durumda.");

            if (rihtim.DoluMu)
                throw new InvalidOperationException($"{rihtim.RihtimAdi} rıhtımı dolu.");

            if (!gemi.YanasmaKontrolu(rihtim))
                throw new InvalidOperationException(
                    $"{gemi.GemiTurunuGetir()} bu rıhtım tipine yanaşamaz.\n" +
                    $"Uygun rıhtım tipi: {GerekliRihtimTurunuGetir(gemi)}");

            if (!rihtim.GemiIcinUygunMu(gemi))
                throw new InvalidOperationException(
                    $"Gemi boyutu veya tonajı rıhtım kapasitesini aşıyor.\n" +
                    $"Gemi: {gemi.Uzunluk}m / {gemi.Tonaj}GT — " +
                    $"Rıhtım max: {rihtim.MaxUzunluk}m / {rihtim.MaxTonaj}GT");

            gemi.Durum = YanasmaDurumu.Yanasmis;
            rihtim.DoluMu = true;
            rihtim.MevcutGemi = gemi;

            var kayit = new YanasmaKaydi(gemi, rihtim) { Id = _kayitIdSayaci++ };
            kayit.PersonelAta(sorumlu);
            sorumlu.GorevdeMi = false;

            _yanasmaKayitlari.Add(kayit);
            return kayit;
        }

        public void AyrilisTamamla(YanasmaKaydi kayit)
        {
            var personel = _personelListesi
                .FirstOrDefault(p => p.TamAdi == kayit.AtananPersonelAdi);
            if (personel != null)
                personel.GorevdeMi = true;
            kayit.YanasmaySonlandir();
        }

        private string GerekliRihtimTurunuGetir(Gemi gemi)
        {
            if (gemi is KargoGemisi || gemi is KonteynerGemisi) return "Kargo Rıhtımı";
            if (gemi is TankerGemisi) return "Yakıt Rıhtımı";
            if (gemi is YolcuGemisi) return "Yolcu Terminali";
            return "Bilinmiyor";
        }

        // =============================================
        // RAPORLAMA
        // =============================================

        public List<YanasmaKaydi> TumKayitlariGetir() => _yanasmaKayitlari.ToList();

        public List<YanasmaKaydi> AktifKayitlariGetir() =>
            _yanasmaKayitlari.Where(k => k.AyrilmaSaati == null).ToList();

        public List<YanasmaKaydi> TamamlananKayitlariGetir() =>
            _yanasmaKayitlari.Where(k => k.AyrilmaSaati != null).ToList();

        public LimanOzeti OzetiGetir()
        {
            return new LimanOzeti
            {
                ToplamGemi = _gemiler.Count,
                BekleyenGemi = _gemiler.Count(g => g.Durum == YanasmaDurumu.Bekliyor),
                YanasmisGemi = _gemiler.Count(g => g.Durum == YanasmaDurumu.Yanasmis),
                AyrilmisGemi = _gemiler.Count(g => g.Durum == YanasmaDurumu.Ayrilmis),
                ToplamRihtim = _rihtimlar.Count,
                MusaitRihtim = _rihtimlar.Count(r => !r.DoluMu),
                DoluRihtim = _rihtimlar.Count(r => r.DoluMu),
                ToplamPersonel = _personelListesi.Count,
                GorevdekiPersonel = _personelListesi.Count(p => !p.GorevdeMi),
                ToplamYanasma = _yanasmaKayitlari.Count
            };
        }

        // =============================================
        // ÖRNEK VERİLER
        // =============================================

        private void OrnekVerileriYukle()
        {
            RihtimEkle(new KargoRihtimi("Kargo Rıhtımı A", 300, 80000));
            RihtimEkle(new KargoRihtimi("Kargo Rıhtımı B", 250, 60000));
            RihtimEkle(new YolcuTerminali("Yolcu Terminali 1", 200, 40000));
            RihtimEkle(new YakitRihtimi("Yakıt Rıhtımı 1", 180, 50000));

            GemiEkle(new KargoGemisi("MV Marmara", "Türkiye", 220, 55000, 50, 45000));
            GemiEkle(new TankerGemisi("MT Boğaz", "Türkiye", 170, 48000, 30, "Ham Petrol"));
            GemiEkle(new YolcuGemisi("MS Ege", "Türkiye", 185, 35000, 200, 1800));
            GemiEkle(new KonteynerGemisi("CS İstanbul", "Panama", 280, 72000, 60, 3500));

            PersonelEkle(new LimanKaptani("Ahmet Yılmaz", "HM-001"));
            PersonelEkle(new Pilot("Mehmet Kaya", "PLT-001"));
            PersonelEkle(new Pilot("Ayşe Demir", "PLT-002"));
            PersonelEkle(new LimanMemuru("Fatma Çelik", "PO-001", "Güvenlik"));
            PersonelEkle(new LimanMemuru("Ali Şahin", "PO-002", "Gümrük"));
        }
    }

    public class LimanOzeti
    {
        public int ToplamGemi { get; set; }
        public int BekleyenGemi { get; set; }
        public int YanasmisGemi { get; set; }
        public int AyrilmisGemi { get; set; }
        public int ToplamRihtim { get; set; }
        public int MusaitRihtim { get; set; }
        public int DoluRihtim { get; set; }
        public int ToplamPersonel { get; set; }
        public int GorevdekiPersonel { get; set; }
        public int ToplamYanasma { get; set; }
    }
}