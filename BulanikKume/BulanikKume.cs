using _223301047_Kaan_Geldi._223301047_Kaan_Geldi;

namespace _223301047_Kaan_Geldi
{
    public class BulanikKume
    {
        public string Ad { get; }
        private readonly UyelikFonksiyonu uyelikFonksiyonu;
        public double Merkez { get; }

        public BulanikKume(string ad, UyelikFonksiyonu uyelikFonksiyonu, double merkez)
        {
            Ad = ad;
            this.uyelikFonksiyonu = uyelikFonksiyonu;
            Merkez = merkez;
        }

        public double UyelikDerecesi(double x)
        {
            return uyelikFonksiyonu.Hesapla(x);
        }
    }
}