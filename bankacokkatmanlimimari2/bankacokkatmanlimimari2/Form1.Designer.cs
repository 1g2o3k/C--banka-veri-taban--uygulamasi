namespace bankacokkatmanlimimari2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private ComboBox cmbGonMust;
        private ComboBox cmbAlMust;
        private ComboBox cmbGonHesap;
        private ComboBox cmbAlHesap;
        private ComboBox cmbIslemTuru;
        private TextBox txtTutar;
        private Button btnHesabaAktar;
        private Button btnHesapHareketListele;
        private Button btnTariheGoreListele;
        private DataGridView dgvHareketler;
        private DateTimePicker dtpBaslangic;
        private DateTimePicker dtpBitis;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            cmbGonMust = new ComboBox();
            cmbAlMust = new ComboBox();
            cmbGonHesap = new ComboBox();
            cmbAlHesap = new ComboBox();
            cmbIslemTuru = new ComboBox();
            txtTutar = new TextBox();
            btnHesabaAktar = new Button();
            btnHesapHareketListele = new Button();
            btnTariheGoreListele = new Button();
            dgvHareketler = new DataGridView();
            dtpBaslangic = new DateTimePicker();
            dtpBitis = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvHareketler).BeginInit();
            SuspendLayout();
            // 
            // cmbGonMust
            // 
            cmbGonMust.FormattingEnabled = true;
            cmbGonMust.Location = new Point(156, 20);
            cmbGonMust.Name = "cmbGonMust";
            cmbGonMust.Size = new Size(150, 28);
            cmbGonMust.TabIndex = 0;
            cmbGonMust.SelectedIndexChanged += cmbGonMust_SelectedIndexChanged;
            // 
            // cmbAlMust
            // 
            cmbAlMust.FormattingEnabled = true;
            cmbAlMust.Location = new Point(156, 60);
            cmbAlMust.Name = "cmbAlMust";
            cmbAlMust.Size = new Size(150, 28);
            cmbAlMust.TabIndex = 1;
            cmbAlMust.SelectedIndexChanged += cmbAlMust_SelectedIndexChanged;
            // 
            // cmbGonHesap
            // 
            cmbGonHesap.FormattingEnabled = true;
            cmbGonHesap.Location = new Point(156, 100);
            cmbGonHesap.Name = "cmbGonHesap";
            cmbGonHesap.Size = new Size(150, 28);
            cmbGonHesap.TabIndex = 2;
            // 
            // cmbAlHesap
            // 
            cmbAlHesap.FormattingEnabled = true;
            cmbAlHesap.Location = new Point(156, 140);
            cmbAlHesap.Name = "cmbAlHesap";
            cmbAlHesap.Size = new Size(150, 28);
            cmbAlHesap.TabIndex = 3;
            // 
            // cmbIslemTuru
            // 
            cmbIslemTuru.FormattingEnabled = true;
            cmbIslemTuru.Location = new Point(156, 180);
            cmbIslemTuru.Name = "cmbIslemTuru";
            cmbIslemTuru.Size = new Size(150, 28);
            cmbIslemTuru.TabIndex = 4;
            // 
            // txtTutar
            // 
            txtTutar.Location = new Point(156, 220);
            txtTutar.Name = "txtTutar";
            txtTutar.Size = new Size(150, 27);
            txtTutar.TabIndex = 5;
            // 
            // btnHesabaAktar
            // 
            btnHesabaAktar.Location = new Point(156, 260);
            btnHesabaAktar.Name = "btnHesabaAktar";
            btnHesabaAktar.Size = new Size(150, 35);
            btnHesabaAktar.TabIndex = 6;
            btnHesabaAktar.Text = "Hesaba Aktar";
            btnHesabaAktar.UseVisualStyleBackColor = true;
            btnHesabaAktar.Click += btnHesabaAktar_Click;
            // 
            // btnHesapHareketListele
            // 
            btnHesapHareketListele.Location = new Point(156, 310);
            btnHesapHareketListele.Name = "btnHesapHareketListele";
            btnHesapHareketListele.Size = new Size(150, 35);
            btnHesapHareketListele.TabIndex = 7;
            btnHesapHareketListele.Text = "Hesap Hareket Listele";
            btnHesapHareketListele.UseVisualStyleBackColor = true;
            btnHesapHareketListele.Click += btnHesapHareketListele_Click;
            // 
            // btnTariheGoreListele
            // 
            btnTariheGoreListele.Location = new Point(606, 185);
            btnTariheGoreListele.Name = "btnTariheGoreListele";
            btnTariheGoreListele.Size = new Size(200, 35);
            btnTariheGoreListele.TabIndex = 10;
            btnTariheGoreListele.Text = "Tarihe Göre Listele";
            btnTariheGoreListele.UseVisualStyleBackColor = true;
            btnTariheGoreListele.Click += btnTariheGoreListele_Click;
            // 
            // dgvHareketler
            // 
            dgvHareketler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHareketler.Location = new Point(20, 360);
            dgvHareketler.Name = "dgvHareketler";
            dgvHareketler.RowHeadersWidth = 51;
            dgvHareketler.Size = new Size(850, 200);
            dgvHareketler.TabIndex = 11;
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.Location = new Point(606, 105);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(200, 27);
            dtpBaslangic.TabIndex = 8;
            // 
            // dtpBitis
            // 
            dtpBitis.Location = new Point(606, 145);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(200, 27);
            dtpBitis.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 23);
            label1.Name = "label1";
            label1.Size = new Size(130, 20);
            label1.TabIndex = 12;
            label1.Text = "Gönderen Müşteri:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 63);
            label2.Name = "label2";
            label2.Size = new Size(95, 20);
            label2.TabIndex = 13;
            label2.Text = "Alan Müşteri:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 103);
            label3.Name = "label3";
            label3.Size = new Size(123, 20);
            label3.TabIndex = 14;
            label3.Text = "Gönderen Hesap:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 143);
            label4.Name = "label4";
            label4.Size = new Size(88, 20);
            label4.TabIndex = 15;
            label4.Text = "Alan Hesap:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 183);
            label5.Name = "label5";
            label5.Size = new Size(80, 20);
            label5.TabIndex = 16;
            label5.Text = "İşlem Türü:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 223);
            label6.Name = "label6";
            label6.Size = new Size(46, 20);
            label6.TabIndex = 17;
            label6.Text = "Tutar:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(471, 112);
            label7.Name = "label7";
            label7.Size = new Size(114, 20);
            label7.TabIndex = 18;
            label7.Text = "Başlangıç Tarihi:";
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(506, 148);
            label8.Name = "label8";
            label8.Size = new Size(79, 20);
            label8.TabIndex = 19;
            label8.Text = "Bitiş Tarihi:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(cmbGonMust);
            Controls.Add(cmbAlMust);
            Controls.Add(cmbGonHesap);
            Controls.Add(cmbAlHesap);
            Controls.Add(cmbIslemTuru);
            Controls.Add(txtTutar);
            Controls.Add(btnHesabaAktar);
            Controls.Add(btnHesapHareketListele);
            Controls.Add(btnTariheGoreListele);
            Controls.Add(dgvHareketler);
            Controls.Add(dtpBaslangic);
            Controls.Add(dtpBitis);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label8);
            Name = "Form1";
            Text = "Banka Uygulaması";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHareketler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}