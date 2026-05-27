namespace GorselProgramlamaProje.Ekranlar
{
    partial class RandevuEkrani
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
            randevuListesi = new DataGridView();
            guncelleBTN = new Button();
            ((System.ComponentModel.ISupportInitialize)randevuListesi).BeginInit();
            SuspendLayout();
            // 
            // randevuListesi
            // 
            randevuListesi.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            randevuListesi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            randevuListesi.BackgroundColor = Color.SeaShell;
            randevuListesi.BorderStyle = BorderStyle.None;
            randevuListesi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            randevuListesi.GridColor = Color.Black;
            randevuListesi.Location = new Point(12, 80);
            randevuListesi.Name = "randevuListesi";
            randevuListesi.ReadOnly = true;
            randevuListesi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            randevuListesi.Size = new Size(776, 358);
            randevuListesi.TabIndex = 0;
            // 
            // guncelleBTN
            // 
            guncelleBTN.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            guncelleBTN.BackColor = SystemColors.ActiveCaption;
            guncelleBTN.FlatStyle = FlatStyle.Flat;
            guncelleBTN.Font = new Font("Century Gothic", 12F);
            guncelleBTN.Location = new Point(647, 12);
            guncelleBTN.Name = "guncelleBTN";
            guncelleBTN.Size = new Size(141, 62);
            guncelleBTN.TabIndex = 1;
            guncelleBTN.Text = "Randevuları Listele";
            guncelleBTN.UseVisualStyleBackColor = false;
            guncelleBTN.Click += guncelleBTN_Click;
            // 
            // RandevuEkrani
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaShell;
            ClientSize = new Size(800, 450);
            Controls.Add(guncelleBTN);
            Controls.Add(randevuListesi);
            Name = "RandevuEkrani";
            Text = "Randevu Kontrol";
            Load += RandevuEkrani_Load;
            ((System.ComponentModel.ISupportInitialize)randevuListesi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView randevuListesi;
        private Button guncelleBTN;
    }
}