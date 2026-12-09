namespace HomeLog
{
    partial class ArizaForm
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
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            btnOneriAl = new DevExpress.XtraEditors.SimpleButton();
            lblSonuc = new DevExpress.XtraEditors.LabelControl();
            memSorun = new DevExpress.XtraEditors.MemoEdit();
            memOneri = new DevExpress.XtraEditors.MemoEdit();
            ((System.ComponentModel.ISupportInitialize)memSorun.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memOneri.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.Location = new Point(232, 12);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(92, 13);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Arızayı kısaca yazın";
            lblBaslik.Click += lblBaslik_Click;
            // 
            // btnOneriAl
            // 
            btnOneriAl.Location = new Point(249, 139);
            btnOneriAl.Name = "btnOneriAl";
            btnOneriAl.Size = new Size(75, 23);
            btnOneriAl.TabIndex = 2;
            btnOneriAl.Text = "Öneri Al";
            // 
            // lblSonuc
            // 
            lblSonuc.Location = new Point(274, 191);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(26, 13);
            lblSonuc.TabIndex = 3;
            lblSonuc.Text = "Öneri";
            lblSonuc.Click += lblSonuc_Click;
            // 
            // memSorun
            // 
            memSorun.Location = new Point(197, 31);
            memSorun.Name = "memSorun";
            memSorun.Size = new Size(186, 102);
            memSorun.TabIndex = 4;
            // 
            // memOneri
            // 
            memOneri.Location = new Point(197, 210);
            memOneri.Name = "memOneri";
            memOneri.Size = new Size(186, 111);
            memOneri.TabIndex = 5;
            // 
            // ArizaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(memOneri);
            Controls.Add(memSorun);
            Controls.Add(lblSonuc);
            Controls.Add(btnOneriAl);
            Controls.Add(lblBaslik);
            Name = "ArizaForm";
            Text = "Arıza Danışmanı";
            ((System.ComponentModel.ISupportInitialize)memSorun.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memOneri.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.SimpleButton btnOneriAl;
        private DevExpress.XtraEditors.LabelControl lblSonuc;
        private DevExpress.XtraEditors.MemoEdit memSorun;
        private DevExpress.XtraEditors.MemoEdit memOneri;
    }
}