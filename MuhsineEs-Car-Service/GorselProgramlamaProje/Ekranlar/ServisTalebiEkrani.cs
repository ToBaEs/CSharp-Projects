using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GorselProgramlamaProje.Ekranlar
{
    public partial class ServisTalebiEkrani : Form
    {
        public ServisTalebiEkrani()
        {
            InitializeComponent();
        }

        private void Yetkili()
        {
            string sorgu = @"SELECT ID,
                           (yetkilisiIsim + ' ' + yetkiliSoyisim + ' (' + yetkiliKullaniciAdi + ')' ) AS YetkiliBilgi
                            FROM yetkili 
                            ORDER BY yetkilisiIsim ASC";
            SqlConnection baglan = baglanti.Baglanti();
            using (baglan)
            {
                try
                {
                    if (baglan.State == ConnectionState.Closed)
                        baglan.Open();
                    SqlDataAdapter sqlda = new SqlDataAdapter(sorgu, baglan);
                    DataTable dt = new DataTable();
                    sqlda.Fill(dt);

                    yetkiliSecimiCBOX.DataSource = dt;
                    yetkiliSecimiCBOX.DisplayMember = "YetkiliBilgi";
                    yetkiliSecimiCBOX.ValueMember = "ID";

                    yetkiliSecimiCBOX.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hata {ex.Message}","Hata",MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        SqlBaglantisi baglanti = new SqlBaglantisi();
        private void ServisTalebiEkrani_Load(object sender, EventArgs e)
        {
            Yetkili();
        }

        private void talepGonderBTN_Click(object sender, EventArgs e)
        {
            if (!randevuTarihMTXT.MaskCompleted || !randevuSaatiMTXT.MaskCompleted)
            {
                MessageBox.Show("Lütfen Tarih ve Saat alanlarını Eksiksiz Doldurun", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(servisTalepNedeniTXT.Text))
            {
                MessageBox.Show("Lütfen Talep Nedeninizi veya Probleminizi Yazınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (yetkiliSecimiCBOX.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen Sizle İlgilenecek Yetkiliyi Seçiniz");
                return;
            }
            int secilenYetkiliID = Convert.ToInt32(yetkiliSecimiCBOX.SelectedValue);

            DateTime tarihKontrol;
            TimeSpan saatKontrol;
            if (!DateTime.TryParse(randevuTarihMTXT.Text, out tarihKontrol))
            {
                MessageBox.Show("Geçersiz Bir Tarih Bilgisi Girdiniz.", "Format Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!TimeSpan.TryParse(randevuSaatiMTXT.Text, out saatKontrol))
            {
                MessageBox.Show("Geçersiz Bir Saat Bilgisi Girdiniz.", "Format Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            TimeSpan mesaiBaslangic = new TimeSpan(7, 3, 0);
            TimeSpan mesaiBitis = new TimeSpan(20, 3, 0);
            if (saatKontrol < mesaiBaslangic || saatKontrol > mesaiBitis)
            {
                MessageBox.Show("Servisimiz 07:30 ila 20:30 Saatleri Arasında Açıktır. Lütfen Bu Saatler Arasında Randevu Alınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime tamRandevuZamani = tarihKontrol.Date + saatKontrol;

            if (tamRandevuZamani < DateTime.Now)
            {
                MessageBox.Show("Geçmiş bir zamana Randevu Alamazsınız.");
                return;
            }

            SqlConnection baglan = baglanti.Baglanti();
            using (baglan)
            {
                try
                {
                    if (baglan.State == ConnectionState.Closed)
                        baglan.Open();
                    int kullaniciAracID = 0;
                    string aracBul = "SELECT aracID FROM uyeler WHERE ID = @uyeID";
                    SqlCommand aracKomut = new SqlCommand(aracBul, baglan);
                    aracKomut.Parameters.AddWithValue("@uyeID", AktifOturum.Oturum.girisYapanID);

                    Object sonuc = aracKomut.ExecuteScalar();

                    if (sonuc != null && sonuc != DBNull.Value)
                        kullaniciAracID = Convert.ToInt32(sonuc);
                    else
                    {
                        MessageBox.Show("Porfilinizde Kayıtlı Araç Bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    string servisRandevu = @"INSERT INTO servis
                                           (uyeID, aracID, servisTalebi, randevuTarihi, randevuOnay, yetkiliID)
                                            VALUES
                                           (@uyeID, @aracID, @servisTalebi, @randevuTarihi, 0, @yetkiliID)";
                    SqlCommand ekle = new SqlCommand(servisRandevu, baglan);
                    ekle.Parameters.AddWithValue("@uyeID", AktifOturum.Oturum.girisYapanID);
                    ekle.Parameters.AddWithValue("@aracID", kullaniciAracID);
                    ekle.Parameters.AddWithValue("@servisTalebi", servisTalepNedeniTXT.Text.Trim());
                    ekle.Parameters.AddWithValue("@randevuTarihi", tamRandevuZamani);
                    if(yetkiliSecimiCBOX.SelectedValue != null && (int)yetkiliSecimiCBOX.SelectedValue != 0)
                    {
                        ekle.Parameters.AddWithValue("@yetkiliID", yetkiliSecimiCBOX.SelectedValue);
                    }

                        ekle.ExecuteNonQuery();

                    MessageBox.Show("İşleminiz Başarıyla Alınmıştır. Geri Kalan Süreci Randevular Pencerisinden Takip Edebilirsinizç","İşlem Başarılı",MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hata {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
