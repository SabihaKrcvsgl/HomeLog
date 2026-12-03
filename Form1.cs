using DevExpress.XtraEditors;
using HomeLog.Data;
using HomeLog.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeLog
{
    public partial class Form1 : XtraForm
    {
        private readonly HomeLogContext db = new();

        public Form1()
        {
            InitializeComponent();
            db.Database.EnsureCreated();
            db.Cihazlar.Include(c => c.Kategori).Load();
            gridControl1.DataSource = db.Cihazlar.Local.ToBindingList();

            var v = gridView1;
            v.Columns["CihazID"].Visible = false;
            v.Columns["KategoriID"].Visible = false;
            v.Columns["Kategori"].Visible = false;

            v.Columns["CihazAdi"].Caption = "Cihaz Adı";
            v.Columns["SatinAlmaTarihi"].Caption = "Satın Alma";
            v.Columns["GarantiSuresiAy"].Caption = "Garanti (Ay)";
            v.Columns["GarantiBitisTarihi"].Caption = "Garanti Bitiş";
            v.Columns["GarantiDevamEdiyor"].Caption = "Garanti Sürüyor mu?";
            v.Columns["KategoriAdi"].Caption = "Kategori";
            v.Columns["KategoriAdi"].VisibleIndex = 3;

            v.OptionsBehavior.Editable = false;
            v.OptionsDetail.EnableMasterViewMode = false;
            v.OptionsView.ColumnAutoWidth = false;
            v.BestFitColumns();

            btnYeni.Click += BtnYeni_Click;
            btnSil.Click += BtnSil_Click;
            btnDuzenle.Click += BtnDuzenle_Click;
            btnBakim.Click += BtnBakim_Click;
        }

        private void BtnDuzenle_Click(object? sender, EventArgs e)
        {
            if (gridView1.GetFocusedRow() is not Cihaz secili)
            {
                XtraMessageBox.Show("Lütfen düzenlenecek cihazı seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var kategoriler = db.Kategoriler.ToList();
            using var form = new CihazForm(kategoriler, secili);

            if (form.ShowDialog() == DialogResult.OK)
            {
                db.SaveChanges();
                gridView1.RefreshData();
            }
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (gridView1.GetFocusedRow() is not Cihaz secili)
            {
                XtraMessageBox.Show("Lütfen silinecek cihazı seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cevap = XtraMessageBox.Show(
                $"'{secili.CihazAdi}' silinsin mi?\nBu cihazın bakım kayıtları da silinir.",
                "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                db.Cihazlar.Remove(secili);
                db.SaveChanges();
            }
        }
        private void BtnYeni_Click(object? sender, EventArgs e)
        {
            var kategoriler = db.Kategoriler.ToList();
            using var form = new CihazForm(kategoriler);

            if (form.ShowDialog() == DialogResult.OK)
            {
                db.Cihazlar.Add(form.Cihaz);
                db.SaveChanges();
            }
        }

        private void BtnBakim_Click(object? sender, EventArgs e)
        {
            if (gridView1.GetFocusedRow() is not Cihaz secili)
            {
                XtraMessageBox.Show("Lütfen bakım kayıtları görülecek cihazı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var form = new BakimForm(db, secili);
            form.ShowDialog();
        }

    }
}