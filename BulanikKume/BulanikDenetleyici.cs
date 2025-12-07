using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;

namespace _223301047_Kaan_Geldi
{
    public class BulanikDenetleyici
    {
        public List<BulanikKume> HassaslikKumeleri { get; }
        public List<BulanikKume> MiktarKumeleri { get; }
        public List<BulanikKume> KirlilikKumeleri { get; }
        public List<BulanikKume> DonusHiziKumeleri { get; }
        public List<BulanikKume> SureKumeleri { get; }
        public List<BulanikKume> DeterjanKumeleri { get; }
        private readonly List<Kural> Kurallar;

        public BulanikDenetleyici()
        {
            HassaslikKumeleri = new List<BulanikKume>
{
    new BulanikKume("Sağlam", new YamukUyelikFonksiyonu(-4, -1.5, 2, 4), 0.1667),
    new BulanikKume("Orta", new UcgenUyelikFonksiyonu(3, 5, 7), 5),
    new BulanikKume("Hassas", new YamukUyelikFonksiyonu(5.5, 8, 12.5, 14), 13.3333)
};

            MiktarKumeleri = new List<BulanikKume>
{
    new BulanikKume("Küçük", new YamukUyelikFonksiyonu(-4, -1.5, 2, 4), 0.1667),
    new BulanikKume("Orta", new UcgenUyelikFonksiyonu(3, 5, 7), 5),
    new BulanikKume("Büyük", new YamukUyelikFonksiyonu(5.5, 8, 12.5, 14), 13.3333)
};

            KirlilikKumeleri = new List<BulanikKume>
{
    new BulanikKume("Küçük", new YamukUyelikFonksiyonu(-4.5, -2.5, 2, 4.5), -0.1667),
    new BulanikKume("Orta", new UcgenUyelikFonksiyonu(3, 5, 7), 5),
    new BulanikKume("Büyük", new YamukUyelikFonksiyonu(5.5, 8, 12.5, 15), 13.6667)
};

            DonusHiziKumeleri = new List<BulanikKume>
{
    new BulanikKume("Hassas", new YamukUyelikFonksiyonu(-5.8, -2.8, 0.5, 1.5), -2.2),
    new BulanikKume("Normal-Hassas", new UcgenUyelikFonksiyonu(0.5, 2.75, 5), 2.75),
    new BulanikKume("Orta", new UcgenUyelikFonksiyonu(2.75, 5, 7.25), 5),
    new BulanikKume("Normal-Güçlü", new UcgenUyelikFonksiyonu(5, 7.25, 9.5), 7.25),
    new BulanikKume("Güçlü", new YamukUyelikFonksiyonu(8.5, 9.5, 12.8, 15.2), 15.3333)
};

            SureKumeleri = new List<BulanikKume>
{
    new BulanikKume("Kısa", new YamukUyelikFonksiyonu(-46.5, -25.28, 22.3, 39.9), -3.193),
    new BulanikKume("Normal-Kısa", new UcgenUyelikFonksiyonu(22.3, 39.9, 57.5), 39.9),
    new BulanikKume("Orta", new UcgenUyelikFonksiyonu(39.9, 57.5, 75.1), 57.5),
    new BulanikKume("Normal-Uzun", new UcgenUyelikFonksiyonu(57.5, 75.1, 92.7), 75.1),
    new BulanikKume("Uzun", new YamukUyelikFonksiyonu(75, 92.7, 111.6, 130), 136.44)
};

            DeterjanKumeleri = new List<BulanikKume>
{
    new BulanikKume("Çok Az", new YamukUyelikFonksiyonu(0, 0, 20, 85), 35),
    new BulanikKume("Az", new UcgenUyelikFonksiyonu(20, 85, 150), 85),
    new BulanikKume("Orta", new UcgenUyelikFonksiyonu(85, 150, 215), 150),
    new BulanikKume("Fazla", new UcgenUyelikFonksiyonu(150, 215, 280), 215),
    new BulanikKume("Çok Fazla", new YamukUyelikFonksiyonu(215, 280, 300, 300), 365)
};

            Kurallar = new List<Kural>
            {
                new Kural(HassaslikKumeleri[2], MiktarKumeleri[0], KirlilikKumeleri[0], DonusHiziKumeleri[0], SureKumeleri[0], DeterjanKumeleri[0]),
                new Kural(HassaslikKumeleri[2], MiktarKumeleri[0], KirlilikKumeleri[1], DonusHiziKumeleri[1], SureKumeleri[0], DeterjanKumeleri[1]),
                new Kural(HassaslikKumeleri[2], MiktarKumeleri[0], KirlilikKumeleri[2], DonusHiziKumeleri[2], SureKumeleri[1], DeterjanKumeleri[2]),
                new Kural(HassaslikKumeleri[2], MiktarKumeleri[1], KirlilikKumeleri[0], DonusHiziKumeleri[0], SureKumeleri[0], DeterjanKumeleri[2]),
                new Kural(HassaslikKumeleri[2], MiktarKumeleri[1], KirlilikKumeleri[1], DonusHiziKumeleri[1], SureKumeleri[1], DeterjanKumeleri[2]),
                new Kural(HassaslikKumeleri[2], MiktarKumeleri[1], KirlilikKumeleri[2], DonusHiziKumeleri[2], SureKumeleri[2], DeterjanKumeleri[3]),
                new Kural(HassaslikKumeleri[2], MiktarKumeleri[2], KirlilikKumeleri[0], DonusHiziKumeleri[1], SureKumeleri[1], DeterjanKumeleri[2]),
                new Kural(HassaslikKumeleri[2], MiktarKumeleri[2], KirlilikKumeleri[1], DonusHiziKumeleri[1], SureKumeleri[2], DeterjanKumeleri[3]),
                new Kural(HassaslikKumeleri[2], MiktarKumeleri[2], KirlilikKumeleri[2], DonusHiziKumeleri[2], SureKumeleri[3], DeterjanKumeleri[3]),
                new Kural(HassaslikKumeleri[1], MiktarKumeleri[0], KirlilikKumeleri[0], DonusHiziKumeleri[1], SureKumeleri[1], DeterjanKumeleri[1]),
                new Kural(HassaslikKumeleri[1], MiktarKumeleri[0], KirlilikKumeleri[1], DonusHiziKumeleri[2], SureKumeleri[0], DeterjanKumeleri[2]),
                new Kural(HassaslikKumeleri[1], MiktarKumeleri[0], KirlilikKumeleri[2], DonusHiziKumeleri[3], SureKumeleri[2], DeterjanKumeleri[3]),
                new Kural(HassaslikKumeleri[1], MiktarKumeleri[1], KirlilikKumeleri[0], DonusHiziKumeleri[1], SureKumeleri[1], DeterjanKumeleri[2]),
                new Kural(HassaslikKumeleri[1], MiktarKumeleri[1], KirlilikKumeleri[1], DonusHiziKumeleri[2], SureKumeleri[2], DeterjanKumeleri[2]),
                new Kural(HassaslikKumeleri[1], MiktarKumeleri[1], KirlilikKumeleri[2], DonusHiziKumeleri[2], SureKumeleri[2], DeterjanKumeleri[2]),
                new Kural(HassaslikKumeleri[1], MiktarKumeleri[2], KirlilikKumeleri[0], DonusHiziKumeleri[2], SureKumeleri[2], DeterjanKumeleri[2]),
                new Kural(HassaslikKumeleri[1], MiktarKumeleri[2], KirlilikKumeleri[1], DonusHiziKumeleri[3], SureKumeleri[3], DeterjanKumeleri[3]),
                new Kural(HassaslikKumeleri[1], MiktarKumeleri[2], KirlilikKumeleri[2], DonusHiziKumeleri[4], SureKumeleri[4], DeterjanKumeleri[4]),
                new Kural(HassaslikKumeleri[0], MiktarKumeleri[0], KirlilikKumeleri[0], DonusHiziKumeleri[1], SureKumeleri[0], DeterjanKumeleri[0]),
                new Kural(HassaslikKumeleri[0], MiktarKumeleri[0], KirlilikKumeleri[1], DonusHiziKumeleri[2], SureKumeleri[1], DeterjanKumeleri[1]),
                new Kural(HassaslikKumeleri[0], MiktarKumeleri[0], KirlilikKumeleri[2], DonusHiziKumeleri[3], SureKumeleri[2], DeterjanKumeleri[2]),
                new Kural(HassaslikKumeleri[0], MiktarKumeleri[1], KirlilikKumeleri[0], DonusHiziKumeleri[2], SureKumeleri[1], DeterjanKumeleri[2]),
                new Kural(HassaslikKumeleri[0], MiktarKumeleri[1], KirlilikKumeleri[1], DonusHiziKumeleri[3], SureKumeleri[2], DeterjanKumeleri[3]),
                new Kural(HassaslikKumeleri[0], MiktarKumeleri[1], KirlilikKumeleri[2], DonusHiziKumeleri[4], SureKumeleri[2], DeterjanKumeleri[4]),
                new Kural(HassaslikKumeleri[0], MiktarKumeleri[2], KirlilikKumeleri[0], DonusHiziKumeleri[3], SureKumeleri[3], DeterjanKumeleri[3]),
                new Kural(HassaslikKumeleri[0], MiktarKumeleri[2], KirlilikKumeleri[1], DonusHiziKumeleri[3], SureKumeleri[4], DeterjanKumeleri[3]),
                new Kural(HassaslikKumeleri[0], MiktarKumeleri[2], KirlilikKumeleri[2], DonusHiziKumeleri[4], SureKumeleri[4], DeterjanKumeleri[4])
            };
        }

