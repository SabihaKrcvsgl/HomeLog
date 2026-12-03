namespace HomeLog
{
    partial class BakimForm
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
            pnlUst = new DevExpress.XtraEditors.PanelControl();
            spnUcret = new DevExpress.XtraEditors.SpinEdit();
            dtTarih = new DevExpress.XtraEditors.DateEdit();
            txtAciklama = new DevExpress.XtraEditors.TextEdit();
            lblTarih = new DevExpress.XtraEditors.LabelControl();
            lblUcret = new DevExpress.XtraEditors.LabelControl();
            lblAciklama = new DevExpress.XtraEditors.LabelControl();
            gridBakim = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            btnEkle = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)spnUcret.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridBakim).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.Controls.Add(btnSil);
            pnlUst.Controls.Add(btnEkle);
            pnlUst.Controls.Add(spnUcret);
            pnlUst.Controls.Add(dtTarih);
            pnlUst.Controls.Add(txtAciklama);
            pnlUst.Controls.Add(lblTarih);
            pnlUst.Controls.Add(lblUcret);
            pnlUst.Controls.Add(lblAciklama);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(800, 141);
            pnlUst.TabIndex = 0;
            // 
            // spnUcret
            // 
            spnUcret.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnUcret.Location = new Point(139, 104);
            spnUcret.Name = "spnUcret";
            spnUcret.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnUcret.Size = new Size(100, 28);
            spnUcret.TabIndex = 7;
            // 
            // dtTarih
            // 
            dtTarih.EditValue = null;
            dtTarih.Location = new Point(139, 12);
            dtTarih.Name = "dtTarih";
            dtTarih.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtTarih.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtTarih.Size = new Size(100, 28);
            dtTarih.TabIndex = 3;
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(139, 58);
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Size = new Size(100, 28);
            txtAciklama.TabIndex = 6;
            // 
            // lblTarih
            // 
            lblTarih.Location = new Point(89, 19);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(24, 13);
            lblTarih.TabIndex = 2;
            lblTarih.Text = "Tarih";
            // 
            // lblUcret
            // 
            lblUcret.Location = new Point(65, 101);
            lblUcret.Name = "lblUcret";
            lblUcret.Size = new Size(48, 13);
            lblUcret.TabIndex = 5;
            lblUcret.Text = "Ücret (TL)";
            // 
            // lblAciklama
            // 
            lblAciklama.Location = new Point(72, 65);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(41, 13);
            lblAciklama.TabIndex = 4;
            lblAciklama.Text = "Açıklama";
            // 
            // gridBakim
            // 
            gridBakim.Dock = DockStyle.Fill;
            gridBakim.Location = new Point(0, 141);
            gridBakim.MainView = gridView1;
            gridBakim.Name = "gridBakim";
            gridBakim.Size = new Size(800, 307);
            gridBakim.TabIndex = 1;
            gridBakim.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.GridControl = gridBakim;
            gridView1.Name = "gridView1";
            // 
            // simpleButton1
            // 
            btnEkle.Location = new Point(329, 19);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(75, 23);
            btnEkle.TabIndex = 8;
            btnEkle.Text = "Ekle";
            // 
            // btnSil
            // 
            btnSil.Location = new Point(329, 63);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(75, 23);
            btnSil.TabIndex = 9;
            btnSil.Text = "Seçileni Sil";
            // 
            // BakimForm
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 448);
            Controls.Add(gridBakim);
            Controls.Add(pnlUst);
            Name = "BakimForm";
            Text = "BakimForm";
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)spnUcret.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridBakim).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraGrid.GridControl gridBakim;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private DevExpress.XtraEditors.DateEdit dtTarih;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.LabelControl lblUcret;
        private DevExpress.XtraEditors.TextEdit txtAciklama;
        private DevExpress.XtraEditors.SpinEdit spnUcret;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnEkle;
    }
}