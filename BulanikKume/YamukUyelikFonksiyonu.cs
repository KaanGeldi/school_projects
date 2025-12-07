using _223301047_Kaan_Geldi._223301047_Kaan_Geldi;

namespace _223301047_Kaan_Geldi
{
    public class YamukUyelikFonksiyonu : UyelikFonksiyonu
    {
        private readonly double a, b, c, d;

        public YamukUyelikFonksiyonu(double a, double b, double c, double d)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
        }

        public double Hesapla(double x)
        {
            if (x <= a || x >= d) return 0;
            if (x >= b && x <= c) return 1;
            if (x > a && x < b) return (x - a) / (b - a);
            if (x > c && x < d) return (d - x) / (d - c);
            return 0;
        }
    }
}