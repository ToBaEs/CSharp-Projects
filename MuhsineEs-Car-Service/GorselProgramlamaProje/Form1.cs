namespace GorselProgramlamaProje
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void uyeGirisBTN_Click(object sender, EventArgs e)
        {
            uyeForm uf = new uyeForm();
            this.Hide();
            uf.ShowDialog();
            this.Close();
        }

        private void yetkiliGirisBTN_Click(object sender, EventArgs e)
        {
            yetkiliForm yf = new yetkiliForm();
            this.Hide();
            yf.ShowDialog();
            this.Close();
        }

        private void uyeKayitBTN_Click(object sender, EventArgs e)
        {
            uyeKayitForm ukf = new uyeKayitForm();
            this.Hide();
            ukf.ShowDialog();
            this.Close();
        }

        private void yetkiliKayitBTN_Click(object sender, EventArgs e)
        {
            yetkiliKayitForm ykf = new yetkiliKayitForm();
            this.Hide();
            ykf.ShowDialog();
            this.Close();
        }
    }
}
