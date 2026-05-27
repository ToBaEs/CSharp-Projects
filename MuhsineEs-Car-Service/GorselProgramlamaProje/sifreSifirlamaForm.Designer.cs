namespace GorselProgramlamaProje
{
    partial class sifreSifirlamaForm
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
            sifreDegistirBTN = new Button();
            label2 = new Label();
            label1 = new Label();
            maskedTextBox1 = new MaskedTextBox();
            label5 = new Label();
            maskedTextBox2 = new MaskedTextBox();
            textBox1 = new TextBox();
            uyeRBTN = new RadioButton();
            yetkiliRBTN = new RadioButton();
            SuspendLayout();
            // 
            // sifreDegistirBTN
            // 
            sifreDegistirBTN.BackColor = Color.FromArgb(0, 64, 0);
            sifreDegistirBTN.FlatStyle = FlatStyle.Flat;
            sifreDegistirBTN.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            sifreDegistirBTN.ForeColor = SystemColors.ButtonHighlight;
            sifreDegistirBTN.Location = new Point(16, 250);
            sifreDegistirBTN.Name = "sifreDegistirBTN";
            sifreDegistirBTN.Size = new Size(296, 31);
            sifreDegistirBTN.TabIndex = 13;
            sifreDegistirBTN.Text = "Şifreyi Güncelle";
            sifreDegistirBTN.UseVisualStyleBackColor = false;
            sifreDegistirBTN.Click += sifreDegistirBTN_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 12F);
            label2.Location = new Point(16, 161);
            label2.Name = "label2";
            label2.Size = new Size(200, 21);
            label2.TabIndex = 12;
            label2.Text = "Şifrenizi Tekrardan Giriniz:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 12F);
            label1.Location = new Point(88, 63);
            label1.Name = "label1";
            label1.Size = new Size(114, 21);
            label1.TabIndex = 11;
            label1.Text = "T.C. Kimlik No:";
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.BorderStyle = BorderStyle.FixedSingle;
            maskedTextBox1.Font = new Font("Century Gothic", 10F);
            maskedTextBox1.Location = new Point(212, 113);
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(100, 24);
            maskedTextBox1.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 12F);
            label5.Location = new Point(79, 111);
            label5.Name = "label5";
            label5.Size = new Size(132, 21);
            label5.TabIndex = 18;
            label5.Text = "Yeni Şifre Giriniz:";
            // 
            // maskedTextBox2
            // 
            maskedTextBox2.BorderStyle = BorderStyle.FixedSingle;
            maskedTextBox2.Font = new Font("Century Gothic", 10F);
            maskedTextBox2.Location = new Point(212, 161);
            maskedTextBox2.Name = "maskedTextBox2";
            maskedTextBox2.Size = new Size(100, 24);
            maskedTextBox2.TabIndex = 17;
            maskedTextBox2.ValidatingType = typeof(int);
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Century Gothic", 10F);
            textBox1.Location = new Point(212, 61);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 24);
            textBox1.TabIndex = 19;
            // 
            // uyeRBTN
            // 
            uyeRBTN.AutoSize = true;
            uyeRBTN.Font = new Font("Century Gothic", 10F);
            uyeRBTN.Location = new Point(112, 225);
            uyeRBTN.Name = "uyeRBTN";
            uyeRBTN.Size = new Size(53, 23);
            uyeRBTN.TabIndex = 20;
            uyeRBTN.TabStop = true;
            uyeRBTN.Text = "Üye";
            uyeRBTN.UseVisualStyleBackColor = true;
            uyeRBTN.CheckedChanged += uyeRBTN_CheckedChanged;
            // 
            // yetkiliRBTN
            // 
            yetkiliRBTN.AutoSize = true;
            yetkiliRBTN.Font = new Font("Century Gothic", 10F);
            yetkiliRBTN.Location = new Point(163, 225);
            yetkiliRBTN.Name = "yetkiliRBTN";
            yetkiliRBTN.Size = new Size(64, 23);
            yetkiliRBTN.TabIndex = 21;
            yetkiliRBTN.TabStop = true;
            yetkiliRBTN.Text = "Yetkili";
            yetkiliRBTN.UseVisualStyleBackColor = true;
            yetkiliRBTN.CheckedChanged += yetkiliRBTN_CheckedChanged;
            // 
            // sifreSifirlamaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaShell;
            ClientSize = new Size(334, 391);
            Controls.Add(yetkiliRBTN);
            Controls.Add(uyeRBTN);
            Controls.Add(textBox1);
            Controls.Add(label5);
            Controls.Add(maskedTextBox2);
            Controls.Add(sifreDegistirBTN);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(maskedTextBox1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "sifreSifirlamaForm";
            Text = "Şifre Sıfırlama Ekranı";
            Load += sifreSifirlamaForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button sifreDegistirBTN;
        private Label label2;
        private Label label1;
        private MaskedTextBox maskedTextBox1;
        private Label label5;
        private MaskedTextBox maskedTextBox2;
        private TextBox textBox1;
        private RadioButton uyeRBTN;
        private RadioButton yetkiliRBTN;
    }
}