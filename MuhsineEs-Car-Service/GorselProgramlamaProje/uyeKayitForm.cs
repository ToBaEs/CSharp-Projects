using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;

namespace GorselProgramlamaProje
{
    public partial class uyeKayitForm : Form
    {
        bool sifreEslesmesi = false;

        object secilenAracID = DBNull.Value;
        SqlBaglantisi baglanti = new SqlBaglantisi();
        public uyeKayitForm()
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

        private void kayitOlBTN_Click(object sender, EventArgs e)
        {
            if (isimTXT.Text == "" || soyisimTXT.Text == "" || !tcKimlikMTXT.MaskFull || mailTXT.Text == "" ||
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
            string duzgunPlaka = plakaTXT.Text.Trim().ToUpper().Replace(" ", "");
            if (duzgunPlaka.Length < 7 || duzgunPlaka.Length > 8)
            {
                MessageBox.Show("Plaka, boşluklar hariç 7 veya 8 karakter olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!Regex.IsMatch(duzgunPlaka, "^[a-zA-Z0-9]*$"))
            {
                MessageBox.Show("Plakada özel karakter kullanılamaz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!Regex.IsMatch(duzgunIsim, "^[a-zA-ZçÇğĞıİöÖşŞüÜ ]*$") || !Regex.IsMatch(duzgunSoyisim, "^[a-zA-ZçÇğĞıİöÖşŞüÜ ]*$"))
            {
                MessageBox.Show("İsim ve Soyisim alanında rakam ya da özel karakter kullanılamaz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!Regex.IsMatch(tcKimlikMTXT.Text, "^[0-9]*$"))
            {
                MessageBox.Show("T.C. Kimlikte Özel karakter ya da harf kullanılamaz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (aracUreticisiCBOX.SelectedIndex != -1 && aracModelCBOX.SelectedIndex != -1)
            {
                string idSorgusu = "SELECT ID FROM araclar WHERE aracUreticiIsmi=@marka AND aracModel=@model";
                SqlCommand idkomut = new SqlCommand(idSorgusu, baglanti.Baglanti());
                idkomut.Parameters.AddWithValue("@marka", aracUreticisiCBOX.Text);
                idkomut.Parameters.AddWithValue("@model", aracModelCBOX.Text);

                object sonuc = idkomut.ExecuteScalar();

                if (sonuc != null)
                {
                    secilenAracID = (int)sonuc;
                }
            }

            try
            {
                string uniqueKontrol = "SELECT COUNT(*) FROM uyeler WHERE tcKimlik=@p1 OR mail=@p2 OR kullaniciIsmi=@p3 OR aracPlaka=@p4";
                SqlCommand kontrol = new SqlCommand(uniqueKontrol, baglanti.Baglanti());
                kontrol.Parameters.AddWithValue("@p1", tcKimlikMTXT.Text);
                kontrol.Parameters.AddWithValue("@p2", mailTXT.Text);
                kontrol.Parameters.AddWithValue("@p3", kullaniciIsmiTXT.Text);
                kontrol.Parameters.AddWithValue("@p4", duzgunPlaka);

                int kayitSayisi = (int)kontrol.ExecuteScalar();

                if (kayitSayisi > 0)
                {
                    MessageBox.Show("Bu T.C. Kimlik, Kullanıcı Adı, e-posta ya da Araç Plakanız kayıtlı başka bir üye tarafından kullanılıyor." +
                    "\nLütfen Kendi Bilgilerinizi Giriniz.", "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    baglanti.Baglanti().Close();
                    return;
                }
                else
                {
                    SqlCommand eklemeKomudu = new SqlCommand("INSERT INTO uyeler (isim, soyisim, tcKimlik, mail, kullaniciIsmi, kullaniciSifre, aracPlaka, aracID) VALUES (@p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8)", baglanti.Baglanti());
                    eklemeKomudu.Parameters.AddWithValue("@p1", duzgunIsim);
                    eklemeKomudu.Parameters.AddWithValue("@p2", duzgunSoyisim);
                    eklemeKomudu.Parameters.AddWithValue("@p3", tcKimlikMTXT.Text);
                    eklemeKomudu.Parameters.AddWithValue("@p4", mailTXT.Text);
                    eklemeKomudu.Parameters.AddWithValue("@p5", kullaniciIsmiTXT.Text);
                    eklemeKomudu.Parameters.AddWithValue("@p6", sifreYenidenTXT.Text);
                    eklemeKomudu.Parameters.AddWithValue("@p7", duzgunPlaka);
                    eklemeKomudu.Parameters.AddWithValue("@p8", secilenAracID);

                    eklemeKomudu.ExecuteNonQuery();
                    baglanti.Baglanti().Close();

                    MessageBox.Show($"Sayın {duzgunIsim} {duzgunSoyisim} Kayıt İşleminiz Başarıyla Gerçekleşti.", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void sifreMTXT_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
        private void sifreMTXT_TextChanged(object sender, EventArgs e)
        {
            sifreKontrol();
        }
        private void sifreYenidenTXT_TextChanged(object sender, EventArgs e)
        {
            sifreKontrol();
        }

        private void sifreYenidenTXT_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
        }

        private void tcKimlikMTXT_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
        }

        private void uyeKayitForm_Load(object sender, EventArgs e)
        {
            tcKimlikMTXT.Mask = "00000000000";
            plakaTXT.MaxLength = 8;
            sifreYenidenTXT.Mask = "";
            sifreYenidenTXT.PasswordChar = '*';
            sifreMTXT.Mask = "";
            sifreMTXT.PasswordChar = '*';

            sifreMTXT.TextChanged += (s, args) => sifreKontrol();
            sifreYenidenTXT.TextChanged += (s, args) => sifreKontrol();

            aracUreticisiCBOX.Items.Clear();
            SqlCommand MarkaTekrarOnleyici = new SqlCommand("SELECT DISTINCT aracUreticiIsmi FROM araclar", baglanti.Baglanti());
            SqlDataReader dataReader = MarkaTekrarOnleyici.ExecuteReader();
            while (dataReader.Read())
            {
                aracUreticisiCBOX.Items.Add(dataReader["aracUreticiIsmi"].ToString());
            }
            baglanti.Baglanti().Close();
        }

        private void aracUreticisiCBOX_SelectedIndexChanged(object sender, EventArgs e)
        {
            aracModelCBOX.Items.Clear();
            aracModelCBOX.Text = "";
            SqlCommand modelSecici = new SqlCommand("SELECT aracmodel FROM araclar WHERE aracUreticiIsmi=@p1", baglanti.Baglanti());
            modelSecici.Parameters.AddWithValue("@p1", aracUreticisiCBOX.Text);

            SqlDataReader dataReader = modelSecici.ExecuteReader();
            while (dataReader.Read())
            {
                aracModelCBOX.Items.Add(dataReader["aracModel"].ToString());
            }
            baglanti.Baglanti().Close();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            baglanti.Baglanti().Close();
            uyeForm ugf = new uyeForm();
            this.Hide();
            ugf.ShowDialog();
            this.Close();
        }
    }
}
