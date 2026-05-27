namespace GorselProgramlamaProje
{
    partial class uyeForm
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
            textBox1 = new TextBox();
            maskedTextBox1 = new MaskedTextBox();
            label1 = new Label();
            label2 = new Label();
            uyeGirisBTN = new Button();
            linkLabel1 = new LinkLabel();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            linkLabel2 = new LinkLabel();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Century Gothic", 10F);
            textBox1.Location = new Point(149, 72);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 24);
            textBox1.TabIndex = 0;
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Anchor = AnchorStyles.Top;
            maskedTextBox1.BorderStyle = BorderStyle.FixedSingle;
            maskedTextBox1.Font = new Font("Century Gothic", 10F);
            maskedTextBox1.Location = new Point(149, 129);
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(100, 24);
            maskedTextBox1.TabIndex = 1;
            maskedTextBox1.ValidatingType = typeof(int);
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Century Gothic", 12F);
            label1.Location = new Point(37, 72);
            label1.Name = "label1";
            label1.Size = new Size(107, 21);
            label1.TabIndex = 2;
            label1.Text = "Kullanıcı Adı:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Century Gothic", 12F);
            label2.Location = new Point(99, 129);
            label2.Name = "label2";
            label2.Size = new Size(45, 21);
            label2.TabIndex = 3;
            label2.Text = "Şifre:";
            // 
            // uyeGirisBTN
            // 
            uyeGirisBTN.Anchor = AnchorStyles.Bottom;
            uyeGirisBTN.BackColor = Color.YellowGreen;
            uyeGirisBTN.FlatStyle = FlatStyle.Flat;
            uyeGirisBTN.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            uyeGirisBTN.Location = new Point(46, 288);
            uyeGirisBTN.Name = "uyeGirisBTN";
            uyeGirisBTN.Size = new Size(221, 30);
            uyeGirisBTN.TabIndex = 4;
            uyeGirisBTN.Text = "Giriş Yap";
            uyeGirisBTN.UseVisualStyleBackColor = false;
            uyeGirisBTN.Click += uyeGirisBTN_Click;
            // 
            // linkLabel1
            // 
            linkLabel1.ActiveLinkColor = Color.DarkRed;
            linkLabel1.Anchor = AnchorStyles.Top;
            linkLabel1.AutoSize = true;
            linkLabel1.BackColor = Color.Transparent;
            linkLabel1.Font = new Font("Century Gothic", 9F);
            linkLabel1.LinkColor = Color.RoyalBlue;
            linkLabel1.Location = new Point(168, 164);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(48, 17);
            linkLabel1.TabIndex = 6;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Buraya";
            linkLabel1.Visible = false;
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top;
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Century Gothic", 9F);
            label3.Location = new Point(215, 164);
            label3.Name = "label3";
            label3.Size = new Size(60, 17);
            label3.TabIndex = 7;
            label3.Text = "tıklayınız.";
            label3.Visible = false;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top;
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Century Gothic", 9F);
            label4.Location = new Point(35, 164);
            label4.Name = "label4";
            label4.Size = new Size(134, 17);
            label4.TabIndex = 8;
            label4.Text = "Şifrenizi sıfırlamak için";
            label4.Visible = false;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Bottom;
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Century Gothic", 9F);
            label5.Location = new Point(8, 268);
            label5.Name = "label5";
            label5.Size = new Size(208, 17);
            label5.TabIndex = 11;
            label5.Text = "Hesabınız Yok mu? Oluşturmak için";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Bottom;
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Century Gothic", 9F);
            label6.Location = new Point(262, 268);
            label6.Name = "label6";
            label6.Size = new Size(60, 17);
            label6.TabIndex = 10;
            label6.Text = "tıklayınız.";
            // 
            // linkLabel2
            // 
            linkLabel2.ActiveLinkColor = Color.DarkRed;
            linkLabel2.Anchor = AnchorStyles.Bottom;
            linkLabel2.AutoSize = true;
            linkLabel2.BackColor = Color.Transparent;
            linkLabel2.Font = new Font("Century Gothic", 9F);
            linkLabel2.LinkColor = Color.RoyalBlue;
            linkLabel2.Location = new Point(215, 268);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(48, 17);
            linkLabel2.TabIndex = 9;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "Buraya";
            linkLabel2.LinkClicked += linkLabel2_LinkClicked;
            // 
            // uyeForm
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
            Controls.Add(uyeGirisBTN);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(maskedTextBox1);
            Controls.Add(textBox1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "uyeForm";
            Text = "Üye Giriş Ekranı";
            Load += uyeForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private MaskedTextBox maskedTextBox1;
        private Label label1;
        private Label label2;
        private Button uyeGirisBTN;
        private LinkLabel linkLabel1;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private LinkLabel linkLabel2;
    }
}