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
    public partial class ServisOnayEkrani : Form
    {
        public ServisOnayEkrani()
        {
            InitializeComponent();
        }
        SqlBaglantisi baglanti = new SqlBaglantisi();
        int secilenID = 0;
        int yeniDurumKodu = -1;

        private void ListeyiYenile()
        {
            string sorgu = @"SELECT s.ID,
                           (u.isim + ' ' + u.soyisim) AS Musteri,
                            u.aracPlaka,
                           (a.aracUreticiIsmi + ' ' + a.aracModel) AS Arac,
                            s.servisTalebi,
                            s.randevuOnay,
                            CASE
                                WHEN s.randevuOnay = 0 THEN 'Yeni Talep'
                                WHEN s.randevuOnay = 1 THEN 'Onaylandı (Sırada)'
                                WHEN s.randevuOnay = 3 THEN 'Serviste'
                                WHEN s.randevuOnay = 4 THEN 'Parça Bekliyor'
                            END AS DurumMetni
                            FROM servis s
                            INNER JOIN uyeler u ON s.uyeID = u.ID
                            INNER JOIN araclar a ON s.aracID = a.ID
                            WHERE s.randevuOnay IN (0,1,3,4)";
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
                    randevuListesi.DataSource = dt;
                    if (dt.Rows.Count > 0)
                    {
                        randevuListesi.Columns["ID"].HeaderText = "ID";
                        randevuListesi.Columns["randevuOnay"].Visible = false;
                        randevuListesi.Columns["Musteri"].HeaderText = "Müşteri";
                        randevuListesi.Columns["Arac"].HeaderText = "Araç";
                        randevuListesi.Columns["aracPlaka"].HeaderText = "Plaka";
                        randevuListesi.Columns["servisTalebi"].HeaderText = "Talep";
                        randevuListesi.Columns["DurumMetni"].HeaderText = "Durum";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hata {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ServisOnayEkrani_Load(object sender, EventArgs e)
        {
            if (AktifOturum.Oturum.Rol != "Yetkili")
            {
                MessageBox.Show("Yetkisiz Giriş!", "Dikkat", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            label2.Visible = false;
            groupBox1.Visible = false;
            kaydetBTN.Visible = false;
            ListeyiYenile();
        }

        private void guncelleBTN_Click(object sender, EventArgs e)
        {
            if (randevuListesi.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen İşlem Yapılcak Kaydı Seçiniz.");
                return;
            }
            secilenID = Convert.ToInt32(randevuListesi.CurrentRow.Cells["ID"].Value);

            groupBox1.Visible = true;
            yeniDurumKodu = -1;
            label2.Visible = true;
            kaydetBTN.Visible= true;
            label2.Text = "Seçilen ID:" + secilenID;

        }

        private void kaydetBTN_Click(object sender, EventArgs e)
        {
            if (secilenID == 0)
            {
                MessageBox.Show("Lütfen Önce Listeden bir Kayıt seçip 'Durumu' Güncelleyiniz", "Dikkat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (yeniDurumKodu == -1)
            {
                MessageBox.Show("Lütfen Renkli Butonlardan birini seçerek işlemi tamamlayınız.", "Dikkat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (yeniDurumKodu == 2 && string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Reddetme işlemi için açıklama girmek zorunludur!","Dikkat",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }
            SqlConnection baglan = baglanti.Baglanti();
            string sql = "";
            if (yeniDurumKodu == 2)
            {
                sql = "UPDATE servis SET randevuOnay =@kod, yetkiliID = @yID, randevuRetSebep = @not WHERE ID =@id";
            }
            else
            {
                sql = "UPDATE servis SET randevuOnay = @kod, yetkiliID = @yID WHERE ID = @id";
            }

            using (baglan)
            {
                try
                {
                    if (baglan.State == ConnectionState.Closed)
                        baglan.Open();

                    SqlCommand cmd = new SqlCommand(sql, baglan);
                    cmd.Parameters.AddWithValue("@kod", yeniDurumKodu);
                    cmd.Parameters.AddWithValue("@yID", AktifOturum.Oturum.girisYapanID);
                    cmd.Parameters.AddWithValue("@id", secilenID);
                    if (yeniDurumKodu == 2)
                        cmd.Parameters.AddWithValue("@not", textBox1.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("İşlem Başarıyla Kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    groupBox1.Visible = false;
                    label2.Visible = false;
                    textBox1.Clear();
                    secilenID = 0;
                    yeniDurumKodu = -1;
                    ListeyiYenile();

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hata {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void onaylaBTN_Click(object sender, EventArgs e)
        {
            yeniDurumKodu = 1;
            MessageBox.Show("Durum 'Kabul Et' Olarak seçildi. Kaydetmek için buton a Tıklayınız.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void servisteBTN_Click(object sender, EventArgs e)
        {
            yeniDurumKodu = 3;
            MessageBox.Show("Durum 'Serviste' Olarak seçildi. Kaydetmek için buton a Tıklayınız.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void hazirBTN_Click(object sender, EventArgs e)
        {
            yeniDurumKodu = 5;
            MessageBox.Show("Durum 'Hazır' Olarak seçildi. Kaydetmek için buton a Tıklayınız.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void parcaBekliyorBTN_Click(object sender, EventArgs e)
        {
            yeniDurumKodu = 4;
            MessageBox.Show("Durum 'Parça Bekliyor' Olarak seçildi. Kaydetmek için buton a Tıklayınız.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void reddetBTN_Click(object sender, EventArgs e)
        {
            yeniDurumKodu = 2;
            MessageBox.Show("Durum 'Reddet' olarak seçildi. Lütfen Açıklamanızı Yazınız.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            textBox1.Focus();
        }
    }
}

