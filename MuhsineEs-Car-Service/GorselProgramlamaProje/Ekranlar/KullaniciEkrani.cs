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
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;

namespace GorselProgramlamaProje.Ekranlar
{
    public partial class KullaniciEkrani : Form
    {
        public KullaniciEkrani()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            sifreSifirlamaForm ssf = new sifreSifirlamaForm();
            ssf.Show();
        }

        SqlBaglantisi baglanti = new SqlBaglantisi();

        private void ProfilBilgileri()
        {
            if (AktifOturum.Oturum.Rol == "Yetkili")
            {
                string komutYetkili = @"SELECT
                                        y.yetkiliKullaniciAdi,y.yetkiliMail
                                        FROM yetkili y
                                        WHERE y.ID = @id";
                SqlConnection baglanYetkili = baglanti.Baglanti();
                using (baglanYetkili)
                {
                    try
                    {
                        if (baglanYetkili.State == ConnectionState.Closed)
                            baglanYetkili.Open();

                        SqlCommand cmdYetkili = new SqlCommand(komutYetkili, baglanYetkili);
                        cmdYetkili.Parameters.AddWithValue("@id", AktifOturum.Oturum.girisYapanID);
                        SqlDataReader sqldrYetkili = cmdYetkili.ExecuteReader();
                        if (sqldrYetkili.Read())
                        {
                            adSoyadTXT.Text = AktifOturum.Oturum.AdSoyad;
                            kullaniciAdiTXT.Text = sqldrYetkili["yetkiliKullaniciAdi"].ToString();
                            mailTXT.Text = sqldrYetkili["yetkiliMail"].ToString();
                            aracMarkaTXT.Text = "-";
                            aracModelTXT.Text = "-";
                            aracPlakaTXT.Text = "-";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Hata {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                return;
            }
            string komut = @"SELECT 
                            u.isim, u.soyisim, u.kullaniciIsmi, u.mail, u.aracPlaka,
                            a.aracUreticiIsmi, a.aracModel
                            FROM uyeler u 
                            INNER JOIN araclar a On u.aracID = a.ID
                            WHERE u.ID = @id";
            SqlConnection baglan = baglanti.Baglanti();
            using (baglan)
            {
                try
                {
                    if (baglan.State == ConnectionState.Closed)
                        baglan.Open();

                    SqlCommand cmd = new SqlCommand(komut, baglan);
                    cmd.Parameters.AddWithValue("@id", AktifOturum.Oturum.girisYapanID);

                    SqlDataReader sqldr = cmd.ExecuteReader();

                    if (sqldr.Read())
                    {
                        adSoyadTXT.Text = sqldr["isim"].ToString() + " " + sqldr["soyisim"].ToString();
                        kullaniciAdiTXT.Text = sqldr["kullaniciIsmi"].ToString();
                        mailTXT.Text = sqldr["mail"].ToString();
                        aracModelTXT.Text = sqldr["aracModel"].ToString();
                        aracPlakaTXT.Text = sqldr["aracPlaka"].ToString(); 
                        aracPlakaTXT.Text = sqldr["aracPlaka"].ToString();
                        aracMarkaTXT.Text = sqldr["aracUreticiIsmi"].ToString();
                        aracModelTXT.Text = sqldr["aracModel"].ToString();
                        Markalar();
                        string gelenMarka = sqldr["aracUreticiIsmi"].ToString();
                        aracMarkasıCBOX.Text = gelenMarka;
                        ModelYukleme(gelenMarka);
                        string gelenModel = sqldr["aracModel"].ToString();
                        aracModeliCBOX.Text = gelenModel;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hata {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void Markalar()
        {
            aracMarkasıCBOX.Items.Clear();

            string sql = "SELECT DISTINCT aracUreticiIsmi FROM araclar";

            SqlConnection baglan = baglanti.Baglanti();
            using (baglan)
            {
                try
                {
                    if (baglan.State == ConnectionState.Closed)
                        baglan.Open();
                    SqlCommand cmd = new SqlCommand(sql, baglan);
                    SqlDataReader sqldr = cmd.ExecuteReader();

                    while (sqldr.Read())
                    {
                        aracMarkasıCBOX.Items.Add(sqldr["aracUreticiIsmi"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hata {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }
        private void AyarlamaModu(bool duzenlemeModu)
        {

            adSoyadTXT.ReadOnly = !duzenlemeModu;
            kullaniciAdiTXT.ReadOnly = !duzenlemeModu;
            mailTXT.ReadOnly = !duzenlemeModu;
            aracMarkaTXT.ReadOnly = !duzenlemeModu;
            aracModelTXT.ReadOnly = !duzenlemeModu;
            aracPlakaTXT.ReadOnly = !duzenlemeModu;
            if(duzenlemeModu)
            {
                adSoyadTXT.BackColor = Color.White;
                kullaniciAdiTXT.BackColor = Color.White;
                mailTXT.BackColor = Color.White;
                aracPlakaTXT.BackColor = Color.White;
            }
            else
            {
                adSoyadTXT.BackColor = Color.SeaShell;
                kullaniciAdiTXT.BackColor = Color.SeaShell;
                mailTXT.BackColor = Color.SeaShell;
                aracPlakaTXT.BackColor = Color.SeaShell;
            }


            if (AktifOturum.Oturum.Rol == "Yetkili")
            {
                aracMarkasıCBOX.Visible = false;
                aracModeliCBOX.Visible = false;

                aracMarkaTXT.Visible = true;
                aracModelTXT.Visible = true;
                aracMarkaTXT.ReadOnly = true;
                aracModelTXT.ReadOnly = true;
            }
            else
            {
                if (duzenlemeModu)
                {
                    aracMarkaTXT.Visible = false;
                    aracModelTXT.Visible = false;

                    aracMarkasıCBOX.Visible = true;
                    aracModeliCBOX.Visible = true;
                    aracMarkasıCBOX.Enabled = true;
                    aracModeliCBOX.Enabled = true;
                }
                else
                {
                    aracMarkaTXT.Visible = true;
                    aracModelTXT.Visible = true;
                    aracMarkaTXT.ReadOnly = true;
                    aracModelTXT.ReadOnly = true;

                    aracMarkasıCBOX.Visible = false;
                    aracModeliCBOX.Visible = false;
                }
            }

        }
        private void KullaniciEkrani_Load(object sender, EventArgs e)
        {
            aracMarkasıCBOX.Visible = false;
            aracModeliCBOX.Visible = false;
            aracModeliCBOX.Enabled=false;
            aracMarkasıCBOX.Enabled=false;

            ProfilBilgileri();
        }

        private void profilDuzenlemeBTN_Click(object sender, EventArgs e)
        {
            AyarlamaModu(true);
            profilDuzenlemeBTN.Visible = false;
            kaydetBTN.Visible = true;
        }

        private void cikisYap_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Oturumu Kapatmak İstediğinizden Emin misiniz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                AktifOturum.Oturum.girisYapanID = 0;
                AktifOturum.Oturum.AdSoyad = "";
                AktifOturum.Oturum.Rol = "";

                Application.Restart();
            }
        }

        private void kaydetBTN_Click(object sender, EventArgs e)
        {
            ProfilGuncelle(); 

            AyarlamaModu(false);
            profilDuzenlemeBTN.Visible = true;
            kaydetBTN.Visible = false;


        }

        private void ProfilGuncelle()
        {
            string tamMetin = adSoyadTXT.Text.Trim();
            if (!tamMetin.Contains(" "))
            {
                MessageBox.Show("Lütfen Adınız ve Soyadınız Arasında Boşluk Bırakınız\n\nÖrnek Mukhsina Usmanova", "Format Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int sonBoslukYeri = tamMetin.LastIndexOf(' ');
            string hamIsim = tamMetin.Substring(0, sonBoslukYeri);
            string hamSoyisim = tamMetin.Substring(sonBoslukYeri + 1);
            TextInfo format = new CultureInfo("tr-TR", false).TextInfo;
            string duzgunIsim = format.ToTitleCase(hamIsim.ToLower());
            string duzgunSoyisim = hamSoyisim.ToUpper(new CultureInfo("tr-TR", false));
            if (!Regex.IsMatch(duzgunIsim, "^[a-zA-ZçÇğĞıİöÖşŞüÜ ]*$") || !Regex.IsMatch(duzgunSoyisim, "^[a-zA-ZçÇğĞıİöÖşŞüÜ ]*$"))
            {
                MessageBox.Show("Lütfen Adınızda ve Soyadınızda özel karakter veya rakam kullanmayınız.", "Format Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string duzgunPlaka = "";
            if (AktifOturum.Oturum.Rol != "Yetkili")
            {
                duzgunPlaka = aracPlakaTXT.Text.Trim().ToUpper().Replace(" ", "");
                if (duzgunPlaka.Length < 7 || duzgunPlaka.Length > 8)
                {
                    MessageBox.Show("Lütfen plaka, boşluklar hariç 7 veya 8 karakter olmalıdır.", "Format Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!Regex.IsMatch(duzgunPlaka, "^[a-zA-Z0-9]*$"))
                {
                    MessageBox.Show("Lütfen Plakada özel karakter veya Türkçe karakter kullanmayınız.", "Format Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            SqlConnection baglan = baglanti.Baglanti();
            int yeniAracID = 0;
            if(AktifOturum.Oturum.Rol != "Yetkili")
            {
                if(string.IsNullOrEmpty(aracMarkasıCBOX.Text) || string.IsNullOrEmpty(aracModeliCBOX.Text))
                {
                    MessageBox.Show("Lütfen Araç Marka ve Modelini Listeden Seçiniz.","Format Hatası",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string idSorgusu = "SELECT ID FROM araclar WHERE aracUreticiIsmi=@marka AND aracModel=@model";
                using (SqlConnection idKontrol = baglanti.Baglanti())
                {
                    if(idKontrol.State == ConnectionState.Closed)
                        idKontrol.Open();
                    SqlCommand idKomut = new SqlCommand(idSorgusu, idKontrol);
                    idKomut.Parameters.AddWithValue("@marka",aracMarkasıCBOX.Text);
                    idKomut.Parameters.AddWithValue("@model", aracModeliCBOX.Text);

                    object sonuc = idKomut.ExecuteScalar();
                    if(sonuc != null)
                        yeniAracID = Convert.ToInt32(sonuc);
                }
            }
                    using(SqlConnection kontrolKayitlar = baglanti.Baglanti())
                    {
                        if(kontrolKayitlar.State == ConnectionState.Closed)
                            kontrolKayitlar.Open();
                        string kontrolSQL = "";
                        if (AktifOturum.Oturum.Rol == "Yetkili")
                            kontrolSQL = "SELECT COUNT(*) FROM yetkili WHERE (yetkiliMail=@mail OR yetkiliKullaniciAdi=@kullaniciAdi AND ID !=@id)";
                        else
                            kontrolSQL = "SELECT COUNT(*) FROM uyeler WHERE (mail=@mail OR kullaniciIsmi=@kullaniciAdi OR aracPlaka=@plaka) AND ID != @id";

                        SqlCommand kontrolCMD = new SqlCommand(kontrolSQL, kontrolKayitlar);
                        kontrolCMD.Parameters.AddWithValue("@mail", mailTXT.Text.Trim());
                        kontrolCMD.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdiTXT.Text.Trim());
                        kontrolCMD.Parameters.AddWithValue("@id",AktifOturum.Oturum.girisYapanID);
                        if (AktifOturum.Oturum.Rol != "Yetkili")
                            kontrolCMD.Parameters.AddWithValue("@plaka", duzgunPlaka);

                        int kayitSayisi = (int)kontrolCMD.ExecuteScalar();
                        if(kayitSayisi > 0)
                        {
                            MessageBox.Show("Girdiğiniz Mail, Kullanıcı Adı veya Plaka başka bir üyenin üzerine Kayıtlıdır.","Kritik Hata"
                                ,MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    string sql = "";
                    if (AktifOturum.Oturum.Rol == "Yetkili")
                        sql = "UPDATE yetkili SET yetkilisiIsim=@isim, yetkiliSoyisim=@soyisim, yetkiliKullaniciAdi=@kullaniciAdi ,yetkiliMail=@mail WHERE ID=@id";
                    else
                        sql = "UPDATE uyeler SET isim=@isim, soyisim=@soyisim, kullaniciIsmi=@kullaniciAdi, mail=@mail, aracPlaka=@plaka, aracID=@aracid WHERE ID=@id";
                    
            using (baglan)
            {
                try
                {
                    if (baglan.State == ConnectionState.Closed)
                        baglan.Open();
                    SqlCommand cmd = new SqlCommand(sql, baglan);
                    cmd.Parameters.AddWithValue("@isim", duzgunIsim);
                    cmd.Parameters.AddWithValue("@soyisim", duzgunSoyisim);
                    cmd.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdiTXT.Text);
                    cmd.Parameters.AddWithValue("@mail", mailTXT.Text);
                    cmd.Parameters.AddWithValue("@id", AktifOturum.Oturum.girisYapanID);
                    if (AktifOturum.Oturum.Rol != "Yetkili")
                    {
                        cmd.Parameters.AddWithValue("@plaka", duzgunPlaka);
                        cmd.Parameters.AddWithValue("@aracid", yeniAracID);
                    }

                    cmd.ExecuteNonQuery();

                    AktifOturum.Oturum.AdSoyad = $"{duzgunIsim} {duzgunSoyisim}";
                    adSoyadTXT.Text = $"{duzgunIsim} {duzgunSoyisim}";

                    if(AktifOturum.Oturum.Rol!="Yetkili")
                    {
                        aracMarkaTXT.Text = aracMarkasıCBOX.Text ;
                        aracModelTXT.Text = aracModeliCBOX.Text ;
                        aracPlakaTXT.Text = duzgunPlaka;
                    }

                    MessageBox.Show("Bilgileriniz Başarıyla Güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hata {ex.Message}","Hata",MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void aracMarkasıCBOX_SelectedIndexChanged(object sender, EventArgs e)
        {
            aracModeliCBOX.Text = "";
            ModelYukleme(aracModeliCBOX.Text);
        }
        private void ModelYukleme(string marka)
        {
            aracModeliCBOX.Items.Clear();
            aracModeliCBOX.Text = "";

            string secilenMarka = aracMarkasıCBOX.Text;
            string sql = "SELECT aracModel FROM araclar WHERE aracUreticiIsmi = @marka";

            SqlConnection baglan = baglanti.Baglanti();
            using (baglan)
            {
                try
                {
                    if (baglan.State == ConnectionState.Closed)
                        baglan.Open();
                    SqlCommand cmd = new SqlCommand(sql, baglan);
                    cmd.Parameters.AddWithValue("@marka", secilenMarka);

                    SqlDataReader sqldr = cmd.ExecuteReader();
                    while (sqldr.Read())
                    {
                        aracModeliCBOX.Items.Add(sqldr["aracModel"].ToString());

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hata {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
