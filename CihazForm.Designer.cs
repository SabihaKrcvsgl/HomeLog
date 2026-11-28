namespace HomeLog
{
    partial class CihazForm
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
            lblCihazAdi = new DevExpress.XtraEditors.LabelControl();
            txtCihazAdi = new DevExpress.XtraEditors.TextEdit();
            txtMarka = new DevExpress.XtraEditors.TextEdit();
            lblMarka = new DevExpress.XtraEditors.LabelControl();
            txtModel = new DevExpress.XtraEditors.TextEdit();
            lblModel = new DevExpress.XtraEditors.LabelControl();
            dtTarih = new DevExpress.XtraEditors.DateEdit();
            lblTarih = new DevExpress.XtraEditors.LabelControl();
            spnGaranti = new DevExpress.XtraEditors.SpinEdit();
            lblGaranti = new DevExpress.XtraEditors.LabelControl();
            lkpKategori = new DevExpress.XtraEditors.LookUpEdit();
            lblKategori = new DevExpress.XtraEditors.LabelControl();
            memNotlar = new DevExpress.XtraEditors.MemoEdit();
            this.lblNotlar = new DevExpress.XtraEditors.LabelControl();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnIptal = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtCihazAdi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtMarka.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtModel.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnGaranti.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lkpKategori.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memNotlar.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblCihazAdi
            // 
            lblCihazAdi.Appearance.ForeColor = Color.FromArgb(36, 36, 36);
            lblCihazAdi.Appearance.Options.UseForeColor = true;
            lblCihazAdi.Location = new Point(133, 1);
            lblCihazAdi.Name = "lblCihazAdi";
            lblCihazAdi.Size = new Size(44, 13);
            lblCihazAdi.TabIndex = 0;
            lblCihazAdi.Text = "Cihaz Adı";
            // 
            // txtCihazAdi
            // 
            txtCihazAdi.Location = new Point(198, -6);
            txtCihazAdi.Name = "txtCihazAdi";
            txtCihazAdi.Size = new Size(94, 28);
            txtCihazAdi.TabIndex = 1;
            // 
            // txtMarka
            // 
            txtMarka.Location = new Point(198, 28);
            txtMarka.Name = "txtMarka";
            txtMarka.Size = new Size(94, 28);
            txtMarka.TabIndex = 3;
            // 
            // lblMarka
            // 
            lblMarka.Appearance.ForeColor = Color.FromArgb(36, 36, 36);
            lblMarka.Appearance.Options.UseForeColor = true;
            lblMarka.Location = new Point(133, 35);
            lblMarka.Name = "lblMarka";
            lblMarka.Size = new Size(29, 13);
            lblMarka.TabIndex = 2;
            lblMarka.Text = "Marka";
            // 
            // txtModel
            // 
            txtModel.Location = new Point(198, 62);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(94, 28);
            txtModel.TabIndex = 5;
            // 
            // lblModel
            // 
            lblModel.Appearance.ForeColor = Color.FromArgb(36, 36, 36);
            lblModel.Appearance.Options.UseForeColor = true;
            lblModel.Location = new Point(133, 69);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(28, 13);
            lblModel.TabIndex = 4;
            lblModel.Text = "Model";
            // 
            // dtTarih
            // 
            dtTarih.EditValue = null;
            dtTarih.Location = new Point(198, 96);
            dtTarih.Name = "dtTarih";
            dtTarih.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtTarih.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtTarih.Size = new Size(100, 28);
            dtTarih.TabIndex = 6;
            // 
            // lblTarih
            // 
            lblTarih.Appearance.ForeColor = Color.FromArgb(36, 36, 36);
            lblTarih.Appearance.Options.UseForeColor = true;
            lblTarih.Location = new Point(98, 103);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(79, 13);
            lblTarih.TabIndex = 7;
            lblTarih.Text = "Satın Alma Tarihi";
            // 
            // spnGaranti
            // 
            spnGaranti.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnGaranti.Location = new Point(198, 132);
            spnGaranti.Name = "spnGaranti";
            spnGaranti.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnGaranti.Size = new Size(100, 28);
            spnGaranti.TabIndex = 8;
            // 
            // lblGaranti
            // 
            lblGaranti.Appearance.ForeColor = Color.FromArgb(36, 36, 36);
            lblGaranti.Appearance.Options.UseForeColor = true;
            lblGaranti.Location = new Point(103, 139);
            lblGaranti.Name = "lblGaranti";
            lblGaranti.Size = new Size(59, 13);
            lblGaranti.TabIndex = 9;
            lblGaranti.Text = "Garanti (Ay)";
            // 
            // lkpKategori
            // 
            lkpKategori.Location = new Point(198, 166);
            lkpKategori.Name = "lkpKategori";
            lkpKategori.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lkpKategori.Size = new Size(100, 28);
            lkpKategori.TabIndex = 10;
            // 
            // lblKategori
            // 
            lblKategori.Appearance.ForeColor = Color.FromArgb(36, 36, 36);
            lblKategori.Appearance.Options.UseForeColor = true;
            lblKategori.Location = new Point(103, 173);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(40, 13);
            lblKategori.TabIndex = 11;
            lblKategori.Text = "Kategori";
            // 
            // memNotlar
            // 
            memNotlar.Location = new Point(183, 200);
            memNotlar.Name = "memNotlar";
            memNotlar.Size = new Size(165, 82);
            memNotlar.TabIndex = 12;
            // 
            // lblNotlar
            // 
            this.lblNotlar.Appearance.ForeColor = Color.FromArgb(36, 36, 36);
            this.lblNotlar.Appearance.Options.UseForeColor = true;
            this.lblNotlar.Location = new Point(114, 237);
            this.lblNotlar.Name = "lblNotlar";
            this.lblNotlar.Size = new Size(29, 13);
            this.lblNotlar.TabIndex = 13;
            this.lblNotlar.Text = "Notlar";
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(223, 288);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(75, 23);
            btnKaydet.TabIndex = 14;
            btnKaydet.Text = "Kaydet";
            // 
            // btnIptal
            // 
            btnIptal.Location = new Point(223, 317);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(75, 23);
            btnIptal.TabIndex = 15;
            btnIptal.Text = "İptal";
            // 
            // CihazForm
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 448);
            Controls.Add(btnIptal);
            Controls.Add(btnKaydet);
            Controls.Add(this.lblNotlar);
            Controls.Add(memNotlar);
            Controls.Add(lblKategori);
            Controls.Add(lkpKategori);
            Controls.Add(lblGaranti);
            Controls.Add(spnGaranti);
            Controls.Add(lblTarih);
            Controls.Add(dtTarih);
            Controls.Add(txtModel);
            Controls.Add(lblModel);
            Controls.Add(txtMarka);
            Controls.Add(lblMarka);
            Controls.Add(txtCihazAdi);
            Controls.Add(lblCihazAdi);
            Name = "CihazForm";
            Text = "Cihaz Bilgileri";
            ((System.ComponentModel.ISupportInitialize)txtCihazAdi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtMarka.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtModel.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnGaranti.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lkpKategori.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memNotlar.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblCihazAdi;
        private DevExpress.XtraEditors.TextEdit txtCihazAdi;
        private DevExpress.XtraEditors.TextEdit txtMarka;
        private DevExpress.XtraEditors.LabelControl lblMarka;
        private DevExpress.XtraEditors.TextEdit txtModel;
        private DevExpress.XtraEditors.LabelControl lblModel;
        private DevExpress.XtraEditors.DateEdit dtTarih;
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private DevExpress.XtraEditors.SpinEdit spnGaranti;
        private DevExpress.XtraEditors.LabelControl lblGaranti;
        private DevExpress.XtraEditors.LookUpEdit lkpKategori;
        private DevExpress.XtraEditors.LabelControl lblKategori;
        private DevExpress.XtraEditors.MemoEdit memNotlar;
        private DevExpress.XtraEditors.LabelControl lblNotlar;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
    }
}