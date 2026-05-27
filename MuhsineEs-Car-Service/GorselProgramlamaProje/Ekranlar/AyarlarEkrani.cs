using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace GorselProgramlamaProje.Ekranlar
{
    public partial class AyarlarEkrani : Form
    {
        public AyarlarEkrani()
        {
            InitializeComponent();
        }

        private void AyarlarEkrani_Load(object sender, EventArgs e)
        {
            string version = Application.ProductVersion;
            surumLBL.Text = $"Sürüm: v{version}";
            baslikLBL.Text = $"MuhsineEs Oto Bakım ve Onarım Servisi v{version.Split('.')[0]}";
            githubLBL.Text = "Github";
        }

        private void githubLBL_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            githubLBL.LinkVisited = true;

            Process.Start(new ProcessStartInfo
            {
                FileName = "https://github.com/ToBaEs",
                UseShellExecute = true
            });
            
        }
    }
}
