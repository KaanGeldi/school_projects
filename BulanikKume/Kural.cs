namespace _223301047_Kaan_Geldi
{
    public class Kural
    {
        public BulanikKume Hassaslik { get; }
        public BulanikKume Miktar { get; }
        public BulanikKume Kirlilik { get; }
        public BulanikKume DonusHizi { get; }
        public BulanikKume Sure { get; }
        public BulanikKume Deterjan { get; }

        public Kural(BulanikKume hassaslik, BulanikKume miktar, BulanikKume kirlilik, BulanikKume donusHizi, BulanikKume sure, BulanikKume deterjan)
        {
            Hassaslik = hassaslik;
            Miktar = miktar;
            Kirlilik = kirlilik;
            DonusHizi = donusHizi;
            Sure = sure;
            Deterjan = deterjan;
        }
    }
}