        public (double DonusHizi, double Sure, double Deterjan, List<(Kural kural, double guc)> TetiklenenKurallar) Hesapla(double hassaslik, double miktar, double kirlilik)
        {
            var hassaslikUyelikleri = HassaslikKumeleri.Select(kume => (kume, kume.UyelikDerecesi(hassaslik))).ToList();
            var miktarUyelikleri = MiktarKumeleri.Select(kume => (kume, kume.UyelikDerecesi(miktar))).ToList();
            var kirlilikUyelikleri = KirlilikKumeleri.Select(kume => (kume, kume.UyelikDerecesi(kirlilik))).ToList();

            var tetiklenenKurallar = new List<(Kural kural, double guc)>();
            foreach (var kural in Kurallar)
            {
                var hassaslikUyelik = hassaslikUyelikleri.First(u => u.kume == kural.Hassaslik).Item2;
                var miktarUyelik = miktarUyelikleri.First(u => u.kume == kural.Miktar).Item2;
                var kirlilikUyelik = kirlilikUyelikleri.First(u => u.kume == kural.Kirlilik).Item2;

                var guc = Math.Min(Math.Min(hassaslikUyelik, miktarUyelik), kirlilikUyelik);
                if (guc > 0)
                {
                    tetiklenenKurallar.Add((kural, guc));
                }
            }

            if (!tetiklenenKurallar.Any())
            {
                return (0, 0, 0, tetiklenenKurallar);
            }

            var donusHiziGruplari = new Dictionary<BulanikKume, double>();
            var sureGruplari = new Dictionary<BulanikKume, double>();
            var deterjanGruplari = new Dictionary<BulanikKume, double>();

            foreach (var (kural, guc) in tetiklenenKurallar)
            {
                if (donusHiziGruplari.ContainsKey(kural.DonusHizi))
                {
                    donusHiziGruplari[kural.DonusHizi] = Math.Max(donusHiziGruplari[kural.DonusHizi], guc);
                }
                else
                {
                    donusHiziGruplari[kural.DonusHizi] = guc;
                }

                if (sureGruplari.ContainsKey(kural.Sure))
                {
                    sureGruplari[kural.Sure] = Math.Max(sureGruplari[kural.Sure], guc);
                }
                else
                {
                    sureGruplari[kural.Sure] = guc;
                }

                if (deterjanGruplari.ContainsKey(kural.Deterjan))
                {
                    deterjanGruplari[kural.Deterjan] = Math.Max(deterjanGruplari[kural.Deterjan], guc);
                }
                else
                {
                    deterjanGruplari[kural.Deterjan] = guc;
                }
            }

            double donusHiziToplam = 0, sureToplam = 0, deterjanToplam = 0;
            double donusHiziGucToplam = 0, sureGucToplam = 0, deterjanGucToplam = 0;

            foreach (var kvp in donusHiziGruplari)
            {
                var kume = kvp.Key;
                var guc = kvp.Value;
                donusHiziToplam += guc * kume.Merkez;
                donusHiziGucToplam += guc;
            }

            foreach (var kvp in sureGruplari)
            {
                var kume = kvp.Key;
                var guc = kvp.Value;
                sureToplam += guc * kume.Merkez;
                sureGucToplam += guc;
            }

            foreach (var kvp in deterjanGruplari)
            {
                var kume = kvp.Key;
                var guc = kvp.Value;
                deterjanToplam += guc * kume.Merkez;
                deterjanGucToplam += guc;
            }

            double donusHizi = donusHiziGucToplam > 0 ? donusHiziToplam / donusHiziGucToplam : 0;
            double sure = sureGucToplam > 0 ? sureToplam / sureGucToplam : 0;
            double deterjan = deterjanGucToplam > 0 ? deterjanToplam / deterjanGucToplam : 0;

            return (donusHizi, sure, deterjan, tetiklenenKurallar);
        }

