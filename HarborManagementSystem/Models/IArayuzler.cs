using System;

namespace HarborManagementSystem.Models
{
    public interface IYanasabilir
    {
        bool YanasmaKontrolu(Rihtim rihtim);
        string GemiTurunuGetir();
    }

    public interface IZamanlanabilir
    {
        DateTime GelisSaati { get; set; }
        DateTime? GidisSaati { get; set; }
        bool AktifMi();
    }

    public interface IAtanabilir
    {
        string AtananPersonelAdi { get; }
        void PersonelAta(Personel personel);
    }
}