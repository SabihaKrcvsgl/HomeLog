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
            v.Columns["GarantiDevamEdiyor"].Visible = false;
            v.Columns["GarantiDurumu"].Caption = "Garanti Durumu";

            v.Columns["KategoriAdi"].Caption = "Kategori";
            v.Columns["KategoriAdi"].VisibleIndex = 3;

            v.OptionsBehavior.Editable = false;
            v.OptionsDetail.EnableMasterViewMode = false;
            v.OptionsView.ColumnAutoWidth = true;

            btnYeni.Click += BtnYeni_Click;
            btnSil.Click += BtnSil_Click;
            btnDuzenle.Click += BtnDuzenle_Click;
            btnBakim.Click += BtnBakim_Click;
            gridView1.RowStyle += GridView1_RowStyle;
            panelControl1.Resize += (s, e) => ButonlariOrtala();
            ButonlariOrtala();

        }


        private void GridView1_RowStyle(object? sender, DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs e)
        {
            if (e.RowHandle < 0) return;
            if (gridView1.GetRow(e.RowHandle) is not Cihaz c) return;

            var kalanGun = (c.GarantiBitisTarihi - DateTime.Today).TotalDays;
            if (kalanGun < 0)
            {
                e.Appearance.BackColor = Color.FromArgb(255, 205, 210);
                e.Appearance.ForeColor = Color.FromArgb(120, 0, 0);
                e.HighPriority = true;
            }
            else if (kalanGun <= 90)
            {
                e.Appearance.BackColor = Color.FromArgb(255, 243, 205);
                e.Appearance.ForeColor = Color.FromArgb(110, 80, 0);
                e.HighPriority = true;
            }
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
                XtraMessageBox.Show("Lütfen bakım kayıtları görülecek cihazı seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var form = new BakimForm(db, secili);
            form.ShowDialog();
        }

        private void ButonlariOrtala()
        {
            var butonlar = new[] { btnYeni, btnDuzenle, btnSil, btnBakim };
            int aralik = 10;
            foreach (var b in butonlar) b.Width = 110;

            int toplam = butonlar.Length * 110 + aralik * (butonlar.Length - 1);
            int x = (panelControl1.ClientSize.Width - toplam) / 2;
            foreach (var b in butonlar)
            {
                b.Left = x;
                b.Top = (panelControl1.ClientSize.Height - b.Height) / 2;
                x += b.Width + aralik;
            }
        }
    }
}