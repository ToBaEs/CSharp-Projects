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

namespace GorselProgramlamaProje
{
    public partial class sifreSifirlamaForm : Form
    {
        public sifreSifirlamaForm()
        {
            InitializeComponent();
        }

        private void sifreDegistirBTN_Click(object sender, EventArgs e)
        {
            string sifre, sifreynd;
            sifre = maskedTextBox1.Text;
            sifreynd = maskedTextBox2.Text;           
            SqlBaglantisi baglan = new SqlBaglantisi();
            SqlConnection server = baglan.Baglanti();

            try
            {
                if (uyeRBTN.Checked)
                {
                    if (textBox1.Text.Length != 11)
                    {
                        MessageBox.Show("T.C. Kimlik Numarası 11 Hane Olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (sifre != sifreynd)
                    {
                        MessageBox.Show("Girdiğiniz Şifreler Uyuşmuyor. Tekrar Deneyiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    SqlCommand komut = new SqlCommand("Update dbo.uyeler SET kullaniciSifre=@p1 WHERE tcKimlik=@p2", server);
                    komut.Parameters.AddWithValue("@p1", sifreynd.ToString());
                    komut.Parameters.AddWithValue("@p2", textBox1.Text);

                    int sonuc = komut.ExecuteNonQuery();
                    if (sonuc > 0)
                    {
                        MessageBox.Show("Şifreniz Başarıyla Güncellendi.", "İşlem Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        uyeForm uf = new uyeForm();
                        server.Close();
                        this.Close();
                    }
                    else
                        MessageBox.Show("Bu T.C. Kimliğe ait bir kullanıcı bulunamadı.", "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (yetkiliRBTN.Checked)
                {
                    SqlCommand komut = new SqlCommand("Update dbo.yetkili SET yetkiliSifre=@p1 WHERE yetkiliKullaniciAdi=@p2", server);
                    komut.Parameters.AddWithValue("@p1", sifreynd.ToString());
                    komut.Parameters.AddWithValue("@p2", textBox1.Text);

                    int sonuc = komut.ExecuteNonQuery();
                    if (sonuc > 0)
                    {
                        MessageBox.Show("Şifreniz Başarıyla Güncellendi.", "İşlem Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        uyeForm uf = new uyeForm();
                        server.Close();
                        this.Close();
                    }
                    else
                        MessageBox.Show("Bu Kullanıcı Adına ait bir yetkili bulunamadı.", "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata! "+ ex.Message,"Kritik Hata", MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void sifreSifirlamaForm_Load(object sender, EventArgs e)
        {
            maskedTextBox1.Mask = "";
            maskedTextBox1.PasswordChar = '*';
            maskedTextBox2.Mask = "";
            maskedTextBox2.PasswordChar = '*';
        }

        private void yetkiliRBTN_CheckedChanged(object sender, EventArgs e)
        {
            if (yetkiliRBTN.Checked)
            {
                label1.Text = "Kullanıcı Adı: ";
            }
        }

        private void uyeRBTN_CheckedChanged(object sender, EventArgs e)
        {
            if (uyeRBTN.Checked)
            {
                label1.Text = "T.C. Kimlik No:";
            }
        }
    }
}