        public List<Kural> TumKurallariAl()
        {
            return Kurallar;
        }

        public void GrafikCiz(Chart chart, List<BulanikKume> kumeler, double deger, double minX, double maxX, string baslik, List<(Kural kural, double guc)> tetiklenenKurallar)
        {
            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.Titles.Clear();

            var chartArea = new ChartArea();
            chart.ChartAreas.Add(chartArea);

            chart.Titles.Add(baslik);

            
            foreach (var kume in kumeler)
            {
                var series = new Series(kume.Ad)
                {
                    ChartType = SeriesChartType.Line,
                    Color = System.Drawing.Color.Brown
                };

                double grafikMinX, grafikMaxX, adim;
                if (kumeler == DonusHiziKumeleri)
                {
                    grafikMinX = 0;
                    grafikMaxX = 10;
                    adim = (grafikMaxX - grafikMinX) / 200; 
                }
                else if (kumeler == SureKumeleri)
                {
                    grafikMinX = 0;
                    grafikMaxX = 100;
                    adim = (grafikMaxX - grafikMinX) / 200;
                }
                else if (kumeler == DeterjanKumeleri)
                {
                    grafikMinX = 0;
                    grafikMaxX = 300;
                    adim = (grafikMaxX - grafikMinX) / 200;
                }
                else
                {
                    grafikMinX = minX;
                    grafikMaxX = maxX;
                    adim = (grafikMaxX - grafikMinX) / 200;
                    if (adim == 0)
                    {
                        grafikMinX = 0;
                        grafikMaxX = 10;
                        adim = (grafikMaxX - grafikMinX) / 200;
                    }
                }

                for (double x = grafikMinX; x <= grafikMaxX; x += adim)
                {
                    double uyelik = kume.UyelikDerecesi(x);
                    series.Points.AddXY(x, uyelik);
                }

                chart.Series.Add(series);
            }

            
            var kesilmisKumeler = new Dictionary<BulanikKume, double>();

            foreach (var (kural, guc) in tetiklenenKurallar)
            {
                BulanikKume cikisKume = null;
                if (kumeler == DonusHiziKumeleri)
                    cikisKume = kural.DonusHizi;
                else if (kumeler == SureKumeleri)
                    cikisKume = kural.Sure;
                else if (kumeler == DeterjanKumeleri)
                    cikisKume = kural.Deterjan;

                if (cikisKume != null)
                {
                    if (kesilmisKumeler.ContainsKey(cikisKume))
                    {
                        kesilmisKumeler[cikisKume] = Math.Max(kesilmisKumeler[cikisKume], guc);
                    }
                    else
                    {
                        kesilmisKumeler[cikisKume] = guc;
                    }
                }
            }

            foreach (var kvp in kesilmisKumeler)
            {
                var kume = kvp.Key;
                var kesilmeGucu = kvp.Value;

                var series = new Series(kume.Ad + "_Kesilmis")
                {
                    ChartType = SeriesChartType.Area, 
                    Color = System.Drawing.Color.Blue,
                    BorderColor = System.Drawing.Color.Blue,
                    BorderWidth = 1
                };

                double grafikMinX, grafikMaxX, adim;
                if (kumeler == DonusHiziKumeleri)
                {
                    grafikMinX = 0;
                    grafikMaxX = 10;
                    adim = (grafikMaxX - grafikMinX) / 200;
                }
                else if (kumeler == SureKumeleri)
                {
                    grafikMinX = 0;
                    grafikMaxX = 100;
                    adim = (grafikMaxX - grafikMinX) / 200;
                }
                else if (kumeler == DeterjanKumeleri)
                {
                    grafikMinX = 0;
                    grafikMaxX = 300;
                    adim = (grafikMaxX - grafikMinX) / 200;
                }
                else
                {
                    grafikMinX = minX;
                    grafikMaxX = maxX;
                    adim = (grafikMaxX - grafikMinX) / 200;
                    if (adim == 0)
                    {
                        grafikMinX = 0;
                        grafikMaxX = 10;
                        adim = (grafikMaxX - grafikMinX) / 200;
                    }
                }

                for (double x = grafikMinX; x <= grafikMaxX; x += adim)
                {
                    double uyelik = kume.UyelikDerecesi(x);
                    double kesilmisUyelik = Math.Min(uyelik, kesilmeGucu);
                    series.Points.AddXY(x, kesilmisUyelik);
                }

                chart.Series.Add(series);
            }

            
            var degerSeries = new Series("Sonuç")
            {
                ChartType = SeriesChartType.Line,
                Color = System.Drawing.Color.Red,
                BorderWidth = 2
            };
            degerSeries.Points.AddXY(deger, 0);
            degerSeries.Points.AddXY(deger, 1);
            chart.Series.Add(degerSeries);

            
            if (kumeler == DeterjanKumeleri)
            {
                chartArea.AxisX.Minimum = 0;
                chartArea.AxisX.Maximum = 300;
            }
            else if (kumeler == DonusHiziKumeleri)
            {
                chartArea.AxisX.Minimum = 0;
                chartArea.AxisX.Maximum = 10;
            }
            else if (kumeler == SureKumeleri)
            {
                chartArea.AxisX.Minimum = 0;
                chartArea.AxisX.Maximum = 100;
            }
            else
            {
                chartArea.AxisX.Minimum = 0;
                chartArea.AxisX.Maximum = 10;
            }

            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.Maximum = 1;
            chartArea.AxisX.Title = baslik;
            chartArea.AxisY.Title = "Üyelik Derecesi";
        }

