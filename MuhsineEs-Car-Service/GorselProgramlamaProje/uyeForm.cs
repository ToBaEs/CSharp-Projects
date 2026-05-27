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
using System.Linq.Expressions;

namespace GorselProgramlamaProje
{
    public partial class uyeForm : Form
    {
        public uyeForm()
        {
            InitializeComponent();
        }

        private void uyeGirisBTN_Click(object sender, EventArgs e)
        {
                SqlBaglantisi baglan = new SqlBaglantisi();
                SqlConnection server = baglan.Baglanti();             
                SqlCommand komut = new SqlCommand("Select * From dbo.uyeler where kullaniciIsmi=@p1 AND kullaniciSifre=@p2", server);
                komut.Parameters.AddWithValue("@p1", textBox1.Text);
                komut.Parameters.AddWithValue("@p2", maskedTextBox1.Text);

                SqlDataReader kontrol = komut.ExecuteReader();
                if (kontrol.Read())
                {
                    MessageBox.Show("Başarılı \nHoşgeldiniz! " + kontrol["isim"].ToString() + " " + kontrol["soyisim"].ToString(),"İşlem Başarılı",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    
                    AktifOturum.Oturum.Rol = "Üye";
                    AktifOturum.Oturum.AdSoyad = $"{kontrol["isim"].ToString()} {kontrol["soyisim"].ToString()}";
                    AktifOturum.Oturum.girisYapanID = Convert.ToInt32(kontrol["ID"]);

                    ServisForm sf = new ServisForm();
                    this.Hide();
                    sf.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Yanlış Kullanıcı Adı ve ya Şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    maskedTextBox1.Clear();
                    label3.Visible = true;
                    label4.Visible = true;
                    linkLabel1.Visible = true;
                }
                server.Close();
            }

        private void uyeForm_Load(object sender, EventArgs e)
        {
            maskedTextBox1.Mask = "";
            maskedTextBox1.PasswordChar = '*';
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            sifreSifirlamaForm ssf = new sifreSifirlamaForm();
            ssf.ShowDialog();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            uyeKayitForm ukf = new uyeKayitForm();
            this.Hide();
            ukf.ShowDialog();
            this.Close();
        }
    }
}
