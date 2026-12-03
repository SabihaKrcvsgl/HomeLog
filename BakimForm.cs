using DevExpress.XtraEditors;
using HomeLog.Data;
using HomeLog.Models;

namespace HomeLog
{
    public partial class BakimForm : XtraForm
    {
        private readonly HomeLogContext db;
        private readonly Cihaz cihaz;

        public BakimForm(HomeLogContext db, Cihaz cihaz)
        {
            InitializeComponent();
            this.db = db;
            this.cihaz = cihaz;
            Text = $"Bakım Kayıtları - {cihaz.CihazAdi}";
        }
    }
}