using bankacokkatmanlimimari2.Data.Repositories;
using System.Data;

namespace bankacokkatmanlimimari2
{
    public partial class Form1 : Form
    {
        private MusteriRepository musteriRepo;
        private IslemTuruRepository islemTuruRepo;
        private HesapHarRepository hesapHarRepo;

        public Form1()
        {
            InitializeComponent();
            musteriRepo = new MusteriRepository();
            islemTuruRepo = new IslemTuruRepository();
            hesapHarRepo = new HesapHarRepository();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MusterileriYukle();
            IslemTurleriniYukle();
            dtpBaslangic.Value = DateTime.Now.AddDays(-30);
            dtpBitis.Value = DateTime.Now;
        }

        private void MusterileriYukle()
        {
            try
            {
                DataTable dtMusteriler = musteriRepo.TumMusterileriGetir();

                cmbGonMust.DisplayMember = "Musad";
                cmbGonMust.ValueMember = "Musid";
                cmbGonMust.DataSource = dtMusteriler;

                cmbAlMust.DisplayMember = "Musad";
                cmbAlMust.ValueMember = "Musid";
                cmbAlMust.DataSource = dtMusteriler.Copy();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Müşteriler yüklenirken hata: {ex.Message}");
            }
        }

        private void IslemTurleriniYukle()
        {
            try
            {
                DataTable dtIslemTurleri = islemTuruRepo.TumIslemTurleriniGetir();

                cmbIslemTuru.DisplayMember = "turad";
                cmbIslemTuru.ValueMember = "turid";
                cmbIslemTuru.DataSource = dtIslemTurleri;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"İşlem türleri yüklenirken hata: {ex.Message}");
            }
        }

        private void HesaplariYukle(ComboBox comboBox, int musid)
        {
            try
            {
                DataTable dtHesaplar = musteriRepo.MusteriHesaplariniGetir(musid);

                comboBox.DisplayMember = "hesapid";
                comboBox.ValueMember = "hesapid";
                comboBox.DataSource = dtHesaplar;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hesaplar yüklenirken hata: {ex.Message}");
            }
        }

        private void cmbGonMust_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbGonMust.SelectedValue != null && cmbGonMust.SelectedValue != DBNull.Value)
            {
                int musid = Convert.ToInt32(cmbGonMust.SelectedValue);
                HesaplariYukle(cmbGonHesap, musid);
            }
        }

        private void cmbAlMust_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAlMust.SelectedValue != null && cmbAlMust.SelectedValue != DBNull.Value)
            {
                int musid = Convert.ToInt32(cmbAlMust.SelectedValue);
                HesaplariYukle(cmbAlHesap, musid);
            }
        }

        private void btnHesabaAktar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validasyon
                if (cmbGonHesap.SelectedValue == null || cmbAlHesap.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen gönderen ve alıcı hesapları seçiniz.");
                    return;
                }

                if (!decimal.TryParse(txtTutar.Text, out decimal tutar) || tutar <= 0)
                {
                    MessageBox.Show("Lütfen geçerli bir tutar giriniz.");
                    return;
                }

                int gonHesap = Convert.ToInt32(cmbGonHesap.SelectedValue);
                int alHesap = Convert.ToInt32(cmbAlHesap.SelectedValue);
                int islemTuru = Convert.ToInt32(cmbIslemTuru.SelectedValue);

                // Aynı hesaba transfer engelleme
                if (gonHesap == alHesap)
                {
                    MessageBox.Show("Aynı hesaba transfer yapılamaz.");
                    return;
                }

                int result = hesapHarRepo.HesapHareketEkle(gonHesap, alHesap, islemTuru, tutar);

                if (result > 0)
                {
                    MessageBox.Show("İşlem başarıyla kaydedilemedi.");
                    txtTutar.Clear();
                }
                else
                {
                    MessageBox.Show("İşlem kaydedildi.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"İşlem sırasında hata: {ex.Message}");
            }
        }

        private void btnHesapHareketListele_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbGonMust.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen bir müşteri seçiniz.");
                    return;
                }

                int musid = Convert.ToInt32(cmbGonMust.SelectedValue);
                DataTable dtHareketler = hesapHarRepo.GonderenHareketleriGetir(musid);
                dgvHareketler.DataSource = dtHareketler;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hareketler listelenirken hata: {ex.Message}");
            }
        }

        private void btnTariheGoreListele_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime baslangic = dtpBaslangic.Value;
                DateTime bitis = dtpBitis.Value;

                if (baslangic > bitis)
                {
                    MessageBox.Show("Başlangıç tarihi bitiş tarihinden büyük olamaz.");
                    return;
                }

                DataTable dtHareketler = hesapHarRepo.TarihAraligiHareketleriGetir(baslangic, bitis);
                dgvHareketler.DataSource = dtHareketler;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hareketler listelenirken hata: {ex.Message}");
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}