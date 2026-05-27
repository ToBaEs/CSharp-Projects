namespace GorselProgramlamaProje
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            uyeGirisBTN = new Button();
            yetkiliGirisBTN = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            yetkiliKayitBTN = new Button();
            uyeKayitBTN = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // uyeGirisBTN
            // 
            uyeGirisBTN.BackColor = Color.FromArgb(173, 181, 189);
            uyeGirisBTN.Cursor = Cursors.Hand;
            uyeGirisBTN.FlatStyle = FlatStyle.Flat;
            uyeGirisBTN.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            uyeGirisBTN.ForeColor = Color.White;
            uyeGirisBTN.Location = new Point(316, 372);
            uyeGirisBTN.Name = "uyeGirisBTN";
            uyeGirisBTN.Size = new Size(141, 50);
            uyeGirisBTN.TabIndex = 0;
            uyeGirisBTN.Text = "Üye Giriş";
            uyeGirisBTN.UseVisualStyleBackColor = false;
            uyeGirisBTN.Click += uyeGirisBTN_Click;
            // 
            // yetkiliGirisBTN
            // 
            yetkiliGirisBTN.Anchor = AnchorStyles.Top;
            yetkiliGirisBTN.BackColor = Color.FromArgb(173, 181, 189);
            yetkiliGirisBTN.Cursor = Cursors.Hand;
            yetkiliGirisBTN.FlatStyle = FlatStyle.Flat;
            yetkiliGirisBTN.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            yetkiliGirisBTN.ForeColor = Color.White;
            yetkiliGirisBTN.Location = new Point(684, 372);
            yetkiliGirisBTN.Name = "yetkiliGirisBTN";
            yetkiliGirisBTN.Size = new Size(141, 50);
            yetkiliGirisBTN.TabIndex = 1;
            yetkiliGirisBTN.Text = "Yetkili Giriş";
            yetkiliGirisBTN.UseVisualStyleBackColor = false;
            yetkiliGirisBTN.Click += yetkiliGirisBTN_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Century Gothic", 26.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label1.ForeColor = SystemColors.WindowText;
            label1.Location = new Point(12, 316);
            label1.Name = "label1";
            label1.Size = new Size(1121, 54);
            label1.TabIndex = 2;
            label1.Text = "MuhsineEs Servis'e Hoşgeldiniz";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1121, 301);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // yetkiliKayitBTN
            // 
            yetkiliKayitBTN.Anchor = AnchorStyles.Top;
            yetkiliKayitBTN.BackColor = Color.FromArgb(108, 117, 125);
            yetkiliKayitBTN.Cursor = Cursors.Hand;
            yetkiliKayitBTN.FlatStyle = FlatStyle.Flat;
            yetkiliKayitBTN.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            yetkiliKayitBTN.ForeColor = Color.White;
            yetkiliKayitBTN.Location = new Point(684, 522);
            yetkiliKayitBTN.Name = "yetkiliKayitBTN";
            yetkiliKayitBTN.Size = new Size(141, 50);
            yetkiliKayitBTN.TabIndex = 5;
            yetkiliKayitBTN.Text = "Yetkili Kayıt";
            yetkiliKayitBTN.UseVisualStyleBackColor = false;
            yetkiliKayitBTN.Click += yetkiliKayitBTN_Click;
            // 
            // uyeKayitBTN
            // 
            uyeKayitBTN.BackColor = Color.FromArgb(108, 117, 125);
            uyeKayitBTN.Cursor = Cursors.Hand;
            uyeKayitBTN.FlatStyle = FlatStyle.Flat;
            uyeKayitBTN.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            uyeKayitBTN.ForeColor = Color.White;
            uyeKayitBTN.Location = new Point(316, 522);
            uyeKayitBTN.Name = "uyeKayitBTN";
            uyeKayitBTN.Size = new Size(141, 50);
            uyeKayitBTN.TabIndex = 4;
            uyeKayitBTN.Text = "Üye Kayıt";
            uyeKayitBTN.UseVisualStyleBackColor = false;
            uyeKayitBTN.Click += uyeKayitBTN_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaShell;
            ClientSize = new Size(1145, 603);
            Controls.Add(yetkiliKayitBTN);
            Controls.Add(uyeKayitBTN);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(yetkiliGirisBTN);
            Controls.Add(uyeGirisBTN);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "Form1";
            Text = "MuhsineEs Servis Giriş Ekranı";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button uyeGirisBTN;
        private Button yetkiliGirisBTN;
        private Label label1;
        private PictureBox pictureBox1;
        private Button yetkiliKayitBTN;
        private Button uyeKayitBTN;
    }
}
