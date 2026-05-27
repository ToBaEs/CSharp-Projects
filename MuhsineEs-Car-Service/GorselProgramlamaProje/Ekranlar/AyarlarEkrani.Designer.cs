namespace GorselProgramlamaProje.Ekranlar
{
    partial class AyarlarEkrani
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
            baslikLBL = new Label();
            surumLBL = new Label();
            githubLBL = new LinkLabel();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top;
            pictureBox1.Image = Properties.Resources.Gemini_Generated_Image_mzx19mzx19mzx19m2;
            pictureBox1.Location = new Point(301, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(192, 170);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // baslikLBL
            // 
            baslikLBL.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            baslikLBL.Font = new Font("Century Gothic", 16F, FontStyle.Bold);
            baslikLBL.ForeColor = SystemColors.Highlight;
            baslikLBL.Location = new Point(1, 237);
            baslikLBL.Name = "baslikLBL";
            baslikLBL.Size = new Size(799, 23);
            baslikLBL.TabIndex = 1;
            baslikLBL.Text = "label1";
            baslikLBL.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // surumLBL
            // 
            surumLBL.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            surumLBL.Font = new Font("Century Gothic", 16F, FontStyle.Bold);
            surumLBL.ForeColor = SystemColors.Highlight;
            surumLBL.Location = new Point(1, 277);
            surumLBL.Name = "surumLBL";
            surumLBL.Size = new Size(799, 26);
            surumLBL.TabIndex = 2;
            surumLBL.Text = "label2";
            surumLBL.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // githubLBL
            // 
            githubLBL.ActiveLinkColor = Color.RoyalBlue;
            githubLBL.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            githubLBL.Cursor = Cursors.Hand;
            githubLBL.Font = new Font("Century Gothic", 16F, FontStyle.Bold);
            githubLBL.ForeColor = SystemColors.Highlight;
            githubLBL.LinkColor = Color.DarkGray;
            githubLBL.Location = new Point(1, 318);
            githubLBL.Name = "githubLBL";
            githubLBL.Size = new Size(799, 23);
            githubLBL.TabIndex = 3;
            githubLBL.TabStop = true;
            githubLBL.Text = "linkLabel1";
            githubLBL.TextAlign = ContentAlignment.MiddleCenter;
            githubLBL.LinkClicked += githubLBL_LinkClicked;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            button1.Enabled = false;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Century Gothic", 8F, FontStyle.Bold);
            button1.ForeColor = Color.Black;
            button1.Image = Properties.Resources.copyright;
            button1.ImageAlign = ContentAlignment.MiddleRight;
            button1.Location = new Point(1, 411);
            button1.Name = "button1";
            button1.Size = new Size(799, 36);
            button1.TabIndex = 5;
            button1.Text = "Tüm Hakları Saklıdır MuhsineEs Oto Bakım ve Onarım Servisi";
            button1.TextImageRelation = TextImageRelation.ImageBeforeText;
            button1.UseVisualStyleBackColor = true;
            // 
            // AyarlarEkrani
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaShell;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(githubLBL);
            Controls.Add(surumLBL);
            Controls.Add(baslikLBL);
            Controls.Add(pictureBox1);
            Name = "AyarlarEkrani";
            Text = "Ayarlar";
            Load += AyarlarEkrani_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Label baslikLBL;
        private Label surumLBL;
        private LinkLabel githubLBL;
        private Button button1;
    }
}