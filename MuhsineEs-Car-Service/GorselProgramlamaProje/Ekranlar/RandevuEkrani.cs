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

    public partial class RandevuEkrani : Form
    {
        
        public RandevuEkrani()
        {
            InitializeComponent();
        }
        private void RandevuGosterme()
        {
            SqlBaglantisi baglan = new SqlBaglantisi();
            SqlConnection baglanti = baglan.Baglanti();
            /*Case Kullanma Sebebimiz tinyint olarak kaydedip 0 1 2 3 4 5 arası değer verilcek olması ve bu değerler sırasıyla
            Bekliyor, Onaylandı, Reddedildi,Serviste,Parça Bekliyor ve Hazır olacak bunları uzun uzun yazarak veri tabanında yer kaplayacağına,
            boolean değer benzeri bir sistem yaptım.*/
            string sorgu = @"SELECT s.ID,                                   
                                   (u.isim + ' ' + u.soyisim) AS uyeIsimSoyisim,
                                    u.mail,
                                    s.randevuOlusturmaTarihi,
                                    s.randevuTarihi,
                                   (a.aracUreticiIsmi + ' ' + a.aracModel) AS aracUreticiveModel,
                                    s.servisTalebi,
                                    CASE
                                        WHEN s.randevuOnay = 0 THEN 'Bekliyor'
                                        WHEN s.randevuOnay = 1 THEN 'Onaylandı'
                                        WHEN s.randevuOnay = 2 THEN 'Reddedildi'
                                        WHEN s.randevuOnay = 3 THEN 'Serviste'
                                        WHEN s.randevuOnay = 4 THEN 'Parça Bekleniyor'
                                        WHEN s.randevuOnay = 5 THEN 'Hazır'
                                        ELSE 'Belirsiz'
                                    END AS aracDurumu,
                                    s.randevuRetSebep,
                                   (y.yetkilisiIsim + ' ' + y.yetkiliSoyisim) AS yetkiliIsimSoyisim,
                                    y.yetkiliMail
                            FROM servis s
                            INNER JOIN uyeler u ON s.uyeID = u.ID
                            INNER JOIN araclar a ON s.aracID = a.ID
                            LEFT JOIN yetkili y ON s.yetkiliID = y.ID";

            if(AktifOturum.Oturum.Rol != "Yetkili")
            {
                sorgu += " WHERE s.uyeID = @parametreID";
            }

            using (baglanti)
            {
                try
                {
                    if (baglanti.State == ConnectionState.Closed)
                        baglanti.Open();
                    SqlDataAdapter sqlda = new SqlDataAdapter(sorgu, baglanti);

                    if (AktifOturum.Oturum.Rol != "Yetkili")
                        sqlda.SelectCommand.Parameters.AddWithValue("@parametreID", AktifOturum.Oturum.girisYapanID);

                    DataTable dt = new DataTable();

                    sqlda.Fill(dt);
                    randevuListesi.DataSource = dt;

                    if(dt.Rows.Count == 0)
                    {
                        string mesaj = (AktifOturum.Oturum.Rol == "Yetkili")
                            ? "Sistemde Henüz Hiç Randevu Kaydı Yok."
                            : "Size Ait Bir Randevu Talebi Bulunamadı.";
                        MessageBox.Show(mesaj,"Bilgi",MessageBoxButtons.OK, MessageBoxIcon.Information);

                        randevuListesi.DataSource = null;
                        return;
                    }
                    randevuListesi.Columns["uyeIsimSoyisim"].HeaderText = "Üye Adı Soyadı";
                    randevuListesi.Columns["mail"].HeaderText = "E-Posta";
                    randevuListesi.Columns["randevuOlusturmaTarihi"].HeaderText = "Randevu Oluşturma Tarihi";
                    randevuListesi.Columns["randevuTarihi"].HeaderText = "Randevu Tarihi";
                    randevuListesi.Columns["servisTalebi"].HeaderText = "Servis Talebi";
                    randevuListesi.Columns["aracUreticiveModel"].HeaderText = "Araç Üreticisi ve Modeli";
                    randevuListesi.Columns["aracDurumu"].HeaderText = "Arabanın Durumu";
                    randevuListesi.Columns["randevuRetSebep"].HeaderText = "Randevu Ret Sebebi";
                    randevuListesi.Columns["yetkiliIsimSoyisim"].HeaderText = "Yetkili Adı Soyadı";
                    randevuListesi.Columns["yetkiliMail"].HeaderText = "Yetkili E-Postası";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hata {ex.Message}", "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void RandevuEkrani_Load(object sender, EventArgs e)
        {          
        }

        private void guncelleBTN_Click(object sender, EventArgs e)
        {
            guncelleBTN.Text = "Güncelle";
            RandevuGosterme();

        }
    }
}
