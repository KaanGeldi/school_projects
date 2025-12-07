using System;
using System.Windows.Forms;

namespace _223301047_Kaan_Geldi
{
    public partial class MainForm : Form
    {
        private BulanikDenetleyici denetleyici;

        public MainForm()
        {
            InitializeComponent();
            denetleyici = new BulanikDenetleyici();
            KuralTablosunuDoldur();
            GirisGrafikleriniCiz();
        }

        private void KuralTablosunuDoldur()
        {
            dataGridViewKurallar.Columns.Add("KuralNo", "Kural No");
            dataGridViewKurallar.Columns.Add("Hassaslik", "Hassaslık");
            dataGridViewKurallar.Columns.Add("Miktar", "Miktar");
            dataGridViewKurallar.Columns.Add("Kirlilik", "Kirlilik");
            dataGridViewKurallar.Columns.Add("DonusHizi", "Dönüş Hızı");
            dataGridViewKurallar.Columns.Add("Sure", "Süre");
            dataGridViewKurallar.Columns.Add("Deterjan", "Deterjan");
            dataGridViewKurallar.Columns.Add("Guc", "Güç");

            int kuralNo = 1;
            foreach (var kural in denetleyici.TumKurallariAl())
            {
                int rowIndex = dataGridViewKurallar.Rows.Add(
                    kuralNo,
                    kural.Hassaslik.Ad,
                    kural.Miktar.Ad,
                    kural.Kirlilik.Ad,
                    kural.DonusHizi.Ad,
                    kural.Sure.Ad,
                    kural.Deterjan.Ad,
                    "0"
                );
                dataGridViewKurallar.Rows[rowIndex].Tag = kural;
                kuralNo++;
            }
        }

        private void GirisGrafikleriniCiz()
        {
            denetleyici.GirisGrafikCiz(chartHassaslik, denetleyici.HassaslikKumeleri, -1, "Hassaslık");
            denetleyici.GirisGrafikCiz(chartMiktar, denetleyici.MiktarKumeleri, -1, "Miktar");
            denetleyici.GirisGrafikCiz(chartKirlilik, denetleyici.KirlilikKumeleri, -1, "Kirlilik");
        }

        private void Guncelle_Click(object sender, EventArgs e)
        {
            try
            {
                double hassaslik = Convert.ToDouble(txtHassaslik.Text);
                double miktar = Convert.ToDouble(txtMiktar.Text);
                double kirlilik = Convert.ToDouble(txtKirlilik.Text);

                if (hassaslik < 0 || hassaslik > 10 || miktar < 0 || miktar > 10 || kirlilik < 0 || kirlilik > 10)
                {
                    MessageBox.Show("Giriş değerleri 0 ile 10 arasında olmalıdır!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var (donusHizi, sure, deterjan, tetiklenenKurallar) = denetleyici.Hesapla(hassaslik, miktar, kirlilik);

                foreach (DataGridViewRow row in dataGridViewKurallar.Rows)
                {
                    row.Cells["Guc"].Value = "0";
                    row.Selected = false;
                }

                foreach (var (kural, guc) in tetiklenenKurallar)
                {
                    foreach (DataGridViewRow row in dataGridViewKurallar.Rows)
                    {
                        if (row.Cells["Hassaslik"].Value?.ToString() == kural.Hassaslik.Ad &&
                            row.Cells["Miktar"].Value?.ToString() == kural.Miktar.Ad &&
                            row.Cells["Kirlilik"].Value?.ToString() == kural.Kirlilik.Ad)
                        {
                            row.Cells["Guc"].Value = guc.ToString("F2");
                            row.Selected = true;
                        }
                    }
                }

                denetleyici.GirisGrafikCiz(chartHassaslik, denetleyici.HassaslikKumeleri, hassaslik, "Hassaslık");
                denetleyici.GirisGrafikCiz(chartMiktar, denetleyici.MiktarKumeleri, miktar, "Miktar");
                denetleyici.GirisGrafikCiz(chartKirlilik, denetleyici.KirlilikKumeleri, kirlilik, "Kirlilik");

                denetleyici.GrafikCiz(chartDonusHizi, denetleyici.DonusHiziKumeleri, donusHizi, 0, 10, "Dönüş Hızı", tetiklenenKurallar);
                denetleyici.GrafikCiz(chartSure, denetleyici.SureKumeleri, sure, 0, 100, "Süre", tetiklenenKurallar);
                denetleyici.GrafikCiz(chartDeterjan, denetleyici.DeterjanKumeleri, deterjan, 0, 300, "Deterjan", tetiklenenKurallar);

                lblDonusHizi.Text = $"Dönüş Hızı: {donusHizi:F2}";
                lblSure.Text = $"Süre: {sure:F2}";
                lblDeterjan.Text = $"Deterjan: {deterjan:F2}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Lütfen geçerli bir sayı girin!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}