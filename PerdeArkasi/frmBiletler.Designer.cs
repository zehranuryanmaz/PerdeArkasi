namespace PerdeArkasi
{
    partial class frmBiletler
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
            this.pnlForm = new System.Windows.Forms.Panel();
            this.lblEtkinlik = new System.Windows.Forms.Label();
            this.cmbEtkinlik = new System.Windows.Forms.ComboBox();
            this.lblSeyirci = new System.Windows.Forms.Label();
            this.cmbSeyirci = new System.Windows.Forms.ComboBox();
            this.lblSira = new System.Windows.Forms.Label();
            this.numSira = new System.Windows.Forms.NumericUpDown();
            this.lblKoltuk = new System.Windows.Forms.Label();
            this.numKoltuk = new System.Windows.Forms.NumericUpDown();
            this.lblSatisTarihi = new System.Windows.Forms.Label();
            this.dtpSatisTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblDurum = new System.Windows.Forms.Label();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.lblIpucu = new System.Windows.Forms.Label();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnYenile = new System.Windows.Forms.Button();
            this.lblMesaj = new System.Windows.Forms.Label();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.dgvKayitlar = new System.Windows.Forms.DataGridView();
            this.pnlLog = new System.Windows.Forms.Panel();
            this.lblLogBaslik = new System.Windows.Forms.Label();
            this.btnLogYenile = new System.Windows.Forms.Button();
            this.dgvLoglar = new System.Windows.Forms.DataGridView();
            this.pnlBaslik.SuspendLayout();
            this.pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSira)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKoltuk)).BeginInit();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKayitlar)).BeginInit();
            this.pnlLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoglar)).BeginInit();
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
            this.pnlBaslik.Size = new System.Drawing.Size(1160, 64);
            this.pnlBaslik.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(24, 8);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(95, 30);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Biletler";
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(199)))), ((int)(((byte)(211)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(26, 38);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(620, 15);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Bilet satışlarını yönetin; ekleme ve silme işlemleri trigger ile log tablosuna yazılır.";
            // 
            // pnlForm
            // 
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.Controls.Add(this.lblEtkinlik);
            this.pnlForm.Controls.Add(this.cmbEtkinlik);
            this.pnlForm.Controls.Add(this.lblSeyirci);
            this.pnlForm.Controls.Add(this.cmbSeyirci);
            this.pnlForm.Controls.Add(this.lblSira);
            this.pnlForm.Controls.Add(this.numSira);
            this.pnlForm.Controls.Add(this.lblKoltuk);
            this.pnlForm.Controls.Add(this.numKoltuk);
            this.pnlForm.Controls.Add(this.lblSatisTarihi);
            this.pnlForm.Controls.Add(this.dtpSatisTarihi);
            this.pnlForm.Controls.Add(this.lblDurum);
            this.pnlForm.Controls.Add(this.cmbDurum);
            this.pnlForm.Controls.Add(this.lblIpucu);
            this.pnlForm.Location = new System.Drawing.Point(24, 80);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(1112, 150);
            this.pnlForm.TabIndex = 1;
            this.pnlForm.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlForm_Paint);
            // 
            // lblEtkinlik
            // 
            this.lblEtkinlik.AutoSize = true;
            this.lblEtkinlik.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEtkinlik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblEtkinlik.Location = new System.Drawing.Point(16, 12);
            this.lblEtkinlik.Name = "lblEtkinlik";
            this.lblEtkinlik.Size = new System.Drawing.Size(62, 17);
            this.lblEtkinlik.TabIndex = 0;
            this.lblEtkinlik.Text = "Etkinlik *";
            // 
            // cmbEtkinlik
            // 
            this.cmbEtkinlik.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEtkinlik.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEtkinlik.FormattingEnabled = true;
            this.cmbEtkinlik.Location = new System.Drawing.Point(16, 34);
            this.cmbEtkinlik.Name = "cmbEtkinlik";
            this.cmbEtkinlik.Size = new System.Drawing.Size(440, 25);
            this.cmbEtkinlik.TabIndex = 1;
            // 
            // lblSeyirci
            // 
            this.lblSeyirci.AutoSize = true;
            this.lblSeyirci.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeyirci.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblSeyirci.Location = new System.Drawing.Point(472, 12);
            this.lblSeyirci.Name = "lblSeyirci";
            this.lblSeyirci.Size = new System.Drawing.Size(62, 17);
            this.lblSeyirci.TabIndex = 2;
            this.lblSeyirci.Text = "Seyirci *";
            // 
            // cmbSeyirci
            // 
            this.cmbSeyirci.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSeyirci.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSeyirci.FormattingEnabled = true;
            this.cmbSeyirci.Location = new System.Drawing.Point(472, 34);
            this.cmbSeyirci.Name = "cmbSeyirci";
            this.cmbSeyirci.Size = new System.Drawing.Size(184, 25);
            this.cmbSeyirci.TabIndex = 3;
            // 
            // lblSira
            // 
            this.lblSira.AutoSize = true;
            this.lblSira.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSira.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblSira.Location = new System.Drawing.Point(668, 12);
            this.lblSira.Name = "lblSira";
            this.lblSira.Size = new System.Drawing.Size(57, 17);
            this.lblSira.TabIndex = 4;
            this.lblSira.Text = "Sıra no *";
            // 
            // numSira
            // 
            this.numSira.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numSira.Location = new System.Drawing.Point(668, 34);
            this.numSira.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.numSira.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSira.Name = "numSira";
            this.numSira.Size = new System.Drawing.Size(80, 25);
            this.numSira.TabIndex = 5;
            this.numSira.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.numSira.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblKoltuk
            // 
            this.lblKoltuk.AutoSize = true;
            this.lblKoltuk.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKoltuk.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblKoltuk.Location = new System.Drawing.Point(764, 12);
            this.lblKoltuk.Name = "lblKoltuk";
            this.lblKoltuk.Size = new System.Drawing.Size(77, 17);
            this.lblKoltuk.TabIndex = 6;
            this.lblKoltuk.Text = "Koltuk no *";
            // 
            // numKoltuk
            // 
            this.numKoltuk.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numKoltuk.Location = new System.Drawing.Point(764, 34);
            this.numKoltuk.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.numKoltuk.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numKoltuk.Name = "numKoltuk";
            this.numKoltuk.Size = new System.Drawing.Size(80, 25);
            this.numKoltuk.TabIndex = 7;
            this.numKoltuk.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.numKoltuk.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblSatisTarihi
            // 
            this.lblSatisTarihi.AutoSize = true;
            this.lblSatisTarihi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSatisTarihi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblSatisTarihi.Location = new System.Drawing.Point(880, 12);
            this.lblSatisTarihi.Name = "lblSatisTarihi";
            this.lblSatisTarihi.Size = new System.Drawing.Size(85, 17);
            this.lblSatisTarihi.TabIndex = 8;
            this.lblSatisTarihi.Text = "Satış tarihi *";
            // 
            // dtpSatisTarihi
            // 
            this.dtpSatisTarihi.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpSatisTarihi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpSatisTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSatisTarihi.Location = new System.Drawing.Point(880, 34);
            this.dtpSatisTarihi.Name = "dtpSatisTarihi";
            this.dtpSatisTarihi.ShowUpDown = true;
            this.dtpSatisTarihi.Size = new System.Drawing.Size(216, 25);
            this.dtpSatisTarihi.TabIndex = 9;
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDurum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblDurum.Location = new System.Drawing.Point(16, 78);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(55, 17);
            this.lblDurum.TabIndex = 10;
            this.lblDurum.Text = "Durum *";
            // 
            // cmbDurum
            // 
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDurum.FormattingEnabled = true;
            this.cmbDurum.Items.AddRange(new object[] {
            "Satıldı",
            "Rezerve",
            "İptal"});
            this.cmbDurum.Location = new System.Drawing.Point(16, 100);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(200, 25);
            this.cmbDurum.TabIndex = 11;
            // 
            // lblIpucu
            // 
            this.lblIpucu.AutoSize = true;
            this.lblIpucu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIpucu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(120)))), ((int)(((byte)(115)))));
            this.lblIpucu.Location = new System.Drawing.Point(232, 103);
            this.lblIpucu.Name = "lblIpucu";
            this.lblIpucu.Size = new System.Drawing.Size(760, 15);
            this.lblIpucu.TabIndex = 12;
            this.lblIpucu.Text = "Etkinlik ve seyirci zorunludur. Bilet eklenince trg_BiletSatisLogu, silinince trg_BiletSilmeLogu otomatik çalışır.";
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(12)))), ((int)(((byte)(32)))));
            this.btnEkle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(51)))), ((int)(((byte)(77)))));
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(24, 246);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(120, 42);
            this.btnEkle.TabIndex = 2;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(51)))), ((int)(((byte)(77)))));
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(12)))), ((int)(((byte)(32)))));
            this.btnGuncelle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(82)))), ((int)(((byte)(104)))));
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(156, 246);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(120, 42);
            this.btnGuncelle.TabIndex = 3;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(38)))), ((int)(((byte)(49)))));
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(24)))), ((int)(((byte)(32)))));
            this.btnSil.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(55)))), ((int)(((byte)(68)))));
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(288, 246);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(100, 42);
            this.btnSil.TabIndex = 4;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.BackColor = System.Drawing.Color.White;
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.btnTemizle.FlatAppearance.BorderSize = 1;
            this.btnTemizle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTemizle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.btnTemizle.Location = new System.Drawing.Point(400, 246);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(100, 42);
            this.btnTemizle.TabIndex = 5;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // btnYenile
            // 
            this.btnYenile.BackColor = System.Drawing.Color.White;
            this.btnYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYenile.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.btnYenile.FlatAppearance.BorderSize = 1;
            this.btnYenile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.btnYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYenile.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnYenile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.btnYenile.Location = new System.Drawing.Point(512, 246);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(100, 42);
            this.btnYenile.TabIndex = 6;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = false;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // lblMesaj
            // 
            this.lblMesaj.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMesaj.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(110)))), ((int)(((byte)(105)))));
            this.lblMesaj.Location = new System.Drawing.Point(624, 255);
            this.lblMesaj.Name = "lblMesaj";
            this.lblMesaj.Size = new System.Drawing.Size(512, 24);
            this.lblMesaj.TabIndex = 7;
            this.lblMesaj.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlGrid
            // 
            this.pnlGrid.BackColor = System.Drawing.Color.White;
            this.pnlGrid.Controls.Add(this.dgvKayitlar);
            this.pnlGrid.Location = new System.Drawing.Point(24, 304);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(12);
            this.pnlGrid.Size = new System.Drawing.Size(1112, 200);
            this.pnlGrid.TabIndex = 8;
            this.pnlGrid.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlGrid_Paint);
            // 
            // dgvKayitlar
            // 
            this.dgvKayitlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKayitlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKayitlar.Location = new System.Drawing.Point(12, 12);
            this.dgvKayitlar.Name = "dgvKayitlar";
            this.dgvKayitlar.Size = new System.Drawing.Size(1088, 176);
            this.dgvKayitlar.TabIndex = 0;
            this.dgvKayitlar.CurrentCellChanged += new System.EventHandler(this.dgvKayitlar_CurrentCellChanged);
            // 
            // pnlLog
            // 
            this.pnlLog.BackColor = System.Drawing.Color.White;
            this.pnlLog.Controls.Add(this.lblLogBaslik);
            this.pnlLog.Controls.Add(this.btnLogYenile);
            this.pnlLog.Controls.Add(this.dgvLoglar);
            this.pnlLog.Location = new System.Drawing.Point(24, 540);
            this.pnlLog.Name = "pnlLog";
            this.pnlLog.Size = new System.Drawing.Size(1112, 216);
            this.pnlLog.TabIndex = 9;
            this.pnlLog.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLog_Paint);
            // 
            // lblLogBaslik
            // 
            this.lblLogBaslik.AutoSize = true;
            this.lblLogBaslik.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.lblLogBaslik.Location = new System.Drawing.Point(16, 12);
            this.lblLogBaslik.Name = "lblLogBaslik";
            this.lblLogBaslik.Size = new System.Drawing.Size(330, 19);
            this.lblLogBaslik.TabIndex = 0;
            this.lblLogBaslik.Text = "BiletSatisLoglari - Trigger Kayıtları";
            // 
            // btnLogYenile
            // 
            this.btnLogYenile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(21)))), ((int)(((byte)(47)))));
            this.btnLogYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogYenile.FlatAppearance.BorderSize = 0;
            this.btnLogYenile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(51)))), ((int)(((byte)(77)))));
            this.btnLogYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogYenile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogYenile.ForeColor = System.Drawing.Color.White;
            this.btnLogYenile.Location = new System.Drawing.Point(944, 8);
            this.btnLogYenile.Name = "btnLogYenile";
            this.btnLogYenile.Size = new System.Drawing.Size(152, 30);
            this.btnLogYenile.TabIndex = 1;
            this.btnLogYenile.Text = "Logları Yenile";
            this.btnLogYenile.UseVisualStyleBackColor = false;
            this.btnLogYenile.Click += new System.EventHandler(this.btnLogYenile_Click);
            // 
            // dgvLoglar
            // 
            this.dgvLoglar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLoglar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoglar.Location = new System.Drawing.Point(12, 46);
            this.dgvLoglar.Name = "dgvLoglar";
            this.dgvLoglar.Size = new System.Drawing.Size(1088, 158);
            this.dgvLoglar.TabIndex = 2;
            // 
            // frmBiletler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(233)))), ((int)(((byte)(218)))));
            this.ClientSize = new System.Drawing.Size(1160, 780);
            this.Controls.Add(this.pnlLog);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.lblMesaj);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.pnlBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmBiletler";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "PERDEARKASI - Biletler";
            this.pnlBaslik.ResumeLayout(false);
            this.pnlBaslik.PerformLayout();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSira)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKoltuk)).EndInit();
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKayitlar)).EndInit();
            this.pnlLog.ResumeLayout(false);
            this.pnlLog.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoglar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBaslik;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblEtkinlik;
        private System.Windows.Forms.ComboBox cmbEtkinlik;
        private System.Windows.Forms.Label lblSeyirci;
        private System.Windows.Forms.ComboBox cmbSeyirci;
        private System.Windows.Forms.Label lblSira;
        private System.Windows.Forms.NumericUpDown numSira;
        private System.Windows.Forms.Label lblKoltuk;
        private System.Windows.Forms.NumericUpDown numKoltuk;
        private System.Windows.Forms.Label lblSatisTarihi;
        private System.Windows.Forms.DateTimePicker dtpSatisTarihi;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.Label lblIpucu;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Label lblMesaj;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.DataGridView dgvKayitlar;
        private System.Windows.Forms.Panel pnlLog;
        private System.Windows.Forms.Label lblLogBaslik;
        private System.Windows.Forms.Button btnLogYenile;
        private System.Windows.Forms.DataGridView dgvLoglar;
    }
}
