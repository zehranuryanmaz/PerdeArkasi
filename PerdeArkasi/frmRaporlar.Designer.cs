namespace PerdeArkasi
{
    partial class frmRaporlar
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
            this.pnlBaslik = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.pnlRaporlar = new System.Windows.Forms.Panel();
            this.lblRaporSec = new System.Windows.Forms.Label();
            this.btnRapor1 = new System.Windows.Forms.Button();
            this.btnRapor2 = new System.Windows.Forms.Button();
            this.btnRapor3 = new System.Windows.Forms.Button();
            this.btnRapor4 = new System.Windows.Forms.Button();
            this.btnRapor5 = new System.Windows.Forms.Button();
            this.btnRapor6 = new System.Windows.Forms.Button();
            this.lblParametreBaslik = new System.Windows.Forms.Label();
            this.pnlParametre = new System.Windows.Forms.Panel();
            this.lblParametreYok = new System.Windows.Forms.Label();
            this.pnlTarih = new System.Windows.Forms.Panel();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblBitis = new System.Windows.Forms.Label();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.lblTarihNot = new System.Windows.Forms.Label();
            this.pnlSeyirci = new System.Windows.Forms.Panel();
            this.lblSeyirci = new System.Windows.Forms.Label();
            this.cmbSeyirci = new System.Windows.Forms.ComboBox();
            this.lblSeyirciNot = new System.Windows.Forms.Label();
            this.btnGetir = new System.Windows.Forms.Button();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblRaporBaslik = new System.Windows.Forms.Label();
            this.lblRaporAciklama = new System.Windows.Forms.Label();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.dgvRapor = new System.Windows.Forms.DataGridView();
            this.lblDurum = new System.Windows.Forms.Label();
            this.pnlBaslik.SuspendLayout();
            this.pnlRaporlar.SuspendLayout();
            this.pnlParametre.SuspendLayout();
            this.pnlTarih.SuspendLayout();
            this.pnlSeyirci.SuspendLayout();
            this.pnlUst.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlBaslik
            // 
            this.pnlBaslik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.pnlBaslik.Controls.Add(this.lblBaslik);
            this.pnlBaslik.Controls.Add(this.lblAltBaslik);
            this.pnlBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBaslik.Location = new System.Drawing.Point(0, 0);
            this.pnlBaslik.Name = "pnlBaslik";
            this.pnlBaslik.Size = new System.Drawing.Size(1000, 64);
            this.pnlBaslik.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(24, 8);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(150, 30);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Raporlar";
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(199)))), ((int)(((byte)(211)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(26, 38);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(420, 15);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Özel raporlama sorgularını stored procedure ile çalıştırın.";
            // 
            // pnlRaporlar
            // 
            this.pnlRaporlar.BackColor = System.Drawing.Color.White;
            this.pnlRaporlar.Controls.Add(this.lblRaporSec);
            this.pnlRaporlar.Controls.Add(this.btnRapor1);
            this.pnlRaporlar.Controls.Add(this.btnRapor2);
            this.pnlRaporlar.Controls.Add(this.btnRapor3);
            this.pnlRaporlar.Controls.Add(this.btnRapor4);
            this.pnlRaporlar.Controls.Add(this.btnRapor5);
            this.pnlRaporlar.Controls.Add(this.btnRapor6);
            this.pnlRaporlar.Controls.Add(this.lblParametreBaslik);
            this.pnlRaporlar.Controls.Add(this.pnlParametre);
            this.pnlRaporlar.Controls.Add(this.btnGetir);
            this.pnlRaporlar.Location = new System.Drawing.Point(24, 80);
            this.pnlRaporlar.Name = "pnlRaporlar";
            this.pnlRaporlar.Size = new System.Drawing.Size(300, 580);
            this.pnlRaporlar.TabIndex = 1;
            this.pnlRaporlar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_Paint);
            // 
            // lblRaporSec
            // 
            this.lblRaporSec.AutoSize = true;
            this.lblRaporSec.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblRaporSec.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblRaporSec.Location = new System.Drawing.Point(16, 14);
            this.lblRaporSec.Name = "lblRaporSec";
            this.lblRaporSec.Size = new System.Drawing.Size(94, 17);
            this.lblRaporSec.TabIndex = 0;
            this.lblRaporSec.Text = "Rapor seçin";
            // 
            // btnRapor1
            // 
            this.btnRapor1.BackColor = System.Drawing.Color.White;
            this.btnRapor1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRapor1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(211)))), ((int)(((byte)(202)))));
            this.btnRapor1.FlatAppearance.BorderSize = 1;
            this.btnRapor1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.btnRapor1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.btnRapor1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapor1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRapor1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnRapor1.Location = new System.Drawing.Point(14, 42);
            this.btnRapor1.Name = "btnRapor1";
            this.btnRapor1.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnRapor1.Size = new System.Drawing.Size(272, 44);
            this.btnRapor1.TabIndex = 1;
            this.btnRapor1.Tag = "0";
            this.btnRapor1.Text = "1 · En çok bilet satılan oyunlar";
            this.btnRapor1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRapor1.UseVisualStyleBackColor = false;
            this.btnRapor1.Click += new System.EventHandler(this.btnRapor_Click);
            // 
            // btnRapor2
            // 
            this.btnRapor2.BackColor = System.Drawing.Color.White;
            this.btnRapor2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRapor2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(211)))), ((int)(((byte)(202)))));
            this.btnRapor2.FlatAppearance.BorderSize = 1;
            this.btnRapor2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.btnRapor2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.btnRapor2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapor2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRapor2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnRapor2.Location = new System.Drawing.Point(14, 96);
            this.btnRapor2.Name = "btnRapor2";
            this.btnRapor2.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnRapor2.Size = new System.Drawing.Size(272, 44);
            this.btnRapor2.TabIndex = 2;
            this.btnRapor2.Tag = "1";
            this.btnRapor2.Text = "2 · Etkinlik bazında gelir";
            this.btnRapor2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRapor2.UseVisualStyleBackColor = false;
            this.btnRapor2.Click += new System.EventHandler(this.btnRapor_Click);
            // 
            // btnRapor3
            // 
            this.btnRapor3.BackColor = System.Drawing.Color.White;
            this.btnRapor3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRapor3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(211)))), ((int)(((byte)(202)))));
            this.btnRapor3.FlatAppearance.BorderSize = 1;
            this.btnRapor3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.btnRapor3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.btnRapor3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapor3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRapor3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnRapor3.Location = new System.Drawing.Point(14, 150);
            this.btnRapor3.Name = "btnRapor3";
            this.btnRapor3.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnRapor3.Size = new System.Drawing.Size(272, 44);
            this.btnRapor3.TabIndex = 3;
            this.btnRapor3.Tag = "2";
            this.btnRapor3.Text = "3 · Oyun–oyuncu kadro listesi";
            this.btnRapor3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRapor3.UseVisualStyleBackColor = false;
            this.btnRapor3.Click += new System.EventHandler(this.btnRapor_Click);
            // 
            // btnRapor4
            // 
            this.btnRapor4.BackColor = System.Drawing.Color.White;
            this.btnRapor4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRapor4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(211)))), ((int)(((byte)(202)))));
            this.btnRapor4.FlatAppearance.BorderSize = 1;
            this.btnRapor4.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.btnRapor4.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.btnRapor4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapor4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRapor4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnRapor4.Location = new System.Drawing.Point(14, 204);
            this.btnRapor4.Name = "btnRapor4";
            this.btnRapor4.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnRapor4.Size = new System.Drawing.Size(272, 44);
            this.btnRapor4.TabIndex = 4;
            this.btnRapor4.Tag = "3";
            this.btnRapor4.Text = "4 · Salon doluluk oranı";
            this.btnRapor4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRapor4.UseVisualStyleBackColor = false;
            this.btnRapor4.Click += new System.EventHandler(this.btnRapor_Click);
            // 
            // btnRapor5
            // 
            this.btnRapor5.BackColor = System.Drawing.Color.White;
            this.btnRapor5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRapor5.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(211)))), ((int)(((byte)(202)))));
            this.btnRapor5.FlatAppearance.BorderSize = 1;
            this.btnRapor5.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.btnRapor5.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.btnRapor5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapor5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRapor5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnRapor5.Location = new System.Drawing.Point(14, 258);
            this.btnRapor5.Name = "btnRapor5";
            this.btnRapor5.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnRapor5.Size = new System.Drawing.Size(272, 44);
            this.btnRapor5.TabIndex = 5;
            this.btnRapor5.Tag = "4";
            this.btnRapor5.Text = "5 · Tarih aralığındaki etkinlikler";
            this.btnRapor5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRapor5.UseVisualStyleBackColor = false;
            this.btnRapor5.Click += new System.EventHandler(this.btnRapor_Click);
            // 
            // btnRapor6
            // 
            this.btnRapor6.BackColor = System.Drawing.Color.White;
            this.btnRapor6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRapor6.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(211)))), ((int)(((byte)(202)))));
            this.btnRapor6.FlatAppearance.BorderSize = 1;
            this.btnRapor6.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.btnRapor6.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.btnRapor6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRapor6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRapor6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnRapor6.Location = new System.Drawing.Point(14, 312);
            this.btnRapor6.Name = "btnRapor6";
            this.btnRapor6.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnRapor6.Size = new System.Drawing.Size(272, 44);
            this.btnRapor6.TabIndex = 6;
            this.btnRapor6.Tag = "5";
            this.btnRapor6.Text = "6 · Seyirci bilet geçmişi";
            this.btnRapor6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRapor6.UseVisualStyleBackColor = false;
            this.btnRapor6.Click += new System.EventHandler(this.btnRapor_Click);
            // 
            // lblParametreBaslik
            // 
            this.lblParametreBaslik.AutoSize = true;
            this.lblParametreBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblParametreBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblParametreBaslik.Location = new System.Drawing.Point(16, 372);
            this.lblParametreBaslik.Name = "lblParametreBaslik";
            this.lblParametreBaslik.Size = new System.Drawing.Size(130, 15);
            this.lblParametreBaslik.TabIndex = 7;
            this.lblParametreBaslik.Text = "Rapor parametreleri";
            // 
            // pnlParametre
            // 
            this.pnlParametre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(246)))), ((int)(((byte)(240)))));
            this.pnlParametre.Controls.Add(this.lblParametreYok);
            this.pnlParametre.Controls.Add(this.pnlTarih);
            this.pnlParametre.Controls.Add(this.pnlSeyirci);
            this.pnlParametre.Location = new System.Drawing.Point(14, 394);
            this.pnlParametre.Name = "pnlParametre";
            this.pnlParametre.Size = new System.Drawing.Size(272, 108);
            this.pnlParametre.TabIndex = 8;
            // 
            // lblParametreYok
            // 
            this.lblParametreYok.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblParametreYok.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(110)))), ((int)(((byte)(105)))));
            this.lblParametreYok.Location = new System.Drawing.Point(8, 8);
            this.lblParametreYok.Name = "lblParametreYok";
            this.lblParametreYok.Size = new System.Drawing.Size(256, 32);
            this.lblParametreYok.TabIndex = 0;
            this.lblParametreYok.Text = "Bu rapor için parametre gerekmez.";
            // 
            // pnlTarih
            // 
            this.pnlTarih.Controls.Add(this.lblBaslangic);
            this.pnlTarih.Controls.Add(this.dtpBaslangic);
            this.pnlTarih.Controls.Add(this.lblBitis);
            this.pnlTarih.Controls.Add(this.dtpBitis);
            this.pnlTarih.Controls.Add(this.lblTarihNot);
            this.pnlTarih.Location = new System.Drawing.Point(0, 0);
            this.pnlTarih.Name = "pnlTarih";
            this.pnlTarih.Size = new System.Drawing.Size(272, 104);
            this.pnlTarih.TabIndex = 1;
            this.pnlTarih.Visible = false;
            // 
            // lblBaslangic
            // 
            this.lblBaslangic.AutoSize = true;
            this.lblBaslangic.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslangic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblBaslangic.Location = new System.Drawing.Point(8, 6);
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslangic.Size = new System.Drawing.Size(96, 13);
            this.lblBaslangic.TabIndex = 0;
            this.lblBaslangic.Text = "Başlangıç tarihi";
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(8, 26);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(122, 23);
            this.dtpBaslangic.TabIndex = 1;
            // 
            // lblBitis
            // 
            this.lblBitis.AutoSize = true;
            this.lblBitis.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBitis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblBitis.Location = new System.Drawing.Point(142, 6);
            this.lblBitis.Name = "lblBitis";
            this.lblBitis.Size = new System.Drawing.Size(104, 13);
            this.lblBitis.TabIndex = 2;
            this.lblBitis.Text = "Bitiş tarihi (dahil)";
            // 
            // dtpBitis
            // 
            this.dtpBitis.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.Location = new System.Drawing.Point(142, 26);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(122, 23);
            this.dtpBitis.TabIndex = 3;
            // 
            // lblTarihNot
            // 
            this.lblTarihNot.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTarihNot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(110)))), ((int)(((byte)(105)))));
            this.lblTarihNot.Location = new System.Drawing.Point(8, 58);
            this.lblTarihNot.Name = "lblTarihNot";
            this.lblTarihNot.Size = new System.Drawing.Size(256, 40);
            this.lblTarihNot.TabIndex = 4;
            this.lblTarihNot.Text = "Seçilen tarih aralığındaki etkinlikler listelenir. Değiştirdikten sonra Raporu Getir'e basın.";
            // 
            // pnlSeyirci
            // 
            this.pnlSeyirci.Controls.Add(this.lblSeyirci);
            this.pnlSeyirci.Controls.Add(this.cmbSeyirci);
            this.pnlSeyirci.Controls.Add(this.lblSeyirciNot);
            this.pnlSeyirci.Location = new System.Drawing.Point(0, 0);
            this.pnlSeyirci.Name = "pnlSeyirci";
            this.pnlSeyirci.Size = new System.Drawing.Size(272, 104);
            this.pnlSeyirci.TabIndex = 2;
            this.pnlSeyirci.Visible = false;
            // 
            // lblSeyirci
            // 
            this.lblSeyirci.AutoSize = true;
            this.lblSeyirci.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSeyirci.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblSeyirci.Location = new System.Drawing.Point(8, 6);
            this.lblSeyirci.Name = "lblSeyirci";
            this.lblSeyirci.Size = new System.Drawing.Size(48, 13);
            this.lblSeyirci.TabIndex = 0;
            this.lblSeyirci.Text = "Seyirci";
            // 
            // cmbSeyirci
            // 
            this.cmbSeyirci.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSeyirci.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbSeyirci.FormattingEnabled = true;
            this.cmbSeyirci.Location = new System.Drawing.Point(8, 26);
            this.cmbSeyirci.Name = "cmbSeyirci";
            this.cmbSeyirci.Size = new System.Drawing.Size(256, 23);
            this.cmbSeyirci.TabIndex = 1;
            // 
            // lblSeyirciNot
            // 
            this.lblSeyirciNot.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSeyirciNot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(110)))), ((int)(((byte)(105)))));
            this.lblSeyirciNot.Location = new System.Drawing.Point(8, 58);
            this.lblSeyirciNot.Name = "lblSeyirciNot";
            this.lblSeyirciNot.Size = new System.Drawing.Size(256, 40);
            this.lblSeyirciNot.TabIndex = 2;
            this.lblSeyirciNot.Text = "Seçilen seyircinin bilet geçmişi listelenir. Değiştirdikten sonra Raporu Getir'e basın.";
            // 
            // btnGetir
            // 
            this.btnGetir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.btnGetir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGetir.FlatAppearance.BorderSize = 0;
            this.btnGetir.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(12)))), ((int)(((byte)(32)))));
            this.btnGetir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(51)))), ((int)(((byte)(77)))));
            this.btnGetir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetir.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGetir.ForeColor = System.Drawing.Color.White;
            this.btnGetir.Location = new System.Drawing.Point(14, 520);
            this.btnGetir.Name = "btnGetir";
            this.btnGetir.Size = new System.Drawing.Size(272, 44);
            this.btnGetir.TabIndex = 9;
            this.btnGetir.Text = "Raporu Getir";
            this.btnGetir.UseVisualStyleBackColor = false;
            this.btnGetir.Click += new System.EventHandler(this.btnGetir_Click);
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.White;
            this.pnlUst.Controls.Add(this.lblRaporBaslik);
            this.pnlUst.Controls.Add(this.lblRaporAciklama);
            this.pnlUst.Location = new System.Drawing.Point(340, 80);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(636, 86);
            this.pnlUst.TabIndex = 2;
            this.pnlUst.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_Paint);
            // 
            // lblRaporBaslik
            // 
            this.lblRaporBaslik.AutoSize = true;
            this.lblRaporBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblRaporBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblRaporBaslik.Location = new System.Drawing.Point(18, 12);
            this.lblRaporBaslik.Name = "lblRaporBaslik";
            this.lblRaporBaslik.Size = new System.Drawing.Size(120, 23);
            this.lblRaporBaslik.TabIndex = 0;
            this.lblRaporBaslik.Text = "Rapor başlığı";
            // 
            // lblRaporAciklama
            // 
            this.lblRaporAciklama.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblRaporAciklama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(95)))), ((int)(((byte)(99)))));
            this.lblRaporAciklama.Location = new System.Drawing.Point(20, 42);
            this.lblRaporAciklama.Name = "lblRaporAciklama";
            this.lblRaporAciklama.Size = new System.Drawing.Size(600, 36);
            this.lblRaporAciklama.TabIndex = 1;
            this.lblRaporAciklama.Text = "Rapor açıklaması";
            // 
            // pnlGrid
            // 
            this.pnlGrid.BackColor = System.Drawing.Color.White;
            this.pnlGrid.Controls.Add(this.dgvRapor);
            this.pnlGrid.Location = new System.Drawing.Point(340, 176);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(12);
            this.pnlGrid.Size = new System.Drawing.Size(636, 476);
            this.pnlGrid.TabIndex = 3;
            this.pnlGrid.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_Paint);
            // 
            // dgvRapor
            // 
            this.dgvRapor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRapor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRapor.Location = new System.Drawing.Point(12, 12);
            this.dgvRapor.Name = "dgvRapor";
            this.dgvRapor.Size = new System.Drawing.Size(612, 452);
            this.dgvRapor.TabIndex = 0;
            // 
            // lblDurum
            // 
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDurum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(110)))), ((int)(((byte)(105)))));
            this.lblDurum.Location = new System.Drawing.Point(340, 660);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(636, 20);
            this.lblDurum.TabIndex = 4;
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmRaporlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(233)))), ((int)(((byte)(218)))));
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlUst);
            this.Controls.Add(this.pnlRaporlar);
            this.Controls.Add(this.pnlBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmRaporlar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "PERDEARKASI - Raporlar";
            this.pnlBaslik.ResumeLayout(false);
            this.pnlBaslik.PerformLayout();
            this.pnlRaporlar.ResumeLayout(false);
            this.pnlRaporlar.PerformLayout();
            this.pnlParametre.ResumeLayout(false);
            this.pnlTarih.ResumeLayout(false);
            this.pnlTarih.PerformLayout();
            this.pnlSeyirci.ResumeLayout(false);
            this.pnlSeyirci.PerformLayout();
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBaslik;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Panel pnlRaporlar;
        private System.Windows.Forms.Label lblRaporSec;
        private System.Windows.Forms.Button btnRapor1;
        private System.Windows.Forms.Button btnRapor2;
        private System.Windows.Forms.Button btnRapor3;
        private System.Windows.Forms.Button btnRapor4;
        private System.Windows.Forms.Button btnRapor5;
        private System.Windows.Forms.Button btnRapor6;
        private System.Windows.Forms.Label lblParametreBaslik;
        private System.Windows.Forms.Panel pnlParametre;
        private System.Windows.Forms.Label lblParametreYok;
        private System.Windows.Forms.Panel pnlTarih;
        private System.Windows.Forms.Label lblBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.Label lblBitis;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Label lblTarihNot;
        private System.Windows.Forms.Panel pnlSeyirci;
        private System.Windows.Forms.Label lblSeyirci;
        private System.Windows.Forms.ComboBox cmbSeyirci;
        private System.Windows.Forms.Label lblSeyirciNot;
        private System.Windows.Forms.Button btnGetir;
        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblRaporBaslik;
        private System.Windows.Forms.Label lblRaporAciklama;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.DataGridView dgvRapor;
        private System.Windows.Forms.Label lblDurum;
    }
}