        public void GirisGrafikCiz(Chart chart, List<BulanikKume> kumeler, double deger, string baslik)
        {
            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.Titles.Clear();

            var chartArea = new ChartArea();
            chart.ChartAreas.Add(chartArea);

            chart.Titles.Add(baslik);

            
            foreach (var kume in kumeler)
            {
                var series = new Series(kume.Ad)
                {
                    ChartType = SeriesChartType.Line,
                    Color = System.Drawing.Color.Brown
                };

                double grafikMinX = 0;
                double grafikMaxX = 10;
                double adim = (grafikMaxX - grafikMinX) / 200;

                for (double x = grafikMinX; x <= grafikMaxX; x += adim)
                {
                    double uyelik = kume.UyelikDerecesi(x);
                    series.Points.AddXY(x, uyelik);
                }

                chart.Series.Add(series);
            }

            
            if (deger >= 0)
            {
                var degerSeries = new Series("Giriş Değeri")
                {
                    ChartType = SeriesChartType.Line,
                    Color = System.Drawing.Color.Red,
                    BorderWidth = 2
                };
                degerSeries.Points.AddXY(deger, 0);
                degerSeries.Points.AddXY(deger, 1);
                chart.Series.Add(degerSeries);
            }

            chartArea.AxisX.Minimum = 0;
            chartArea.AxisX.Maximum = 10;
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.Maximum = 1;
            chartArea.AxisX.Title = baslik;
            chartArea.AxisY.Title = "Üyelik Derecesi";
        }

        
    }
}