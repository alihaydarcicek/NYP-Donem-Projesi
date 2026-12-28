using OncuOtoServis.BLL;
using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.UI.Forms;

public sealed class HizliAracForm : Form
{
    private readonly ServiceContainer _servisler;
    private readonly TextBox _txtPlaka;
    private readonly TextBox _txtMarka;
    private readonly TextBox _txtModel;
    private readonly NumericUpDown _numModelYili;
    private readonly TextBox _txtMusteriAdi;
    private readonly TextBox _txtTelefon;
    private readonly NumericUpDown _numSonBakimKm;
    private readonly NumericUpDown _numGuncelKm;
    private readonly NumericUpDown _numBakimPeriyodu;

    public Arac? EklenenArac { get; private set; }

    public HizliAracForm(ServiceContainer servisler)
    {
        _servisler = servisler;

        Text = "Hızlı Yeni Araç Ekle";
        Size = new Size(460, 455);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = UiStil.ArkaPlanAcik;
        Font = UiStil.AnaFont;

        TableLayoutPanel layout = new TableLayoutPanel()
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            ColumnCount = 2,
            RowCount = 10
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60f));

        for (int i = 0; i < 9; i++)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
        }

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52f));

        _txtPlaka = new TextBox { Dock = DockStyle.Fill, CharacterCasing = CharacterCasing.Upper };
        _txtMarka = new TextBox { Dock = DockStyle.Fill };
        _txtModel = new TextBox { Dock = DockStyle.Fill };
        _numModelYili = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1950, Maximum = DateTime.Now.Year + 1, Value = Math.Min(2022, DateTime.Now.Year) };
        _txtMusteriAdi = new TextBox { Dock = DockStyle.Fill };
        _txtTelefon = new TextBox { Dock = DockStyle.Fill };
        _numSonBakimKm = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0, Maximum = 2000000, ThousandsSeparator = true, Value = 50000 };
        _numGuncelKm = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0, Maximum = 2000000, ThousandsSeparator = true, Value = 60000 };
        _numBakimPeriyodu = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1000, Maximum = 100000, Increment = 1000, ThousandsSeparator = true, Value = 10000 };

        SatirEkle(layout, 0, "Plaka:", _txtPlaka);
        SatirEkle(layout, 1, "Marka:", _txtMarka);
        SatirEkle(layout, 2, "Model:", _txtModel);
        SatirEkle(layout, 3, "Model Yılı:", _numModelYili);
        SatirEkle(layout, 4, "Müşteri Adı:", _txtMusteriAdi);
        SatirEkle(layout, 5, "Müşteri Telefon:", _txtTelefon);
        SatirEkle(layout, 6, "Son Bakım KM:", _numSonBakimKm);
        SatirEkle(layout, 7, "Güncel KM:", _numGuncelKm);
        SatirEkle(layout, 8, "Bakım Periyodu (KM):", _numBakimPeriyodu);

        FlowLayoutPanel butonPanel = new FlowLayoutPanel()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 8, 0, 0)
        };

        Button btnKaydet = UiStil.ButonOlustur("Kaydet", UiStil.BasariYesil, 110, 34);
        btnKaydet.Click += BtnKaydet_Click;

        Button btnIptal = UiStil.ButonOlustur("İptal", UiStil.YaziSoluk, 90, 34);
        btnIptal.Margin = new Padding(0, 0, 8, 0);
        btnIptal.Click += BtnIptal_Click;

        butonPanel.Controls.Add(btnKaydet);
        butonPanel.Controls.Add(btnIptal);
        layout.Controls.Add(butonPanel, 0, 9);
        layout.SetColumnSpan(butonPanel, 2);

        Controls.Add(layout);
    }

    private void BtnIptal_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private static void SatirEkle(TableLayoutPanel layout, int satir, string etiket, Control kontrol)
    {
        Label lbl = new Label()
        {
            Text = etiket,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = UiStil.KalinFont,
            ForeColor = UiStil.YaziKoyu
        };
        kontrol.Margin = new Padding(0, 6, 0, 6);
        layout.Controls.Add(lbl, 0, satir);
        layout.Controls.Add(kontrol, 1, satir);
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        IslemSonucu<Arac> sonuc = _servisler.AracService.Ekle(
            _txtPlaka.Text,
            _txtMarka.Text,
            _txtModel.Text,
            (int)_numModelYili.Value,
            _txtMusteriAdi.Text,
            _txtTelefon.Text,
            (int)_numSonBakimKm.Value,
            (int)_numGuncelKm.Value,
            (int)_numBakimPeriyodu.Value);

        if (!sonuc.Basarili)
        {
            UiStil.MesajGoster(false, sonuc.Mesaj);
            return;
        }

        EklenenArac = sonuc.Veri;
        UiStil.MesajGoster(true, sonuc.Mesaj, "Araç Kaydedildi");
        DialogResult = DialogResult.OK;
        Close();
    }
}
