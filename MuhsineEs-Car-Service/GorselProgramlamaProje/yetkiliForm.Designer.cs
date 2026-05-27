namespace GorselProgramlamaProje
{
    partial class yetkiliForm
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
            label5 = new Label();
            label6 = new Label();
            linkLabel2 = new LinkLabel();
            label4 = new Label();
            label3 = new Label();
            linkLabel1 = new LinkLabel();
            yetkiliGirisBTN = new Button();
            label2 = new Label();
            label1 = new Label();
            maskedTextBox1 = new MaskedTextBox();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Century Gothic", 9F);
            label5.Location = new Point(8, 268);
            label5.Name = "label5";
            label5.Size = new Size(208, 17);
            label5.TabIndex = 22;
            label5.Text = "Hesabınız Yok mu? Oluşturmak için";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Century Gothic", 9F);
            label6.Location = new Point(262, 268);
            label6.Name = "label6";
            label6.Size = new Size(60, 17);
            label6.TabIndex = 21;
            label6.Text = "tıklayınız.";
            // 
            // linkLabel2
            // 
            linkLabel2.ActiveLinkColor = Color.DarkRed;
            linkLabel2.AutoSize = true;
            linkLabel2.BackColor = Color.Transparent;
            linkLabel2.Font = new Font("Century Gothic", 9F);
            linkLabel2.LinkColor = Color.RoyalBlue;
            linkLabel2.Location = new Point(215, 268);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(48, 17);
            linkLabel2.TabIndex = 20;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "Buraya";
            linkLabel2.LinkClicked += linkLabel2_LinkClicked;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Century Gothic", 9F);
            label4.Location = new Point(35, 164);
            label4.Name = "label4";
            label4.Size = new Size(134, 17);
            label4.TabIndex = 19;
            label4.Text = "Şifrenizi sıfırlamak için";
            label4.Visible = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Century Gothic", 9F);
            label3.Location = new Point(215, 164);
            label3.Name = "label3";
            label3.Size = new Size(60, 17);
            label3.TabIndex = 18;
            label3.Text = "tıklayınız.";
            label3.Visible = false;
            // 
            // linkLabel1
            // 
            linkLabel1.ActiveLinkColor = Color.DarkRed;
            linkLabel1.AutoSize = true;
            linkLabel1.BackColor = Color.Transparent;
            linkLabel1.Font = new Font("Century Gothic", 9F);
            linkLabel1.LinkColor = Color.RoyalBlue;
            linkLabel1.Location = new Point(168, 164);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(48, 17);
            linkLabel1.TabIndex = 17;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Buraya";
            linkLabel1.Visible = false;
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // yetkiliGirisBTN
            // 
            yetkiliGirisBTN.BackColor = SystemColors.ActiveCaption;
            yetkiliGirisBTN.FlatStyle = FlatStyle.Flat;
            yetkiliGirisBTN.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            yetkiliGirisBTN.Location = new Point(46, 288);
            yetkiliGirisBTN.Name = "yetkiliGirisBTN";
            yetkiliGirisBTN.Size = new Size(221, 30);
            yetkiliGirisBTN.TabIndex = 16;
            yetkiliGirisBTN.Text = "Giriş Yap";
            yetkiliGirisBTN.UseVisualStyleBackColor = false;
            yetkiliGirisBTN.Click += yetkiliGirisBTN_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Century Gothic", 12F);
            label2.Location = new Point(99, 129);
            label2.Name = "label2";
            label2.Size = new Size(45, 21);
            label2.TabIndex = 15;
            label2.Text = "Şifre:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Century Gothic", 12F);
            label1.Location = new Point(37, 72);
            label1.Name = "label1";
            label1.Size = new Size(107, 21);
            label1.TabIndex = 14;
            label1.Text = "Kullanıcı Adı:";
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.BorderStyle = BorderStyle.FixedSingle;
            maskedTextBox1.Font = new Font("Century Gothic", 10F);
            maskedTextBox1.Location = new Point(149, 129);
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(100, 24);
            maskedTextBox1.TabIndex = 13;
            maskedTextBox1.ValidatingType = typeof(int);
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Century Gothic", 10F);
            textBox1.Location = new Point(149, 72);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 24);
            textBox1.TabIndex = 12;
            // 
            // yetkiliForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaShell;
            ClientSize = new Size(334, 391);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(linkLabel2);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(linkLabel1);
            Controls.Add(yetkiliGirisBTN);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(maskedTextBox1);
            Controls.Add(textBox1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "yetkiliForm";
            Text = "Yetkili Giriş Formu";
            Load += yetkiliForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private Label label6;
        private LinkLabel linkLabel2;
        private Label label4;
        private Label label3;
        private LinkLabel linkLabel1;
        private Button yetkiliGirisBTN;
        private Label label2;
        private Label label1;
        private MaskedTextBox maskedTextBox1;
        private TextBox textBox1;
    }
}