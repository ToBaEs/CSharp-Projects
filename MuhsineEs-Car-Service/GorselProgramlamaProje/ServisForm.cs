using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GorselProgramlamaProje
{
    public partial class ServisForm : Form
    {

        private Button seciliButon;
        public int indexButton;
        private Form aktifForm;

        private List<string> renkListesi = new List<string>()
        {
            //İndex0    İndex1    İndex2    İndex3    İndex4  
            "#96A6B8","#CC9B50","#4682B4","#8b9a46","#0f3062"
        };
        public static Color OtomatikRenkDegisimi(Color color, double dogrulama)
        {
            double kirmizi = color.R;
            double yesil = color.G;
            double mavi = color.B;

            //Eğer Değer 0 dan küçükse koyulaştır.
            if (dogrulama < 0)
            {
                dogrulama = 1 + dogrulama;
                kirmizi *= dogrulama;
                yesil *= dogrulama;
                mavi *= dogrulama;
            }
            //Eğer Değer 0 dan büyükse rengi aç
            else
            {
                kirmizi = (255 - kirmizi) * dogrulama + kirmizi;
                yesil = (255 - yesil) * yesil + yesil;
                mavi = (255 - mavi) * mavi + mavi;
            }

            return Color.FromArgb(color.A, (byte)kirmizi, (byte)yesil, (byte)mavi);

        }
        private void menuEkranFormlari(Form ekran, object btnSender)
        {
            if (aktifForm != null)
            {
                aktifForm.Close();
            }
            AktifButon(btnSender);
            aktifForm = ekran;
            ekran.TopLevel = false;
            ekran.FormBorderStyle = FormBorderStyle.None;
            ekran.Dock = DockStyle.Fill;
            this.ekranPanel.Controls.Add(ekran);
            this.ekranPanel.Tag = ekran;
            ekran.BringToFront();
            ekran.Show();
            topbarNameLBL.Text = ekran.Text;
        }
        public ServisForm()
        {
            InitializeComponent();
        }

        private void AktifButon(object btnSender)
        {
            if (btnSender != null)
            {
                if (seciliButon != (Button)btnSender)
                {
                    DeaktifButon();
                    seciliButon = (Button)btnSender;
                    indexButton = Convert.ToInt32(seciliButon.Tag);
                    string hexRenkleri = renkListesi[indexButton % renkListesi.Count];
                    Color renk = ColorTranslator.FromHtml(hexRenkleri);
                    seciliButon.BackColor = renk;
                    baslikPanel.BackColor = renk;
                    seciliButon.Font = new Font("Century Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
                    panelLogo.BackColor = OtomatikRenkDegisimi(renk, -0.3);
                }
            }
        }
        private void DeaktifButon()
        {
            foreach (Control oncekiHali in panelMenu.Controls)
            {
                if (oncekiHali.GetType() == typeof(Button))
                {
                    oncekiHali.BackColor = Color.FromArgb(51, 51, 76);
                    oncekiHali.Font = new Font("Century Gothic", 12F);
                }
            }
        }

        private void kullaniciBTN_Click(object sender, EventArgs e)
        {
            indexButton = 0;
            menuEkranFormlari(new Ekranlar.KullaniciEkrani(), sender);
        }

        private void servisTalebiBTN_Click(object sender, EventArgs e)
        {
            indexButton = 1;
            menuEkranFormlari(new Ekranlar.ServisTalebiEkrani(), sender);
        }

        private void servisRandevuBTN_Click(object sender, EventArgs e)
        {
            indexButton = 2;
            menuEkranFormlari(new Ekranlar.RandevuEkrani(), sender);
        }
        private void ayarlarBTN_Click(object sender, EventArgs e)
        {
            indexButton = 3;
            menuEkranFormlari(new Ekranlar.AyarlarEkrani(), sender);
        }

        private void yapilacaklarBTN_Click(object sender, EventArgs e)
        {
            indexButton = 4;
            menuEkranFormlari(new Ekranlar.ServisOnayEkrani(), sender);
        }

        private void ServisForm_Load(object sender, EventArgs e)
        {
            bool yetkiliMi = AktifOturum.Oturum.Rol == "Yetkili";
            if (yetkiliMi)
            {
                yapilacaklarBTN.Visible = true;
                servisTalebiBTN.Visible = false;
            }               
            else
            {
                yapilacaklarBTN.Visible = false;
                servisTalebiBTN.Visible = true;
            }
            
        }
    }
}
