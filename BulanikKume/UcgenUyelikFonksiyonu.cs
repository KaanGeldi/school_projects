using _223301047_Kaan_Geldi._223301047_Kaan_Geldi;

namespace _223301047_Kaan_Geldi
{
    public class UcgenUyelikFonksiyonu : UyelikFonksiyonu
    {
        private readonly double a, b, c;

        public UcgenUyelikFonksiyonu(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public double Hesapla(double x)
        {
      
              if (x < a || x > c) return 0;
              if (x == a) return 0.5;

              if (x > a && x <= b) return (x - a) / (b - a);
              if (x >= b && x <= c) return (c - x) / (c - b);
              return 0;
            
           
        }
    }
}