namespace GorselProgramlamaProje.Ekranlar
{
    partial class ServisOnayEkrani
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
            randevuListesi = new DataGridView();
            groupBox1 = new GroupBox();
            label1 = new Label();
            textBox1 = new TextBox();
            reddetBTN = new Button();
            hazirBTN = new Button();
            parcaBekliyorBTN = new Button();
            onaylaBTN = new Button();
            servisteBTN = new Button();
            guncelleBTN = new Button();
            kaydetBTN = new Button();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)randevuListesi).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.document;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(144, 124);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // randevuListesi
            // 
            randevuListesi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            randevuListesi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            randevuListesi.BackgroundColor = Color.SeaShell;
            randevuListesi.BorderStyle = BorderStyle.None;
            randevuListesi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            randevuListesi.GridColor = Color.Black;
            randevuListesi.Location = new Point(162, 12);
            randevuListesi.MultiSelect = false;
            randevuListesi.Name = "randevuListesi";
            randevuListesi.ReadOnly = true;
            randevuListesi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            randevuListesi.Size = new Size(626, 124);
            randevuListesi.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(reddetBTN);
            groupBox1.Controls.Add(hazirBTN);
            groupBox1.Controls.Add(parcaBekliyorBTN);
            groupBox1.Controls.Add(onaylaBTN);
            groupBox1.Controls.Add(servisteBTN);
            groupBox1.Font = new Font("Century Gothic", 12F);
            groupBox1.Location = new Point(2, 208);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(798, 241);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Servis Durumu";
            groupBox1.Visible = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom;
            label1.AutoSize = true;
            label1.Location = new Point(51, 130);
            label1.Name = "label1";
            label1.Size = new Size(168, 21);
            label1.TabIndex = 6;
            label1.Text = "Reddedilme Nedeni:";
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Bottom;
            textBox1.Location = new Point(225, 72);
            textBox1.MaxLength = 250;
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(561, 162);
            textBox1.TabIndex = 5;
            // 
            // reddetBTN
            // 
            reddetBTN.Anchor = AnchorStyles.Bottom;
            reddetBTN.BackColor = Color.IndianRed;
            reddetBTN.Cursor = Cursors.Hand;
            reddetBTN.FlatStyle = FlatStyle.Flat;
            reddetBTN.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            reddetBTN.Location = new Point(668, 26);
            reddetBTN.Name = "reddetBTN";
            reddetBTN.Size = new Size(118, 40);
            reddetBTN.TabIndex = 4;
            reddetBTN.Text = "Reddet";
            reddetBTN.UseVisualStyleBackColor = false;
            reddetBTN.Click += reddetBTN_Click;
            // 
            // hazirBTN
            // 
            hazirBTN.Anchor = AnchorStyles.Bottom;
            hazirBTN.BackColor = Color.Green;
            hazirBTN.Cursor = Cursors.Hand;
            hazirBTN.FlatStyle = FlatStyle.Flat;
            hazirBTN.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            hazirBTN.Location = new Point(325, 26);
            hazirBTN.Name = "hazirBTN";
            hazirBTN.Size = new Size(118, 40);
            hazirBTN.TabIndex = 3;
            hazirBTN.Text = "Hazır";
            hazirBTN.UseVisualStyleBackColor = false;
            hazirBTN.Click += hazirBTN_Click;
            // 
            // parcaBekliyorBTN
            // 
            parcaBekliyorBTN.Anchor = AnchorStyles.Bottom;
            parcaBekliyorBTN.BackColor = Color.Yellow;
            parcaBekliyorBTN.Cursor = Cursors.Hand;
            parcaBekliyorBTN.FlatStyle = FlatStyle.Flat;
            parcaBekliyorBTN.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            parcaBekliyorBTN.Location = new Point(487, 26);
            parcaBekliyorBTN.Name = "parcaBekliyorBTN";
            parcaBekliyorBTN.Size = new Size(118, 40);
            parcaBekliyorBTN.TabIndex = 2;
            parcaBekliyorBTN.Text = "Parça Bekliyor";
            parcaBekliyorBTN.UseVisualStyleBackColor = false;
            parcaBekliyorBTN.Click += parcaBekliyorBTN_Click;
            // 
            // onaylaBTN
            // 
            onaylaBTN.Anchor = AnchorStyles.Bottom;
            onaylaBTN.BackColor = Color.Lime;
            onaylaBTN.Cursor = Cursors.Hand;
            onaylaBTN.FlatStyle = FlatStyle.Flat;
            onaylaBTN.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            onaylaBTN.Location = new Point(6, 26);
            onaylaBTN.Name = "onaylaBTN";
            onaylaBTN.Size = new Size(118, 40);
            onaylaBTN.TabIndex = 1;
            onaylaBTN.Text = "Kabul Et";
            onaylaBTN.UseVisualStyleBackColor = false;
            onaylaBTN.Click += onaylaBTN_Click;
            // 
            // servisteBTN
            // 
            servisteBTN.Anchor = AnchorStyles.Bottom;
            servisteBTN.BackColor = Color.CornflowerBlue;
            servisteBTN.Cursor = Cursors.Hand;
            servisteBTN.FlatStyle = FlatStyle.Flat;
            servisteBTN.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold);
            servisteBTN.Location = new Point(160, 26);
            servisteBTN.Name = "servisteBTN";
            servisteBTN.Size = new Size(118, 40);
            servisteBTN.TabIndex = 0;
            servisteBTN.Text = "Serviste";
            servisteBTN.UseVisualStyleBackColor = false;
            servisteBTN.Click += servisteBTN_Click;
            // 
            // guncelleBTN
            // 
            guncelleBTN.BackColor = Color.FromArgb(192, 255, 192);
            guncelleBTN.Cursor = Cursors.Hand;
            guncelleBTN.FlatStyle = FlatStyle.Flat;
            guncelleBTN.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            guncelleBTN.Location = new Point(12, 142);
            guncelleBTN.Name = "guncelleBTN";
            guncelleBTN.Size = new Size(144, 60);
            guncelleBTN.TabIndex = 3;
            guncelleBTN.Text = "Durumu Güncelle";
            guncelleBTN.UseVisualStyleBackColor = false;
            guncelleBTN.Click += guncelleBTN_Click;
            // 
            // kaydetBTN
            // 
            kaydetBTN.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            kaydetBTN.BackColor = Color.LawnGreen;
            kaydetBTN.Cursor = Cursors.Hand;
            kaydetBTN.FlatStyle = FlatStyle.Flat;
            kaydetBTN.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            kaydetBTN.Location = new Point(644, 142);
            kaydetBTN.Name = "kaydetBTN";
            kaydetBTN.Size = new Size(144, 60);
            kaydetBTN.TabIndex = 4;
            kaydetBTN.Text = "Değişiklikleri Kaydet";
            kaydetBTN.UseVisualStyleBackColor = false;
            kaydetBTN.Visible = false;
            kaydetBTN.Click += kaydetBTN_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(343, 142);
            label2.Name = "label2";
            label2.Size = new Size(91, 21);
            label2.TabIndex = 6;
            label2.Text = "Müşteri ID:";
            label2.Visible = false;
            // 
            // ServisOnayEkrani
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaShell;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(kaydetBTN);
            Controls.Add(guncelleBTN);
            Controls.Add(groupBox1);
            Controls.Add(randevuListesi);
            Controls.Add(pictureBox1);
            Name = "ServisOnayEkrani";
            Text = "Servis Sistemi";
            Load += ServisOnayEkrani_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)randevuListesi).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private DataGridView randevuListesi;
        private GroupBox groupBox1;
        private Button reddetBTN;
        private Button hazirBTN;
        private Button parcaBekliyorBTN;
        private Button onaylaBTN;
        private Button servisteBTN;
        private Label label1;
        private TextBox textBox1;
        private Button guncelleBTN;
        private Button kaydetBTN;
        private Label label2;
    }
}