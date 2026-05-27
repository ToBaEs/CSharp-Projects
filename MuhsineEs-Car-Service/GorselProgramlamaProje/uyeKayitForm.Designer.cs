namespace GorselProgramlamaProje
{
    partial class uyeKayitForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tcKimlikMTXT = new MaskedTextBox();
            sifreMTXT = new MaskedTextBox();
            sifreYenidenTXT = new MaskedTextBox();
            isimTXT = new TextBox();
            soyisimTXT = new TextBox();
            mailTXT = new TextBox();
            kullaniciIsmiTXT = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            kayitOlBTN = new Button();
            pictureBox1 = new PictureBox();
            aracUreticisiCBOX = new ComboBox();
            label8 = new Label();
            label9 = new Label();
            plakaTXT = new TextBox();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            aracModelCBOX = new ComboBox();
            sifreLB = new Label();
            label13 = new Label();
            label14 = new Label();
            linkLabel2 = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // tcKimlikMTXT
            // 
            tcKimlikMTXT.Anchor = AnchorStyles.Top;
            tcKimlikMTXT.BorderStyle = BorderStyle.FixedSingle;
            tcKimlikMTXT.Font = new Font("Century Gothic", 9F);
            tcKimlikMTXT.Location = new Point(119, 331);
            tcKimlikMTXT.Name = "tcKimlikMTXT";
            tcKimlikMTXT.Size = new Size(174, 22);
            tcKimlikMTXT.TabIndex = 0;
            tcKimlikMTXT.MaskInputRejected += tcKimlikMTXT_MaskInputRejected;
            // 
            // sifreMTXT
            // 
            sifreMTXT.Anchor = AnchorStyles.Top;
            sifreMTXT.BorderStyle = BorderStyle.FixedSingle;
            sifreMTXT.Font = new Font("Century Gothic", 9F);
            sifreMTXT.Location = new Point(839, 302);
            sifreMTXT.Name = "sifreMTXT";
            sifreMTXT.Size = new Size(100, 22);
            sifreMTXT.TabIndex = 1;
            sifreMTXT.MaskInputRejected += sifreMTXT_MaskInputRejected;
            // 
            // sifreYenidenTXT
            // 
            sifreYenidenTXT.Anchor = AnchorStyles.Top;
            sifreYenidenTXT.BorderStyle = BorderStyle.FixedSingle;
            sifreYenidenTXT.Font = new Font("Century Gothic", 9F);
            sifreYenidenTXT.Location = new Point(839, 331);
            sifreYenidenTXT.Name = "sifreYenidenTXT";
            sifreYenidenTXT.Size = new Size(100, 22);
            sifreYenidenTXT.TabIndex = 2;
            sifreYenidenTXT.MaskInputRejected += sifreYenidenTXT_MaskInputRejected;
            // 
            // isimTXT
            // 
            isimTXT.Anchor = AnchorStyles.Top;
            isimTXT.BorderStyle = BorderStyle.FixedSingle;
            isimTXT.Font = new Font("Century Gothic", 9F);
            isimTXT.Location = new Point(119, 265);
            isimTXT.Name = "isimTXT";
            isimTXT.Size = new Size(174, 22);
            isimTXT.TabIndex = 3;
            // 
            // soyisimTXT
            // 
            soyisimTXT.Anchor = AnchorStyles.Top;
            soyisimTXT.BorderStyle = BorderStyle.FixedSingle;
            soyisimTXT.Font = new Font("Century Gothic", 9F);
            soyisimTXT.Location = new Point(119, 297);
            soyisimTXT.Name = "soyisimTXT";
            soyisimTXT.Size = new Size(174, 22);
            soyisimTXT.TabIndex = 4;
            // 
            // mailTXT
            // 
            mailTXT.Anchor = AnchorStyles.Top;
            mailTXT.BorderStyle = BorderStyle.FixedSingle;
            mailTXT.Font = new Font("Century Gothic", 9F);
            mailTXT.Location = new Point(119, 364);
            mailTXT.Name = "mailTXT";
            mailTXT.Size = new Size(174, 22);
            mailTXT.TabIndex = 5;
            // 
            // kullaniciIsmiTXT
            // 
            kullaniciIsmiTXT.Anchor = AnchorStyles.Top;
            kullaniciIsmiTXT.BorderStyle = BorderStyle.FixedSingle;
            kullaniciIsmiTXT.Font = new Font("Century Gothic", 9F);
            kullaniciIsmiTXT.Location = new Point(839, 270);
            kullaniciIsmiTXT.Name = "kullaniciIsmiTXT";
            kullaniciIsmiTXT.Size = new Size(100, 22);
            kullaniciIsmiTXT.TabIndex = 6;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            label1.Location = new Point(67, 270);
            label1.Name = "label1";
            label1.Size = new Size(40, 17);
            label1.TabIndex = 8;
            label1.Text = "İsim:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            label2.Location = new Point(48, 304);
            label2.Name = "label2";
            label2.Size = new Size(63, 17);
            label2.TabIndex = 9;
            label2.Text = "Soyisim:";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            label3.Location = new Point(12, 334);
            label3.Name = "label3";
            label3.Size = new Size(107, 17);
            label3.TabIndex = 10;
            label3.Text = "T.C. Kimlik No:";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            label4.Location = new Point(53, 366);
            label4.Name = "label4";
            label4.Size = new Size(60, 17);
            label4.TabIndex = 11;
            label4.Text = "E posta:";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top;
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            label5.Location = new Point(732, 273);
            label5.Name = "label5";
            label5.Size = new Size(101, 17);
            label5.TabIndex = 12;
            label5.Text = "Kullanıcı İsmi:";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            label6.Location = new Point(793, 304);
            label6.Name = "label6";
            label6.Size = new Size(40, 17);
            label6.TabIndex = 13;
            label6.Text = "Şifre:";
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top;
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            label7.Location = new Point(734, 334);
            label7.Name = "label7";
            label7.Size = new Size(99, 17);
            label7.TabIndex = 14;
            label7.Text = "Şifre Yeniden:";
            // 
            // kayitOlBTN
            // 
            kayitOlBTN.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            kayitOlBTN.BackColor = Color.Green;
            kayitOlBTN.Cursor = Cursors.Hand;
            kayitOlBTN.FlatStyle = FlatStyle.Flat;
            kayitOlBTN.Font = new Font("Century Gothic", 16F, FontStyle.Bold);
            kayitOlBTN.ForeColor = SystemColors.Control;
            kayitOlBTN.Location = new Point(12, 549);
            kayitOlBTN.Name = "kayitOlBTN";
            kayitOlBTN.Size = new Size(1060, 50);
            kayitOlBTN.TabIndex = 15;
            kayitOlBTN.Text = "Kayıt Ol";
            kayitOlBTN.UseVisualStyleBackColor = false;
            kayitOlBTN.Click += kayitOlBTN_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top;
            pictureBox1.Image = Properties.Resources.muhsineEsServis;
            pictureBox1.Location = new Point(12, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1060, 219);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // aracUreticisiCBOX
            // 
            aracUreticisiCBOX.Anchor = AnchorStyles.Top;
            aracUreticisiCBOX.BackColor = SystemColors.Window;
            aracUreticisiCBOX.FlatStyle = FlatStyle.Flat;
            aracUreticisiCBOX.Font = new Font("Century Gothic", 9F);
            aracUreticisiCBOX.ForeColor = SystemColors.WindowText;
            aracUreticisiCBOX.FormattingEnabled = true;
            aracUreticisiCBOX.Location = new Point(119, 458);
            aracUreticisiCBOX.Name = "aracUreticisiCBOX";
            aracUreticisiCBOX.Size = new Size(226, 25);
            aracUreticisiCBOX.TabIndex = 17;
            aracUreticisiCBOX.SelectedIndexChanged += aracUreticisiCBOX_SelectedIndexChanged;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top;
            label8.Font = new Font("Century Gothic", 16F, FontStyle.Bold);
            label8.Location = new Point(12, 406);
            label8.Name = "label8";
            label8.Size = new Size(1051, 36);
            label8.TabIndex = 18;
            label8.Text = " - - - - - - - - - - - - - - - - - Araç Bilgileri - - - - - - - - - - - - - - - - - ";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top;
            label9.Font = new Font("Century Gothic", 16F, FontStyle.Bold);
            label9.Location = new Point(12, 224);
            label9.Name = "label9";
            label9.Size = new Size(1060, 36);
            label9.TabIndex = 19;
            label9.Text = " - - - - - - - - - - - - - - - - Kullanıcı Bilgileri - - - - - - - - - - - - - - - -";
            label9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // plakaTXT
            // 
            plakaTXT.Anchor = AnchorStyles.Top;
            plakaTXT.BorderStyle = BorderStyle.FixedSingle;
            plakaTXT.Font = new Font("Century Gothic", 9F);
            plakaTXT.Location = new Point(839, 457);
            plakaTXT.Name = "plakaTXT";
            plakaTXT.Size = new Size(100, 22);
            plakaTXT.TabIndex = 20;
            plakaTXT.TextChanged += textBox1_TextChanged;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top;
            label10.AutoSize = true;
            label10.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            label10.Location = new Point(783, 460);
            label10.Name = "label10";
            label10.Size = new Size(50, 17);
            label10.TabIndex = 21;
            label10.Text = "Plaka:";
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Top;
            label11.AutoSize = true;
            label11.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            label11.Location = new Point(12, 462);
            label11.Name = "label11";
            label11.Size = new Size(101, 17);
            label11.TabIndex = 22;
            label11.Text = "Araç Üreticisi:";
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.Top;
            label12.AutoSize = true;
            label12.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            label12.Location = new Point(389, 462);
            label12.Name = "label12";
            label12.Size = new Size(96, 17);
            label12.TabIndex = 24;
            label12.Text = "Araç Modeli:";
            // 
            // aracModelCBOX
            // 
            aracModelCBOX.Anchor = AnchorStyles.Top;
            aracModelCBOX.BackColor = SystemColors.Window;
            aracModelCBOX.FlatStyle = FlatStyle.Flat;
            aracModelCBOX.Font = new Font("Century Gothic", 9F);
            aracModelCBOX.ForeColor = SystemColors.WindowText;
            aracModelCBOX.FormattingEnabled = true;
            aracModelCBOX.Location = new Point(491, 458);
            aracModelCBOX.Name = "aracModelCBOX";
            aracModelCBOX.Size = new Size(226, 25);
            aracModelCBOX.TabIndex = 23;
            // 
            // sifreLB
            // 
            sifreLB.Anchor = AnchorStyles.Top;
            sifreLB.AutoSize = true;
            sifreLB.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            sifreLB.Location = new Point(839, 357);
            sifreLB.Name = "sifreLB";
            sifreLB.Size = new Size(20, 17);
            sifreLB.TabIndex = 25;
            sifreLB.Text = "...";
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.Bottom;
            label13.AutoSize = true;
            label13.BackColor = Color.Transparent;
            label13.Font = new Font("Century Gothic", 12F);
            label13.Location = new Point(327, 525);
            label13.Name = "label13";
            label13.Size = new Size(276, 21);
            label13.TabIndex = 28;
            label13.Text = "Hesabınız var mı? Giriş yapmak için";
            // 
            // label14
            // 
            label14.Anchor = AnchorStyles.Bottom;
            label14.AutoSize = true;
            label14.BackColor = Color.Transparent;
            label14.Font = new Font("Century Gothic", 12F);
            label14.Location = new Point(661, 525);
            label14.Name = "label14";
            label14.Size = new Size(77, 21);
            label14.TabIndex = 27;
            label14.Text = "tıklayınız.";
            // 
            // linkLabel2
            // 
            linkLabel2.ActiveLinkColor = Color.DarkRed;
            linkLabel2.Anchor = AnchorStyles.Bottom;
            linkLabel2.AutoSize = true;
            linkLabel2.BackColor = Color.Transparent;
            linkLabel2.Cursor = Cursors.Hand;
            linkLabel2.Font = new Font("Century Gothic", 12F);
            linkLabel2.LinkColor = Color.RoyalBlue;
            linkLabel2.Location = new Point(600, 525);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(64, 21);
            linkLabel2.TabIndex = 26;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "Buraya";
            linkLabel2.LinkClicked += linkLabel2_LinkClicked;
            // 
            // uyeKayitForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaShell;
            ClientSize = new Size(1084, 611);
            Controls.Add(label13);
            Controls.Add(label14);
            Controls.Add(linkLabel2);
            Controls.Add(sifreLB);
            Controls.Add(label12);
            Controls.Add(aracModelCBOX);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(plakaTXT);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(aracUreticisiCBOX);
            Controls.Add(pictureBox1);
            Controls.Add(kayitOlBTN);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(kullaniciIsmiTXT);
            Controls.Add(mailTXT);
            Controls.Add(soyisimTXT);
            Controls.Add(isimTXT);
            Controls.Add(sifreYenidenTXT);
            Controls.Add(sifreMTXT);
            Controls.Add(tcKimlikMTXT);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "uyeKayitForm";
            Text = "uyeKayitForm";
            Load += uyeKayitForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MaskedTextBox tcKimlikMTXT;
        private MaskedTextBox sifreMTXT;
        private MaskedTextBox sifreYenidenTXT;
        private TextBox isimTXT;
        private TextBox soyisimTXT;
        private TextBox mailTXT;
        private TextBox kullaniciIsmiTXT;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button kayitOlBTN;
        private PictureBox pictureBox1;
        private ComboBox aracUreticisiCBOX;
        private Label label8;
        private Label label9;
        private TextBox plakaTXT;
        private Label label10;
        private Label label11;
        private Label label12;
        private ComboBox aracModelCBOX;
        private Label sifreLB;
        private Label label13;
        private Label label14;
        private LinkLabel linkLabel2;
    }
}