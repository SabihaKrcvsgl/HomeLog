using System.ComponentModel;
using DevExpress.XtraEditors;
using HomeLog.Data;
using HomeLog.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeLog
{
    public partial class BakimForm : XtraForm
    {
        private readonly HomeLogContext db;
        private readonly Cihaz cihaz;
        private readonly BindingList<BakimKaydi> liste;

        public BakimForm(HomeLogContext db, Cihaz cihaz)
        {
            InitializeComponent();
            Stil.Uygula(this, "Bakım Kayıtları");
            this.db = db;
            this.cihaz = cihaz;
            Text = $"Bakım Kayıtları - {cihaz.CihazAdi}";

            dtTarih.DateTime = DateTime.Today;
            spnUcret.Properties.Increment = 50;
            spnUcret.Properties.AllowMouseWheel = false;

            db.Entry(cihaz).Collection(c => c.BakimKayitlari).Load();
            liste = new BindingList<BakimKaydi>(
                cihaz.BakimKayitlari.OrderByDescending(b => b.BakimTarihi).ToList());
            gridBakim.DataSource = liste;

            var v = gridView1;
            v.Columns["BakimID"].Visible = false;
            v.Columns["CihazID"].Visible = false;
            v.Columns["Cihaz"].Visible = false;
            v.Columns["BakimTarihi"].Caption = "Tarih";
            v.Columns["Aciklama"].Caption = "Açıklama";
            v.Columns["Ucret"].Caption = "Ücret (TL)";
            v.Columns["Ucret"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            v.Columns["Ucret"].DisplayFormat.FormatString = "N2";
            v.OptionsBehavior.Editable = false;
            v.OptionsDetail.EnableMasterViewMode = false;
            v.BestFitColumns();

            btnEkle.Click += BtnEkle_Click;
            btnSil.Click += BtnSil_Click;
        }

        private void BtnEkle_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAciklama.Text))
            {
                XtraMessageBox.Show("Lütfen yapılan işlemi açıklama kutusuna yazın.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var kayit = new BakimKaydi
            {
                CihazID = cihaz.CihazID,
                BakimTarihi = dtTarih.DateTime,
                Aciklama = txtAciklama.Text.Trim(),
                Ucret = spnUcret.Value
            };
            db.BakimKayitlari.Add(kayit);
            db.SaveChanges();
            liste.Insert(0, kayit);

            txtAciklama.Text = "";
            spnUcret.Value = 0;
            gridView1.BestFitColumns();
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (gridView1.GetFocusedRow() is not BakimKaydi secili)
            {
                XtraMessageBox.Show("Lütfen silinecek bakım kaydını seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cevap = XtraMessageBox.Show("Seçili bakım kaydı silinsin mi?", "Silme onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                db.BakimKayitlari.Remove(secili);
                db.SaveChanges();
                liste.Remove(secili);
            }
        }
    }
}