namespace HomeLog
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DevExpress.XtraGrid.GridLevelNode gridLevelNode1 = new DevExpress.XtraGrid.GridLevelNode();
            gridControl1 = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            panelControl1 = new DevExpress.XtraEditors.PanelControl();
            btnAriza = new DevExpress.XtraEditors.SimpleButton();
            btnBakim = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            btnYeni = new DevExpress.XtraEditors.SimpleButton();
            lblOzet = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)panelControl1).BeginInit();
            panelControl1.SuspendLayout();
            SuspendLayout();
            // 
            // gridControl1
            // 
            gridControl1.Dock = DockStyle.Fill;
            gridLevelNode1.RelationName = "Level1";
            gridControl1.LevelTree.Nodes.AddRange(new DevExpress.XtraGrid.GridLevelNode[] { gridLevelNode1 });
            gridControl1.Location = new Point(0, 26);
            gridControl1.MainView = gridView1;
            gridControl1.Name = "gridControl1";
            gridControl1.Size = new Size(800, 382);
            gridControl1.TabIndex = 0;
            gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            gridControl1.Click += gridControl1_Click;
            // 
            // gridView1
            // 
            gridView1.GridControl = gridControl1;
            gridView1.Name = "gridView1";
            // 
            // panelControl1
            // 
            panelControl1.Controls.Add(btnAriza);
            panelControl1.Controls.Add(btnBakim);
            panelControl1.Controls.Add(btnSil);
            panelControl1.Controls.Add(btnDuzenle);
            panelControl1.Controls.Add(btnYeni);
            panelControl1.Dock = DockStyle.Top;
            panelControl1.Location = new Point(0, 0);
            panelControl1.Name = "panelControl1";
            panelControl1.Size = new Size(800, 26);
            panelControl1.TabIndex = 1;
            // 
            // btnAriza
            // 
            btnAriza.Location = new Point(448, 0);
            btnAriza.Name = "btnAriza";
            btnAriza.Size = new Size(91, 23);
            btnAriza.TabIndex = 4;
            btnAriza.Text = "Arıza Danışmanı";
            btnAriza.Click += btnAriza_Click;
            // 
            // btnBakim
            // 
            btnBakim.Location = new Point(351, 0);
            btnBakim.Name = "btnBakim";
            btnBakim.Size = new Size(75, 23);
            btnBakim.TabIndex = 3;
            btnBakim.Text = "Bakım Kayıtları";
            // 
            // btnSil
            // 
            btnSil.Location = new Point(260, 0);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(75, 23);
            btnSil.TabIndex = 2;
            btnSil.Text = "Sil";
            // 
            // btnDuzenle
            // 
            btnDuzenle.Location = new Point(170, 0);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(75, 23);
            btnDuzenle.TabIndex = 1;
            btnDuzenle.Text = "Düzenle";
            // 
            // btnYeni
            // 
            btnYeni.Location = new Point(80, 0);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(75, 23);
            btnYeni.TabIndex = 0;
            btnYeni.Text = "Yeni Cihaz";
            // 
            // lblOzet
            // 
            lblOzet.Dock = DockStyle.Bottom;
            lblOzet.Location = new Point(0, 395);
            lblOzet.Name = "lblOzet";
            lblOzet.Size = new Size(23, 13);
            lblOzet.TabIndex = 4;
            lblOzet.Text = "Özet";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 408);
            Controls.Add(lblOzet);
            Controls.Add(gridControl1);
            Controls.Add(panelControl1);
            Name = "Form1";
            Text = "HomeLog - Ev Eşyası Takibi";
            ((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)panelControl1).EndInit();
            panelControl1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnBakim;
        private DevExpress.XtraEditors.LabelControl lblOzet;
        private DevExpress.XtraEditors.SimpleButton btnAriza;
    }
}
