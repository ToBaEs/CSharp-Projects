namespace GorselProgramlamaProje.Ekranlar
{
    partial class ServisTalebiEkrani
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
            pictureBox1 = new PictureBox();
            servisTalepNedeniTXT = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label3 = new Label();
            talepGonderBTN = new Button();
            randevuSaatiMTXT = new MaskedTextBox();
            randevuTarihMTXT = new MaskedTextBox();
            label1 = new Label();
            yetkiliSecimiCBOX = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top;
            pictureBox1.Image = Properties.Resources.mechanic__1_;
            pictureBox1.Location = new Point(317, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(144, 124);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // servisTalepNedeniTXT
            // 
            servisTalepNedeniTXT.Anchor = AnchorStyles.Top;
            servisTalepNedeniTXT.BackColor = Color.White;
            servisTalepNedeniTXT.BorderStyle = BorderStyle.FixedSingle;
            servisTalepNedeniTXT.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            servisTalepNedeniTXT.ForeColor = SystemColors.ActiveCaption;
            servisTalepNedeniTXT.Location = new Point(524, 172);
            servisTalepNedeniTXT.Multiline = true;
            servisTalepNedeniTXT.Name = "servisTalepNedeniTXT";
            servisTalepNedeniTXT.Size = new Size(274, 131);
            servisTalepNedeniTXT.TabIndex = 4;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top;
            label5.Font = new Font("Century Gothic", 12F);
            label5.Location = new Point(355, 175);
            label5.Name = "label5";
            label5.Size = new Size(163, 128);
            label5.TabIndex = 9;
            label5.Text = "Servis Talep Nedeni ve Nedeni:";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 12F);
            label6.Location = new Point(16, 173);
            label6.Name = "label6";
            label6.Size = new Size(130, 21);
            label6.TabIndex = 11;
            label6.Text = "Randevu Tarihi:";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 12F);
            label3.Location = new Point(16, 229);
            label3.Name = "label3";
            label3.Size = new Size(130, 21);
            label3.TabIndex = 13;
            label3.Text = "Randevu Saati:";
            // 
            // talepGonderBTN
            // 
            talepGonderBTN.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            talepGonderBTN.BackColor = Color.PaleGreen;
            talepGonderBTN.Cursor = Cursors.Hand;
            talepGonderBTN.FlatStyle = FlatStyle.Flat;
            talepGonderBTN.Font = new Font("Century Gothic", 12F);
            talepGonderBTN.Location = new Point(258, 366);
            talepGonderBTN.Name = "talepGonderBTN";
            talepGonderBTN.Size = new Size(260, 30);
            talepGonderBTN.TabIndex = 15;
            talepGonderBTN.Text = "Talebi Gönder";
            talepGonderBTN.UseVisualStyleBackColor = false;
            talepGonderBTN.Click += talepGonderBTN_Click;
            // 
            // randevuSaatiMTXT
            // 
            randevuSaatiMTXT.Anchor = AnchorStyles.Top;
            randevuSaatiMTXT.BorderStyle = BorderStyle.FixedSingle;
            randevuSaatiMTXT.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            randevuSaatiMTXT.Location = new Point(152, 230);
            randevuSaatiMTXT.Mask = "00:00";
            randevuSaatiMTXT.Name = "randevuSaatiMTXT";
            randevuSaatiMTXT.Size = new Size(59, 23);
            randevuSaatiMTXT.TabIndex = 17;
            randevuSaatiMTXT.TextAlign = HorizontalAlignment.Center;
            randevuSaatiMTXT.ValidatingType = typeof(DateTime);
            // 
            // randevuTarihMTXT
            // 
            randevuTarihMTXT.Anchor = AnchorStyles.Top;
            randevuTarihMTXT.BorderStyle = BorderStyle.FixedSingle;
            randevuTarihMTXT.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            randevuTarihMTXT.Location = new Point(152, 175);
            randevuTarihMTXT.Mask = "00/00/0000";
            randevuTarihMTXT.Name = "randevuTarihMTXT";
            randevuTarihMTXT.Size = new Size(90, 23);
            randevuTarihMTXT.TabIndex = 18;
            randevuTarihMTXT.TextAlign = HorizontalAlignment.Center;
            randevuTarihMTXT.ValidatingType = typeof(DateTime);
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 12F);
            label1.Location = new Point(32, 277);
            label1.Name = "label1";
            label1.Size = new Size(114, 21);
            label1.TabIndex = 19;
            label1.Text = "Yetkili Seçiniz:";
            // 
            // yetkiliSecimiCBOX
            // 
            yetkiliSecimiCBOX.Anchor = AnchorStyles.Top;
            yetkiliSecimiCBOX.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            yetkiliSecimiCBOX.FormattingEnabled = true;
            yetkiliSecimiCBOX.Location = new Point(152, 279);
            yetkiliSecimiCBOX.Name = "yetkiliSecimiCBOX";
            yetkiliSecimiCBOX.Size = new Size(197, 24);
            yetkiliSecimiCBOX.TabIndex = 20;
            // 
            // ServisTalebiEkrani
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaShell;
            ClientSize = new Size(800, 450);
            Controls.Add(yetkiliSecimiCBOX);
            Controls.Add(label1);
            Controls.Add(randevuTarihMTXT);
            Controls.Add(randevuSaatiMTXT);
            Controls.Add(talepGonderBTN);
            Controls.Add(label3);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(servisTalepNedeniTXT);
            Controls.Add(pictureBox1);
            Name = "ServisTalebiEkrani";
            Text = "Servis Talep Ekranı";
            Load += ServisTalebiEkrani_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private TextBox servisTalepNedeniTXT;
        private Label label5;
        private Label label6;
        private Label label3;
        private Button talepGonderBTN;
        private MaskedTextBox randevuSaatiMTXT;
        private MaskedTextBox randevuTarihMTXT;
        private Label label1;
        private ComboBox yetkiliSecimiCBOX;
    }
}