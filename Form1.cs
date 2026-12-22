using DevExpress.XtraEditors;
using HomeLog.Data;
using HomeLog.Models;
using HomeLog.Services;
using Microsoft.EntityFrameworkCore;

namespace HomeLog
{
    public partial class Form1 : XtraForm
    {
        private readonly HomeLogContext db = new();
        private readonly SimpleButton btnPdf = new() { Text = "PDF'e Aktar" };

        public Form1()
        {
            InitializeComponent();
            Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath)!;
            gridView1.OptionsView.ShowGroupPanel = false;
            gridView1.OptionsView.ColumnAutoWidth = true;
            gridView1.OptionsBehavior.Editable = false;
            gridView1.RowHeight = 32;
            gridView1.Appearance.HeaderPanel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            gridView1.Appearance.Row.Font = new Font("Segoe UI", 10F);

            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1150, 650);

            panelControl1.Controls.Add(btnPdf);
            btnPdf.Click += BtnPdf_Click;
            ButonStiliVer();
            btnAriza.Text = "🤖  Arıza Danışmanı";
            BaslikEkle();
            WindowState = FormWindowState.Maximized;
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
            OzetStiliniAyarla();
            OzetGuncelle();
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
            else
            {
                e.Appearance.BackColor = Color.FromArgb(220, 245, 225);
                e.Appearance.ForeColor = Color.FromArgb(20, 90, 40);
                e.HighPriority = true;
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
                OzetGuncelle();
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
                OzetGuncelle();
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
                OzetGuncelle();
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
            var butonlar = new[] { btnYeni, btnDuzenle, btnSil, btnBakim, btnAriza, btnPdf };
            int genislik = 190;
            int aralik = 10;
            foreach (var b in butonlar) b.Width = genislik;

            int toplam = butonlar.Length * genislik + aralik * (butonlar.Length - 1);
            int x = (panelControl1.ClientSize.Width - toplam) / 2;
            foreach (var b in butonlar)
            {
                b.Left = x;
                b.Top = (panelControl1.ClientSize.Height - b.Height) / 2;
                x += b.Width + aralik;
            }
        
        }

        private void OzetGuncelle()
        {
            var liste = db.Cihazlar.Local;
            int toplam = liste.Count;
            int biten = liste.Count(c => c.GarantiBitisTarihi < DateTime.Today);
            int yakin = liste.Count(c => c.GarantiBitisTarihi >= DateTime.Today
                                      && (c.GarantiBitisTarihi - DateTime.Today).TotalDays <= 90);

            lblOzet.Text = $"Toplam {toplam} cihaz   •   {biten} garantisi bitti   •   {yakin} garantisi yakında bitiyor";
        }

        private void OzetStiliniAyarla()
        {
            lblOzet.AutoSizeMode = LabelAutoSizeMode.None;
            lblOzet.Dock = DockStyle.Bottom;
            lblOzet.Height = 40;

            lblOzet.Appearance.BackColor = Color.FromArgb(227, 242, 253);
            lblOzet.Appearance.ForeColor = Color.FromArgb(55, 55, 55);
            lblOzet.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOzet.Appearance.Options.UseBackColor = true;
            lblOzet.Appearance.Options.UseForeColor = true;
            lblOzet.Appearance.Options.UseFont = true;

            lblOzet.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblOzet.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        }
        private void BaslikEkle()
        {
            var baslik = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 70,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            baslik.Appearance.BackColor = Color.FromArgb(140, 29, 64);
            baslik.Appearance.Options.UseBackColor = true;

            var yazi = new LabelControl
            {
                Text = "HomeLog  |  Ev Eşyası ve Cihaz Takip Sistemi",
                AutoSizeMode = LabelAutoSizeMode.None,
                Dock = DockStyle.Fill,
                Padding = new Padding(24, 0, 0, 0)
            };
            yazi.Appearance.ForeColor = Color.White;
            yazi.Appearance.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            yazi.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;

            baslik.Controls.Add(yazi);
            Controls.Add(baslik);
            baslik.SendToBack();
        }

        private void ButonStiliVer()
        {
            var bordo = Color.FromArgb(140, 29, 64);
            foreach (var b in new[] { btnYeni, btnDuzenle, btnSil, btnBakim, btnAriza, btnPdf })
            {
                b.LookAndFeel.UseDefaultLookAndFeel = false;
                b.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
                b.Appearance.BackColor = bordo;
                b.Appearance.ForeColor = Color.White;
                b.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                b.Appearance.Options.UseBackColor = true;
                b.Appearance.Options.UseForeColor = true;
                b.Appearance.Options.UseFont = true;
                b.Cursor = Cursors.Hand;
            }
        }
        private void BtnPdf_Click(object? sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "PDF dosyası (*.pdf)|*.pdf",
                FileName = $"HomeLog_Cihaz_Listesi_{DateTime.Today:yyyy-MM-dd}.pdf"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            gridControl1.ExportToPdf(dialog.FileName);

            var cevap = XtraMessageBox.Show("PDF oluşturuldu. Açmak ister misiniz?", "PDF",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
        }
        private void gridControl1_Click(object sender, EventArgs e)
        {
           
        }

        private void btnAriza_Click(object sender, EventArgs e)
        {
            if (gridView1.GetFocusedRow() is not Cihaz secili)
            {
                XtraMessageBox.Show("Lütfen arıza danışmanı için bir cihaz seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            IArizaServisi yerel = new YerelArizaServisi();
            string? anahtar = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            IArizaServisi servis = string.IsNullOrWhiteSpace(anahtar)
                ? yerel
                : new GeminiArizaServisi(anahtar, yerel);
            using var form = new ArizaForm(secili, servis);
            form.ShowDialog();
        }
    }
}