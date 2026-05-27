using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GorselProgramlamaProje
{
    public partial class yetkiliKayitForm : Form
    {
        bool sifreEslesmesi = false;
        SqlBaglantisi baglanti = new SqlBaglantisi();
        public yetkiliKayitForm()
        {
            InitializeComponent();
        }
        public void sifreKontrol()
        {
            string sifre1 = sifreMTXT.Text, sifre2 = sifreYenidenTXT.Text;


            if (string.IsNullOrEmpty(sifre2))
            {
                sifreLB.Text = "...";
                return;
            }

            if (sifre1 == sifre2)
            {
                sifreLB.Text = "Şifreler Eşleşti";
                sifreLB.ForeColor = Color.Green;
                sifreEslesmesi = true;
            }
            else
            {
                sifreLB.Text = "Şifreler Eşleşmiyor!";
                sifreLB.ForeColor = Color.Red;
                sifreEslesmesi = false;
                return;
            }
        }
        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            yetkiliForm ygf = new yetkiliForm();
            this.Hide();
            ygf.ShowDialog();
            this.Close();
        }
        private void sifreMTXT_TextChanged(object sender, EventArgs e)
        {
            sifreKontrol();
        }
        private void sifreYenidenTXT_TextChanged(object sender, EventArgs e)
        {
            sifreKontrol();
        }

        private void kayitOlBTN_Click(object sender, EventArgs e)
        {
            if (isimTXT.Text == "" || soyisimTXT.Text == "" || mailTXT.Text == "" ||
                kullaniciIsmiTXT.Text == "" || sifreMTXT.Text == "" || sifreYenidenTXT.Text == "")
            {
                MessageBox.Show("Lütfen Boş Alanları Doldurunuz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (sifreEslesmesi == false)
            {
                MessageBox.Show("Şifreler Eşleşmiyor Tekrar Deneyiniz.", "Şifreler Farklı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            TextInfo duzenleyici = new CultureInfo("tr-TR", false).TextInfo;
            string duzgunIsim = duzenleyici.ToTitleCase(isimTXT.Text.ToLower());
            string duzgunSoyisim = duzenleyici.ToTitleCase(soyisimTXT.Text.ToUpper());
            if (!Regex.IsMatch(duzgunIsim, "^[a-zA-ZçÇğĞıİöÖşŞüÜ ]*$") || !Regex.IsMatch(duzgunSoyisim, "^[a-zA-ZçÇğĞıİöÖşŞüÜ ]*$"))
            {
                MessageBox.Show("İsim ve Soyisim alanında rakam ya da özel karakter kullanılamaz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }          

            try
            {
                string uniqueKontrol = "SELECT COUNT(*) FROM yetkili WHERE yetkiliKullaniciAdi=@p1 OR yetkiliMail=@p2";
                SqlCommand kontrol = new SqlCommand(uniqueKontrol, baglanti.Baglanti());
                kontrol.Parameters.AddWithValue("@p1", kullaniciIsmiTXT.Text);
                kontrol.Parameters.AddWithValue("@p2", mailTXT.Text);

                int kayitSayisi = (int)kontrol.ExecuteScalar();

                if (kayitSayisi > 0)
                {
                    MessageBox.Show("Girdiğiniz Kullanıcı Adı ya da e-posta kayıtlı başka bir yetkili tarafından kullanılıyor." +
                    "\nLütfen Kendi Bilgilerinizi Giriniz.", "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    baglanti.Baglanti().Close();
                    return;
                }
                else
                {
                    SqlCommand eklemeKomudu = new SqlCommand("INSERT INTO yetkili (yetkilisiIsim, yetkiliSoyisim, yetkiliMail, yetkiliKullaniciAdi, yetkiliSifre) VALUES (@p1, @p2, @p3, @p4, @p5)", baglanti.Baglanti());
                    eklemeKomudu.Parameters.AddWithValue("@p1", duzgunIsim);
                    eklemeKomudu.Parameters.AddWithValue("@p2", duzgunSoyisim);
                    eklemeKomudu.Parameters.AddWithValue("@p3", mailTXT.Text);
                    eklemeKomudu.Parameters.AddWithValue("@p4", kullaniciIsmiTXT.Text);
                    eklemeKomudu.Parameters.AddWithValue("@p5", sifreYenidenTXT.Text);

                    eklemeKomudu.ExecuteNonQuery();
                    baglanti.Baglanti().Close();

                    MessageBox.Show($"Sayın Yetkilimiz {duzgunIsim} {duzgunSoyisim} Kayıt İşleminiz Başarıyla Gerçekleşti.", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Form1 anaMenu = new Form1();
                    this.Hide();
                    anaMenu.ShowDialog();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                if (baglanti.Baglanti().State == ConnectionState.Open)
                    baglanti.Baglanti().Close();

                MessageBox.Show("Bir Hata Oluştu: " + ex.Message, "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void yetkiliKayitForm_Load(object sender, EventArgs e)
        {
            sifreYenidenTXT.Mask = "";
            sifreYenidenTXT.PasswordChar = '*';
            sifreMTXT.Mask = "";
            sifreMTXT.PasswordChar = '*';

            sifreMTXT.TextChanged += (s, args) => sifreKontrol();
            sifreYenidenTXT.TextChanged += (s, args) => sifreKontrol();
        }
    }
}
