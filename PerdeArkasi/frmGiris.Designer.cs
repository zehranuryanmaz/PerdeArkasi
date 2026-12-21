namespace PerdeArkasi
{
    partial class frmGiris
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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlDisKart = new System.Windows.Forms.Panel();
            this.pnlBordo = new System.Windows.Forms.Panel();
            this.lblAltBilgi = new System.Windows.Forms.Label();
            this.pnlBeyaz = new System.Windows.Forms.Panel();
            this.btnGiris = new System.Windows.Forms.Button();
            this.pnlSifreKutu = new System.Windows.Forms.Panel();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.pnlKullaniciKutu = new System.Windows.Forms.Panel();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblKullanici = new System.Windows.Forms.Label();
            this.lblGirisBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlDisKart.SuspendLayout();
            this.pnlBordo.SuspendLayout();
            this.pnlBeyaz.SuspendLayout();
            this.pnlSifreKutu.SuspendLayout();
            this.pnlKullaniciKutu.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(42)))), ((int)(((byte)(38)))));
            this.lblBaslik.Location = new System.Drawing.Point(27, 27);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(197, 25);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Yönetici giriş sistemi";
            // 
            // pnlDisKart
            // 
            this.pnlDisKart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(244)))), ((int)(((byte)(231)))));
            this.pnlDisKart.Controls.Add(this.pnlBordo);
            this.pnlDisKart.Location = new System.Drawing.Point(27, 72);
            this.pnlDisKart.Name = "pnlDisKart";
            this.pnlDisKart.Size = new System.Drawing.Size(806, 492);
            this.pnlDisKart.TabIndex = 1;
            this.pnlDisKart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDisKart_Paint);
            // 
            // pnlBordo
            // 
            this.pnlBordo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.pnlBordo.Controls.Add(this.lblAltBilgi);
            this.pnlBordo.Controls.Add(this.pnlBeyaz);
            this.pnlBordo.Controls.Add(this.lblGirisBaslik);
            this.pnlBordo.Controls.Add(this.lblAltBaslik);
            this.pnlBordo.Controls.Add(this.lblLogo);
            this.pnlBordo.Location = new System.Drawing.Point(18, 18);
            this.pnlBordo.Name = "pnlBordo";
            this.pnlBordo.Size = new System.Drawing.Size(770, 456);
            this.pnlBordo.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(0, 20);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(770, 42);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "PERDEARKASI";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(199)))), ((int)(((byte)(211)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(0, 64);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(770, 22);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Yönetim Paneli";
            this.lblAltBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGirisBaslik
            // 
            this.lblGirisBaslik.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGirisBaslik.ForeColor = System.Drawing.Color.White;
            this.lblGirisBaslik.Location = new System.Drawing.Point(0, 94);
            this.lblGirisBaslik.Name = "lblGirisBaslik";
            this.lblGirisBaslik.Size = new System.Drawing.Size(770, 30);
            this.lblGirisBaslik.TabIndex = 2;
            this.lblGirisBaslik.Text = "Yönetici Girişi";
            this.lblGirisBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlBeyaz
            // 
            this.pnlBeyaz.BackColor = System.Drawing.Color.White;
            this.pnlBeyaz.Controls.Add(this.btnGiris);
            this.pnlBeyaz.Controls.Add(this.pnlSifreKutu);
            this.pnlBeyaz.Controls.Add(this.lblSifre);
            this.pnlBeyaz.Controls.Add(this.pnlKullaniciKutu);
            this.pnlBeyaz.Controls.Add(this.lblKullanici);
            this.pnlBeyaz.Location = new System.Drawing.Point(16, 143);
            this.pnlBeyaz.Name = "pnlBeyaz";
            this.pnlBeyaz.Size = new System.Drawing.Size(738, 284);
            this.pnlBeyaz.TabIndex = 3;
            // 
            // lblKullanici
            // 
            this.lblKullanici.AutoSize = true;
            this.lblKullanici.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKullanici.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblKullanici.Location = new System.Drawing.Point(12, 26);
            this.lblKullanici.Name = "lblKullanici";
            this.lblKullanici.Size = new System.Drawing.Size(95, 25);
            this.lblKullanici.TabIndex = 0;
            this.lblKullanici.Text = "Kullanıcı adı";
            // 
            // pnlKullaniciKutu
            // 
            this.pnlKullaniciKutu.BackColor = System.Drawing.Color.White;
            this.pnlKullaniciKutu.Controls.Add(this.txtKullaniciAdi);
            this.pnlKullaniciKutu.Location = new System.Drawing.Point(12, 62);
            this.pnlKullaniciKutu.Name = "pnlKullaniciKutu";
            this.pnlKullaniciKutu.Size = new System.Drawing.Size(714, 44);
            this.pnlKullaniciKutu.TabIndex = 1;
            this.pnlKullaniciKutu.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlKullaniciKutu_Paint);
            // 
            // txtKullaniciAdi
            // 
            this.txtKullaniciAdi.BackColor = System.Drawing.Color.White;
            this.txtKullaniciAdi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtKullaniciAdi.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKullaniciAdi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtKullaniciAdi.Location = new System.Drawing.Point(14, 11);
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(686, 25);
            this.txtKullaniciAdi.TabIndex = 0;
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSifre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblSifre.Location = new System.Drawing.Point(12, 124);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(44, 25);
            this.lblSifre.TabIndex = 2;
            this.lblSifre.Text = "Şifre";
            // 
            // pnlSifreKutu
            // 
            this.pnlSifreKutu.BackColor = System.Drawing.Color.White;
            this.pnlSifreKutu.Controls.Add(this.txtSifre);
            this.pnlSifreKutu.Location = new System.Drawing.Point(12, 160);
            this.pnlSifreKutu.Name = "pnlSifreKutu";
            this.pnlSifreKutu.Size = new System.Drawing.Size(714, 44);
            this.pnlSifreKutu.TabIndex = 3;
            this.pnlSifreKutu.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSifreKutu_Paint);
            // 
            // txtSifre
            // 
            this.txtSifre.BackColor = System.Drawing.Color.White;
            this.txtSifre.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSifre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.txtSifre.Location = new System.Drawing.Point(14, 11);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(686, 25);
            this.txtSifre.TabIndex = 0;
            this.txtSifre.UseSystemPasswordChar = true;
            // 
            // btnGiris
            // 
            this.btnGiris.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.btnGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGiris.FlatAppearance.BorderSize = 0;
            this.btnGiris.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(12)))), ((int)(((byte)(32)))));
            this.btnGiris.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(51)))), ((int)(((byte)(77)))));
            this.btnGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiris.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGiris.ForeColor = System.Drawing.Color.White;
            this.btnGiris.Location = new System.Drawing.Point(12, 216);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(714, 50);
            this.btnGiris.TabIndex = 4;
            this.btnGiris.Text = "GİRİŞ YAP";
            this.btnGiris.UseVisualStyleBackColor = false;
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
            // 
            // lblAltBilgi
            // 
            this.lblAltBilgi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAltBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(199)))), ((int)(((byte)(211)))));
            this.lblAltBilgi.Location = new System.Drawing.Point(0, 430);
            this.lblAltBilgi.Name = "lblAltBilgi";
            this.lblAltBilgi.Size = new System.Drawing.Size(770, 24);
            this.lblAltBilgi.TabIndex = 4;
            this.lblAltBilgi.Text = "Yetkili personel erişimi 🤚";
            this.lblAltBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmGiris
            // 
            this.AcceptButton = this.btnGiris;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(233)))), ((int)(((byte)(218)))));
            this.ClientSize = new System.Drawing.Size(860, 610);
            this.Controls.Add(this.pnlDisKart);
            this.Controls.Add(this.lblBaslik);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PERDEARKASI - Yönetici Girişi";
            this.pnlDisKart.ResumeLayout(false);
            this.pnlBordo.ResumeLayout(false);
            this.pnlBeyaz.ResumeLayout(false);
            this.pnlBeyaz.PerformLayout();
            this.pnlSifreKutu.ResumeLayout(false);
            this.pnlSifreKutu.PerformLayout();
            this.pnlKullaniciKutu.ResumeLayout(false);
            this.pnlKullaniciKutu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlDisKart;
        private System.Windows.Forms.Panel pnlBordo;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblGirisBaslik;
        private System.Windows.Forms.Panel pnlBeyaz;
        private System.Windows.Forms.Label lblKullanici;
        private System.Windows.Forms.Panel pnlKullaniciKutu;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.Panel pnlSifreKutu;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Button btnGiris;
        private System.Windows.Forms.Label lblAltBilgi;
    }
}
