using DevExpress.XtraEditors;
using HomeLog.Models;

namespace HomeLog
{
    public partial class CihazForm : XtraForm
    {
        public Cihaz Cihaz { get; private set; }

        public CihazForm(List<Kategori> kategoriler, Cihaz? duzenlenecek = null)
        {
            InitializeComponent();
            Stil.Uygula(this, "Cihaz Bilgileri");
            Cihaz = duzenlenecek ?? new Cihaz();

            lkpKategori.Properties.DataSource = kategoriler;
            lkpKategori.Properties.DisplayMember = "KategoriAdi";
            lkpKategori.Properties.ValueMember = "KategoriID";
            lkpKategori.Properties.Columns.Clear();
            lkpKategori.Properties.Columns.Add(
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo("KategoriAdi"));
            lkpKategori.Properties.ShowHeader = false;
            lkpKategori.Properties.NullText = "Seçiniz...";

            dtTarih.DateTime = DateTime.Today;
            spnGaranti.Properties.MinValue = 0;
            spnGaranti.Properties.MaxValue = 120;

            if (duzenlenecek != null)
            {
                Text = "Cihaz Düzenle";
                txtCihazAdi.Text = duzenlenecek.CihazAdi;
                txtMarka.Text = duzenlenecek.Marka;
                txtModel.Text = duzenlenecek.Model;
                dtTarih.DateTime = duzenlenecek.SatinAlmaTarihi;
                spnGaranti.Value = duzenlenecek.GarantiSuresiAy;
                lkpKategori.EditValue = duzenlenecek.KategoriID;
                memNotlar.Text = duzenlenecek.Notlar;
            }

            btnKaydet.Click += BtnKaydet_Click;
            btnIptal.Click += (s, e) => DialogResult = DialogResult.Cancel;
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCihazAdi.Text))
            {
                XtraMessageBox.Show("Cihaz adı boş olamaz.", "Eksik bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCihazAdi.Focus();
                return;
            }
            if (lkpKategori.EditValue is null)
            {
                XtraMessageBox.Show("Lütfen bir kategori seçin.", "Eksik bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cihaz.CihazAdi = txtCihazAdi.Text.Trim();
            Cihaz.Marka = txtMarka.Text.Trim();
            Cihaz.Model = txtModel.Text.Trim();
            Cihaz.SatinAlmaTarihi = dtTarih.DateTime;
            Cihaz.GarantiSuresiAy = (int)spnGaranti.Value;
            Cihaz.KategoriID = (int)lkpKategori.EditValue;
            Cihaz.Notlar = memNotlar.Text;

            DialogResult = DialogResult.OK;
        }
    }
}