using DevExpress.XtraEditors;

namespace HomeLog;

public static class Stil
{
    public static readonly Color Bordo = Color.FromArgb(140, 29, 64);

    public static void Uygula(Form form, string baslikMetni)
    {
        ButonlariBoya(form);
        TablolariDuzenle(form);
        BaslikEkle(form, baslikMetni);
        form.Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath)!;
    }
    private static void TablolariDuzenle(Control kap)
    {
        foreach (Control c in kap.Controls)
        {
            if (c is DevExpress.XtraGrid.GridControl gc
                && gc.MainView is DevExpress.XtraGrid.Views.Grid.GridView gv)
            {
                gv.OptionsView.ShowGroupPanel = false;
                gv.OptionsView.ColumnAutoWidth = true;
                gv.OptionsBehavior.Editable = false;
                gv.RowHeight = 30;
                gv.Appearance.HeaderPanel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                gv.Appearance.Row.Font = new Font("Segoe UI", 10F);
            }
            TablolariDuzenle(c);
        }
    }
    private static void ButonlariBoya(Control kap)
    {
        foreach (Control c in kap.Controls)
        {
            if (c is SimpleButton b)
            {
                b.LookAndFeel.UseDefaultLookAndFeel = false;
                b.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
                b.Appearance.BackColor = Bordo;
                b.Appearance.ForeColor = Color.White;
                b.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                b.Appearance.Options.UseBackColor = true;
                b.Appearance.Options.UseForeColor = true;
                b.Appearance.Options.UseFont = true;
                b.Cursor = Cursors.Hand;
                if (b.Width < 130) b.Width = 130;
            }
            ButonlariBoya(c);
        }
    }

    private static void BaslikEkle(Form form, string metin)
    {
        const int yukseklik = 56;

        form.ClientSize = new Size(form.ClientSize.Width, form.ClientSize.Height + yukseklik);
        foreach (Control c in form.Controls)
        {
            if (c.Dock != DockStyle.None || (c.Anchor & AnchorStyles.Top) == 0) continue;
            c.Top += yukseklik;
            if ((c.Anchor & AnchorStyles.Bottom) != 0) c.Height -= yukseklik;
        }

        var baslik = new PanelControl
        {
            Dock = DockStyle.Top,
            Height = yukseklik,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        };
        baslik.Appearance.BackColor = Bordo;
        baslik.Appearance.Options.UseBackColor = true;

        var yazi = new LabelControl
        {
            Text = metin,
            AutoSizeMode = LabelAutoSizeMode.None,
            Dock = DockStyle.Fill,
            Padding = new Padding(20, 0, 0, 0)
        };
        yazi.Appearance.ForeColor = Color.White;
        yazi.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        yazi.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;

        baslik.Controls.Add(yazi);
        form.Controls.Add(baslik);
        baslik.SendToBack();
    }
}
public class TurkceLocalizer : DevExpress.XtraEditors.Controls.Localizer
{
    public override string GetLocalizedString(DevExpress.XtraEditors.Controls.StringId id)
    {
        return id switch
        {
            DevExpress.XtraEditors.Controls.StringId.XtraMessageBoxYesButtonText => "Evet",
            DevExpress.XtraEditors.Controls.StringId.XtraMessageBoxNoButtonText => "Hayır",
            DevExpress.XtraEditors.Controls.StringId.XtraMessageBoxOkButtonText => "Tamam",
            DevExpress.XtraEditors.Controls.StringId.XtraMessageBoxCancelButtonText => "İptal",
            _ => base.GetLocalizedString(id)
        };
    }
}