namespace HarborManagementSystem.Models
{
    public abstract class Personel
    {
        public int Id { get; set; }
        public string TamAdi { get; set; }
        public string RozetNumarasi { get; set; }
        public bool GorevdeMi { get; set; }

        protected Personel(string tamAdi, string rozetNumarasi)
        {
            TamAdi = tamAdi;
            RozetNumarasi = rozetNumarasi;
            GorevdeMi = true;
        }

        public abstract string RolunuGetir();

        public override string ToString() => $"{RolunuGetir()} — {TamAdi} ({RozetNumarasi})";
    }

    public class LimanKaptani : Personel
    {
        public LimanKaptani(string tamAdi, string rozetNumarasi)
            : base(tamAdi, rozetNumarasi) { }

        public override string RolunuGetir() => "Liman Kaptanı";
    }

    public class Pilot : Personel
    {
        public int RehberlikEdilenGemiSayisi { get; set; }

        public Pilot(string tamAdi, string rozetNumarasi)
            : base(tamAdi, rozetNumarasi) { }

        public override string RolunuGetir() => "Pilot";
    }

    public class LimanMemuru : Personel
    {
        public string Departman { get; set; }

        public LimanMemuru(string tamAdi, string rozetNumarasi, string departman)
            : base(tamAdi, rozetNumarasi)
        {
            Departman = departman;
        }

        public override string RolunuGetir() => $"Liman Memuru ({Departman})";
    }
}