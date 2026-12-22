using DevExpress.XtraEditors;
using HomeLog.Models;
using HomeLog.Services;

namespace HomeLog
{
    public partial class ArizaForm : XtraForm
    {
        private readonly Cihaz cihaz;
        private readonly IArizaServisi servis;

        public ArizaForm(Cihaz cihaz, IArizaServisi servis)
        {
            InitializeComponent();
            Stil.Uygula(this, "🤖  Arıza Danışmanı");
            this.cihaz = cihaz;
            this.servis = servis;
            Text = $"Arıza Danışmanı - {cihaz.CihazAdi}";

            memOneri.Properties.ReadOnly = true;
            btnOneriAl.Click += BtnOneriAl_Click;
        }

        private async void BtnOneriAl_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(memSorun.Text))
            {
                XtraMessageBox.Show("Lütfen arızayı kısaca yazın.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnOneriAl.Enabled = false;
            memOneri.Text = "Öneri hazırlanıyor...";
            try
            {
                string oneri = await servis.OneriAlAsync(cihaz, memSorun.Text.Trim());
                memOneri.Text = oneri.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
            }
            catch (Exception ex)
            {
                memOneri.Text = "Öneri alınamadı: " + ex.Message;
            }
            finally
            {
                btnOneriAl.Enabled = true;
            }
        }

        private void lblBaslik_Click(object sender, EventArgs e)
        {
        }

        private void lblSonuc_Click(object sender, EventArgs e)
        {
        }
    }
}