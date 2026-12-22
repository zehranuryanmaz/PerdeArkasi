namespace PerdeArkasi
{
    partial class frmAnaSayfa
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.btnSalonlar = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnSeyirciler = new System.Windows.Forms.Button();
            this.btnEtkinlikler = new System.Windows.Forms.Button();
            this.btnBiletler = new System.Windows.Forms.Button();
            this.btnOyuncular = new System.Windows.Forms.Button();
            this.btnOyunlar = new System.Windows.Forms.Button();
            this.btnRaporlar = new System.Windows.Forms.Button();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlIcerik = new System.Windows.Forms.Panel();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.pnlToplamOyun = new System.Windows.Forms.Panel();
            this.lblOyunBaslik = new System.Windows.Forms.Label();
            this.lblOyunSayi = new System.Windows.Forms.Label();
            this.pnlToplamOyuncu = new System.Windows.Forms.Panel();
            this.lblOyuncuSayi = new System.Windows.Forms.Label();
            this.lblOyuncuBaslik = new System.Windows.Forms.Label();
            this.pnlToplamEtkinlik = new System.Windows.Forms.Panel();
            this.lblEtkinlikSayi = new System.Windows.Forms.Label();
            this.lblEtkinlikBaslik = new System.Windows.Forms.Label();
            this.pnlToplamBilet = new System.Windows.Forms.Panel();
            this.lblBiletSayi = new System.Windows.Forms.Label();
            this.lblBiletBaslik = new System.Windows.Forms.Label();
            this.lblYaklasanEtkinlikler = new System.Windows.Forms.Label();
            this.dgvYaklasanEtkinlikler = new System.Windows.Forms.DataGridView();
            this.colOyunAdi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSalonAdi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTarih = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBiletFiyati = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSurum = new System.Windows.Forms.Label();
            this.lblAltBilgi = new System.Windows.Forms.Label();
            this.pnlAyirac = new System.Windows.Forms.Panel();
            this.pnlMenu.SuspendLayout();
            this.pnlIcerik.SuspendLayout();
            this.pnlToplamOyun.SuspendLayout();
            this.pnlToplamOyuncu.SuspendLayout();
            this.pnlToplamEtkinlik.SuspendLayout();
            this.pnlToplamBilet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYaklasanEtkinlikler)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.pnlMenu.Controls.Add(this.pnlAyirac);
            this.pnlMenu.Controls.Add(this.lblAltBilgi);
            this.pnlMenu.Controls.Add(this.lblSurum);
            this.pnlMenu.Controls.Add(this.btnSalonlar);
            this.pnlMenu.Controls.Add(this.btnRaporlar);
            this.pnlMenu.Controls.Add(this.btnCikis);
            this.pnlMenu.Controls.Add(this.btnSeyirciler);
            this.pnlMenu.Controls.Add(this.btnEtkinlikler);
            this.pnlMenu.Controls.Add(this.btnBiletler);
            this.pnlMenu.Controls.Add(this.btnOyuncular);
            this.pnlMenu.Controls.Add(this.btnOyunlar);
            this.pnlMenu.Controls.Add(this.lblAltBaslik);
            this.pnlMenu.Controls.Add(this.lblBaslik);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(230, 703);
            this.pnlMenu.TabIndex = 0;
            // 
            // btnSalonlar
            // 
            this.btnSalonlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(51)))), ((int)(((byte)(77)))));
            this.btnSalonlar.FlatAppearance.BorderSize = 0;
            this.btnSalonlar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(82)))), ((int)(((byte)(104)))));
            this.btnSalonlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalonlar.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalonlar.ForeColor = System.Drawing.Color.White;
            this.btnSalonlar.Location = new System.Drawing.Point(20, 450);
            this.btnSalonlar.Name = "btnSalonlar";
            this.btnSalonlar.Size = new System.Drawing.Size(190, 42);
            this.btnSalonlar.TabIndex = 8;
            this.btnSalonlar.Text = "Salonlar";
            this.btnSalonlar.UseVisualStyleBackColor = false;
            this.btnSalonlar.Click += new System.EventHandler(this.btnSalonlar_Click);
            // 
            // btnRaporlar
            // 
            this.btnRaporlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(82)))), ((int)(((byte)(104)))));
            this.btnRaporlar.FlatAppearance.BorderSize = 0;
            this.btnRaporlar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(106)))), ((int)(((byte)(128)))));
            this.btnRaporlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporlar.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRaporlar.ForeColor = System.Drawing.Color.White;
            this.btnRaporlar.Location = new System.Drawing.Point(20, 508);
            this.btnRaporlar.Name = "btnRaporlar";
            this.btnRaporlar.Size = new System.Drawing.Size(190, 42);
            this.btnRaporlar.TabIndex = 13;
            this.btnRaporlar.Text = "Raporlar";
            this.btnRaporlar.UseVisualStyleBackColor = false;
            this.btnRaporlar.Click += new System.EventHandler(this.btnRaporlar_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.btnCikis.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(82)))), ((int)(((byte)(104)))));
            this.btnCikis.FlatAppearance.BorderSize = 1;
            this.btnCikis.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(82)))), ((int)(((byte)(104)))));
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCikis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(199)))), ((int)(((byte)(211)))));
            this.btnCikis.Location = new System.Drawing.Point(20, 562);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(190, 40);
            this.btnCikis.TabIndex = 12;
            this.btnCikis.Text = "Çıkış Yap";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // btnSeyirciler
            // 
            this.btnSeyirciler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(51)))), ((int)(((byte)(77)))));
            this.btnSeyirciler.FlatAppearance.BorderSize = 0;
            this.btnSeyirciler.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(82)))), ((int)(((byte)(104)))));
            this.btnSeyirciler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeyirciler.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSeyirciler.ForeColor = System.Drawing.Color.White;
            this.btnSeyirciler.Location = new System.Drawing.Point(20, 390);
            this.btnSeyirciler.Name = "btnSeyirciler";
            this.btnSeyirciler.Size = new System.Drawing.Size(190, 42);
            this.btnSeyirciler.TabIndex = 7;
            this.btnSeyirciler.Text = "Seyirciler";
            this.btnSeyirciler.UseVisualStyleBackColor = false;
            this.btnSeyirciler.Click += new System.EventHandler(this.btnSeyirciler_Click);
            // 
            // btnEtkinlikler
            // 
            this.btnEtkinlikler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(51)))), ((int)(((byte)(77)))));
            this.btnEtkinlikler.FlatAppearance.BorderSize = 0;
            this.btnEtkinlikler.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(82)))), ((int)(((byte)(104)))));
            this.btnEtkinlikler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEtkinlikler.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEtkinlikler.ForeColor = System.Drawing.Color.White;
            this.btnEtkinlikler.Location = new System.Drawing.Point(20, 270);
            this.btnEtkinlikler.Name = "btnEtkinlikler";
            this.btnEtkinlikler.Size = new System.Drawing.Size(190, 42);
            this.btnEtkinlikler.TabIndex = 6;
            this.btnEtkinlikler.Text = "Etkinlikler";
            this.btnEtkinlikler.UseVisualStyleBackColor = false;
            this.btnEtkinlikler.Click += new System.EventHandler(this.btnEtkinlikler_Click);
            // 
            // btnBiletler
            // 
            this.btnBiletler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(51)))), ((int)(((byte)(77)))));
            this.btnBiletler.FlatAppearance.BorderSize = 0;
            this.btnBiletler.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(82)))), ((int)(((byte)(104)))));
            this.btnBiletler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBiletler.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBiletler.ForeColor = System.Drawing.Color.White;
            this.btnBiletler.Location = new System.Drawing.Point(20, 330);
            this.btnBiletler.Name = "btnBiletler";
            this.btnBiletler.Size = new System.Drawing.Size(190, 42);
            this.btnBiletler.TabIndex = 5;
            this.btnBiletler.Text = "Biletler";
            this.btnBiletler.UseVisualStyleBackColor = false;
            this.btnBiletler.Click += new System.EventHandler(this.btnBiletler_Click);
            // 
            // btnOyuncular
            // 
            this.btnOyuncular.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(51)))), ((int)(((byte)(77)))));
            this.btnOyuncular.FlatAppearance.BorderSize = 0;
            this.btnOyuncular.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(82)))), ((int)(((byte)(104)))));
            this.btnOyuncular.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOyuncular.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOyuncular.ForeColor = System.Drawing.Color.White;
            this.btnOyuncular.Location = new System.Drawing.Point(20, 210);
            this.btnOyuncular.Name = "btnOyuncular";
            this.btnOyuncular.Size = new System.Drawing.Size(190, 42);
            this.btnOyuncular.TabIndex = 4;
            this.btnOyuncular.Text = "Oyuncular";
            this.btnOyuncular.UseVisualStyleBackColor = false;
            this.btnOyuncular.Click += new System.EventHandler(this.btnOyuncular_Click);
            // 
            // btnOyunlar
            // 
            this.btnOyunlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(51)))), ((int)(((byte)(77)))));
            this.btnOyunlar.FlatAppearance.BorderSize = 0;
            this.btnOyunlar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(82)))), ((int)(((byte)(104)))));
            this.btnOyunlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOyunlar.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOyunlar.ForeColor = System.Drawing.Color.White;
            this.btnOyunlar.Location = new System.Drawing.Point(20, 150);
            this.btnOyunlar.Name = "btnOyunlar";
            this.btnOyunlar.Size = new System.Drawing.Size(190, 42);
            this.btnOyunlar.TabIndex = 3;
            this.btnOyunlar.Text = "Oyunlar";
            this.btnOyunlar.UseVisualStyleBackColor = false;
            this.btnOyunlar.Click += new System.EventHandler(this.btnOyunlar_Click);
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(199)))), ((int)(((byte)(211)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(3, 54);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(230, 35);
            this.lblAltBaslik.TabIndex = 2;
            this.lblAltBaslik.Text = "Tiyatro Otomasyon Sistemi";
            this.lblAltBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBaslik
            // 
            this.lblBaslik.Font = new System.Drawing.Font("Georgia", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(0, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(230, 50);
            this.lblBaslik.TabIndex = 1;
            this.lblBaslik.Text = "PERDEARKASI";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlIcerik
            // 
            this.pnlIcerik.Controls.Add(this.dgvYaklasanEtkinlikler);
            this.pnlIcerik.Controls.Add(this.lblYaklasanEtkinlikler);
            this.pnlIcerik.Controls.Add(this.pnlToplamBilet);
            this.pnlIcerik.Controls.Add(this.pnlToplamEtkinlik);
            this.pnlIcerik.Controls.Add(this.pnlToplamOyuncu);
            this.pnlIcerik.Controls.Add(this.pnlToplamOyun);
            this.pnlIcerik.Controls.Add(this.lblAciklama);
            this.pnlIcerik.Controls.Add(this.lblHosgeldin);
            this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIcerik.Location = new System.Drawing.Point(230, 0);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Size = new System.Drawing.Size(952, 703);
            this.pnlIcerik.TabIndex = 1;
            // 
            // lblAciklama
            // 
            this.lblAciklama.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAciklama.ForeColor = System.Drawing.Color.DimGray;
            this.lblAciklama.Location = new System.Drawing.Point(43, 115);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(600, 40);
            this.lblAciklama.TabIndex = 1;
            this.lblAciklama.Text = "Tiyatro dünyanızı tek bir yerden yönetin. ";
            // 
            // lblHosgeldin
            // 
            this.lblHosgeldin.Font = new System.Drawing.Font("Georgia", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHosgeldin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblHosgeldin.Location = new System.Drawing.Point(43, 50);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(850, 60);
            this.lblHosgeldin.TabIndex = 0;
            this.lblHosgeldin.Text = "PERDEARKASI\'NA HOŞ GELDİNİZ";
            this.lblHosgeldin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlToplamOyun
            // 
            this.pnlToplamOyun.BackColor = System.Drawing.Color.White;
            this.pnlToplamOyun.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlToplamOyun.Controls.Add(this.lblOyunSayi);
            this.pnlToplamOyun.Controls.Add(this.lblOyunBaslik);
            this.pnlToplamOyun.Location = new System.Drawing.Point(43, 185);
            this.pnlToplamOyun.Name = "pnlToplamOyun";
            this.pnlToplamOyun.Size = new System.Drawing.Size(200, 120);
            this.pnlToplamOyun.TabIndex = 2;
            // 
            // lblOyunBaslik
            // 
            this.lblOyunBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOyunBaslik.ForeColor = System.Drawing.Color.DimGray;
            this.lblOyunBaslik.Location = new System.Drawing.Point(10, 10);
            this.lblOyunBaslik.Name = "lblOyunBaslik";
            this.lblOyunBaslik.Size = new System.Drawing.Size(180, 30);
            this.lblOyunBaslik.TabIndex = 0;
            this.lblOyunBaslik.Text = "TOPLAM OYUN";
            this.lblOyunBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOyunSayi
            // 
            this.lblOyunSayi.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOyunSayi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblOyunSayi.Location = new System.Drawing.Point(10, 50);
            this.lblOyunSayi.Name = "lblOyunSayi";
            this.lblOyunSayi.Size = new System.Drawing.Size(180, 55);
            this.lblOyunSayi.TabIndex = 1;
            this.lblOyunSayi.Text = "0";
            this.lblOyunSayi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlToplamOyuncu
            // 
            this.pnlToplamOyuncu.BackColor = System.Drawing.Color.White;
            this.pnlToplamOyuncu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlToplamOyuncu.Controls.Add(this.lblOyuncuSayi);
            this.pnlToplamOyuncu.Controls.Add(this.lblOyuncuBaslik);
            this.pnlToplamOyuncu.Location = new System.Drawing.Point(499, 185);
            this.pnlToplamOyuncu.Name = "pnlToplamOyuncu";
            this.pnlToplamOyuncu.Size = new System.Drawing.Size(200, 120);
            this.pnlToplamOyuncu.TabIndex = 3;
            // 
            // lblOyuncuSayi
            // 
            this.lblOyuncuSayi.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOyuncuSayi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblOyuncuSayi.Location = new System.Drawing.Point(10, 50);
            this.lblOyuncuSayi.Name = "lblOyuncuSayi";
            this.lblOyuncuSayi.Size = new System.Drawing.Size(180, 55);
            this.lblOyuncuSayi.TabIndex = 1;
            this.lblOyuncuSayi.Text = "0";
            this.lblOyuncuSayi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOyuncuBaslik
            // 
            this.lblOyuncuBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOyuncuBaslik.ForeColor = System.Drawing.Color.DimGray;
            this.lblOyuncuBaslik.Location = new System.Drawing.Point(10, 10);
            this.lblOyuncuBaslik.Name = "lblOyuncuBaslik";
            this.lblOyuncuBaslik.Size = new System.Drawing.Size(180, 30);
            this.lblOyuncuBaslik.TabIndex = 0;
            this.lblOyuncuBaslik.Text = "TOPLAM OYUNCU";
            this.lblOyuncuBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlToplamEtkinlik
            // 
            this.pnlToplamEtkinlik.BackColor = System.Drawing.Color.White;
            this.pnlToplamEtkinlik.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlToplamEtkinlik.Controls.Add(this.lblEtkinlikSayi);
            this.pnlToplamEtkinlik.Controls.Add(this.lblEtkinlikBaslik);
            this.pnlToplamEtkinlik.Location = new System.Drawing.Point(271, 185);
            this.pnlToplamEtkinlik.Name = "pnlToplamEtkinlik";
            this.pnlToplamEtkinlik.Size = new System.Drawing.Size(200, 120);
            this.pnlToplamEtkinlik.TabIndex = 4;
            // 
            // lblEtkinlikSayi
            // 
            this.lblEtkinlikSayi.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEtkinlikSayi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblEtkinlikSayi.Location = new System.Drawing.Point(10, 50);
            this.lblEtkinlikSayi.Name = "lblEtkinlikSayi";
            this.lblEtkinlikSayi.Size = new System.Drawing.Size(180, 55);
            this.lblEtkinlikSayi.TabIndex = 1;
            this.lblEtkinlikSayi.Text = "0";
            this.lblEtkinlikSayi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEtkinlikBaslik
            // 
            this.lblEtkinlikBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEtkinlikBaslik.ForeColor = System.Drawing.Color.DimGray;
            this.lblEtkinlikBaslik.Location = new System.Drawing.Point(10, 10);
            this.lblEtkinlikBaslik.Name = "lblEtkinlikBaslik";
            this.lblEtkinlikBaslik.Size = new System.Drawing.Size(180, 30);
            this.lblEtkinlikBaslik.TabIndex = 0;
            this.lblEtkinlikBaslik.Text = "TOPLAM ETKİNLİK";
            this.lblEtkinlikBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlToplamBilet
            // 
            this.pnlToplamBilet.BackColor = System.Drawing.Color.White;
            this.pnlToplamBilet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlToplamBilet.Controls.Add(this.lblBiletSayi);
            this.pnlToplamBilet.Controls.Add(this.lblBiletBaslik);
            this.pnlToplamBilet.Location = new System.Drawing.Point(727, 185);
            this.pnlToplamBilet.Name = "pnlToplamBilet";
            this.pnlToplamBilet.Size = new System.Drawing.Size(200, 120);
            this.pnlToplamBilet.TabIndex = 5;
            // 
            // lblBiletSayi
            // 
            this.lblBiletSayi.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBiletSayi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblBiletSayi.Location = new System.Drawing.Point(10, 50);
            this.lblBiletSayi.Name = "lblBiletSayi";
            this.lblBiletSayi.Size = new System.Drawing.Size(180, 55);
            this.lblBiletSayi.TabIndex = 1;
            this.lblBiletSayi.Text = "0";
            this.lblBiletSayi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBiletBaslik
            // 
            this.lblBiletBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBiletBaslik.ForeColor = System.Drawing.Color.DimGray;
            this.lblBiletBaslik.Location = new System.Drawing.Point(10, 10);
            this.lblBiletBaslik.Name = "lblBiletBaslik";
            this.lblBiletBaslik.Size = new System.Drawing.Size(180, 30);
            this.lblBiletBaslik.TabIndex = 0;
            this.lblBiletBaslik.Text = "TOPLAM BİLET";
            this.lblBiletBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblYaklasanEtkinlikler
            // 
            this.lblYaklasanEtkinlikler.AutoSize = true;
            this.lblYaklasanEtkinlikler.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblYaklasanEtkinlikler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblYaklasanEtkinlikler.Location = new System.Drawing.Point(43, 336);
            this.lblYaklasanEtkinlikler.Name = "lblYaklasanEtkinlikler";
            this.lblYaklasanEtkinlikler.Size = new System.Drawing.Size(277, 31);
            this.lblYaklasanEtkinlikler.TabIndex = 6;
            this.lblYaklasanEtkinlikler.Text = "YAKLAŞAN ETKİNLİKLER";
            // 
            // dgvYaklasanEtkinlikler
            // 
            this.dgvYaklasanEtkinlikler.AllowUserToAddRows = false;
            this.dgvYaklasanEtkinlikler.AllowUserToDeleteRows = false;
            this.dgvYaklasanEtkinlikler.AllowUserToResizeRows = false;
            this.dgvYaklasanEtkinlikler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvYaklasanEtkinlikler.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvYaklasanEtkinlikler.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvYaklasanEtkinlikler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvYaklasanEtkinlikler.ColumnHeadersHeight = 40;
            this.dgvYaklasanEtkinlikler.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOyunAdi,
            this.colSalonAdi,
            this.colTarih,
            this.colBiletFiyati});
            this.dgvYaklasanEtkinlikler.EnableHeadersVisualStyles = false;
            this.dgvYaklasanEtkinlikler.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvYaklasanEtkinlikler.Location = new System.Drawing.Point(43, 389);
            this.dgvYaklasanEtkinlikler.Name = "dgvYaklasanEtkinlikler";
            this.dgvYaklasanEtkinlikler.ReadOnly = true;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(213)))), ((int)(((byte)(221)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvYaklasanEtkinlikler.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvYaklasanEtkinlikler.RowHeadersVisible = false;
            this.dgvYaklasanEtkinlikler.RowHeadersWidth = 51;
            this.dgvYaklasanEtkinlikler.RowTemplate.Height = 35;
            this.dgvYaklasanEtkinlikler.Size = new System.Drawing.Size(884, 250);
            this.dgvYaklasanEtkinlikler.TabIndex = 7;
            // 
            // colOyunAdi
            // 
            this.colOyunAdi.FillWeight = 40F;
            this.colOyunAdi.HeaderText = "Oyun Adı";
            this.colOyunAdi.MinimumWidth = 6;
            this.colOyunAdi.Name = "colOyunAdi";
            this.colOyunAdi.ReadOnly = true;
            // 
            // colSalonAdi
            // 
            this.colSalonAdi.FillWeight = 20F;
            this.colSalonAdi.HeaderText = "Salon";
            this.colSalonAdi.MinimumWidth = 6;
            this.colSalonAdi.Name = "colSalonAdi";
            this.colSalonAdi.ReadOnly = true;
            // 
            // colTarih
            // 
            this.colTarih.FillWeight = 20F;
            this.colTarih.HeaderText = "Etkinlik Tarihi";
            this.colTarih.MinimumWidth = 6;
            this.colTarih.Name = "colTarih";
            this.colTarih.ReadOnly = true;
            // 
            // colBiletFiyati
            // 
            this.colBiletFiyati.FillWeight = 20F;
            this.colBiletFiyati.HeaderText = "Bilet Fiyatı";
            this.colBiletFiyati.MinimumWidth = 6;
            this.colBiletFiyati.Name = "colBiletFiyati";
            this.colBiletFiyati.ReadOnly = true;
            // 
            // lblSurum
            // 
            this.lblSurum.AutoSize = true;
            this.lblSurum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSurum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(199)))), ((int)(((byte)(211)))));
            this.lblSurum.Location = new System.Drawing.Point(11, 626);
            this.lblSurum.Name = "lblSurum";
            this.lblSurum.Size = new System.Drawing.Size(144, 20);
            this.lblSurum.TabIndex = 9;
            this.lblSurum.Text = "PERDEARKASI v1.0";
            // 
            // lblAltBilgi
            // 
            this.lblAltBilgi.AutoSize = true;
            this.lblAltBilgi.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAltBilgi.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblAltBilgi.Location = new System.Drawing.Point(12, 654);
            this.lblAltBilgi.Name = "lblAltBilgi";
            this.lblAltBilgi.Size = new System.Drawing.Size(191, 17);
            this.lblAltBilgi.TabIndex = 10;
            this.lblAltBilgi.Text = "Tiyatro tutkusuyla geliştirildi 🎭";
            // 
            // pnlAyirac
            // 
            this.pnlAyirac.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(82)))), ((int)(((byte)(104)))));
            this.pnlAyirac.Location = new System.Drawing.Point(12, 614);
            this.pnlAyirac.Name = "pnlAyirac";
            this.pnlAyirac.Size = new System.Drawing.Size(190, 2);
            this.pnlAyirac.TabIndex = 11;
            // 
            // frmAnaSayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1182, 703);
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.pnlMenu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmAnaSayfa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PERDEARKASI - Tiyatro Otomasyonu";
            this.pnlMenu.ResumeLayout(false);
            this.pnlMenu.PerformLayout();
            this.pnlIcerik.ResumeLayout(false);
            this.pnlIcerik.PerformLayout();
            this.pnlToplamOyun.ResumeLayout(false);
            this.pnlToplamOyuncu.ResumeLayout(false);
            this.pnlToplamEtkinlik.ResumeLayout(false);
            this.pnlToplamBilet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvYaklasanEtkinlikler)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Button btnOyunlar;
        private System.Windows.Forms.Button btnRaporlar;
        private System.Windows.Forms.Button btnSalonlar;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnSeyirciler;
        private System.Windows.Forms.Button btnEtkinlikler;
        private System.Windows.Forms.Button btnBiletler;
        private System.Windows.Forms.Button btnOyuncular;
        private System.Windows.Forms.Panel pnlIcerik;
        private System.Windows.Forms.Label lblHosgeldin;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.Panel pnlToplamOyun;
        private System.Windows.Forms.Label lblOyunBaslik;
        private System.Windows.Forms.Label lblOyunSayi;
        private System.Windows.Forms.Panel pnlToplamEtkinlik;
        private System.Windows.Forms.Label lblEtkinlikSayi;
        private System.Windows.Forms.Label lblEtkinlikBaslik;
        private System.Windows.Forms.Panel pnlToplamOyuncu;
        private System.Windows.Forms.Label lblOyuncuSayi;
        private System.Windows.Forms.Label lblOyuncuBaslik;
        private System.Windows.Forms.Panel pnlToplamBilet;
        private System.Windows.Forms.Label lblBiletSayi;
        private System.Windows.Forms.Label lblBiletBaslik;
        private System.Windows.Forms.Label lblYaklasanEtkinlikler;
        private System.Windows.Forms.DataGridView dgvYaklasanEtkinlikler;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOyunAdi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalonAdi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTarih;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBiletFiyati;
        private System.Windows.Forms.Label lblAltBilgi;
        private System.Windows.Forms.Label lblSurum;
        private System.Windows.Forms.Panel pnlAyirac;
    }
}

