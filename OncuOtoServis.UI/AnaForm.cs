using OncuOtoServis.BLL;
using OncuOtoServis.Entities.Models;
using OncuOtoServis.UI.Controls;

namespace OncuOtoServis.UI;

public sealed class AnaForm : Form
{
    private readonly ServiceContainer _servisler;
    private readonly bool _baslangicBaglantiDurumu;
    private readonly Label _lblBaglantiDurumu;
    private readonly TabControl _tabControl;
    private readonly AracKabulControl _aracKabulControl;
    private readonly ServisIslemleriControl _servisIslemleriControl;
    private readonly AracYonetimiControl _aracYonetimiControl;
    private readonly ParcaYonetimiControl _parcaYonetimiControl;
    private readonly UstaYonetimiControl _ustaYonetimiControl;

    public AnaForm(ServiceContainer servisler, bool baslangicBaglantiDurumu)
    {
        _servisler = servisler;
        _baslangicBaglantiDurumu = baslangicBaglantiDurumu;

        Text = "ÖNCÜ OTO SERVİS – ÖZEL OTO SERVİS VE BAKIM KABUL SİSTEMİ";
        Size = new Size(1340, 820);
        MinimumSize = new Size(1240, 740);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = UiStil.ArkaPlanAcik;
        Font = UiStil.AnaFont;

        Panel ustPanel = new Panel()
        {
            Dock = DockStyle.Top,
            Height = 62,
            BackColor = UiStil.AnaLacivert,
            Padding = new Padding(18, 0, 18, 0)
        };

        Label lblBaslik = new Label()
        {
            Text = "ÖNCÜ OTO SERVİS – ÖZEL OTO SERVİS VE BAKIM KABUL SİSTEMİ",
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Dock = DockStyle.Left,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(0)
        };

        _lblBaglantiDurumu = new Label
        {
            AutoSize = true,
            Font = UiStil.KalinFont,
            Margin = new Padding(0, 5, 14, 0)
        };
        BaglantiEtiketiGuncelle(baslangicBaglantiDurumu);

        Button btnYenileBaglanti = UiStil.ButonOlustur("Bağlantı Test", UiStil.VurguMavi, 120, 30);
        btnYenileBaglanti.Margin = new Padding(0);
        btnYenileBaglanti.Click += BtnYenileBaglanti_Click;

        FlowLayoutPanel sagPanel = new FlowLayoutPanel()
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Padding = new Padding(0, 16, 0, 0),
            Margin = new Padding(0),
            BackColor = Color.Transparent
        };
        sagPanel.Controls.Add(_lblBaglantiDurumu);
        sagPanel.Controls.Add(btnYenileBaglanti);

        ustPanel.Controls.Add(lblBaslik);
        ustPanel.Controls.Add(sagPanel);

        _tabControl = new TabControl()
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Padding = new Point(14, 6)
        };

        _aracKabulControl = new AracKabulControl(_servisler) { Dock = DockStyle.Fill };
        _servisIslemleriControl = new ServisIslemleriControl(_servisler) { Dock = DockStyle.Fill };
        _aracYonetimiControl = new AracYonetimiControl(_servisler) { Dock = DockStyle.Fill };
        _parcaYonetimiControl = new ParcaYonetimiControl(_servisler) { Dock = DockStyle.Fill };
        _ustaYonetimiControl = new UstaYonetimiControl(_servisler) { Dock = DockStyle.Fill };

        TabPage tabKabul = new TabPage("1. Araç Kabul ve KM Kontrolü");
        tabKabul.Controls.Add(_aracKabulControl);

        TabPage tabServis = new TabPage("2. Servis İşlemleri");
        tabServis.Controls.Add(_servisIslemleriControl);

        TabPage tabArac = new TabPage("3. Araç Yönetimi");
        tabArac.Controls.Add(_aracYonetimiControl);

        TabPage tabParca = new TabPage("4. Parça ve Stok Yönetimi");
        tabParca.Controls.Add(_parcaYonetimiControl);

        TabPage tabUsta = new TabPage("5. Ustalar ve İş Yükü");
        tabUsta.Controls.Add(_ustaYonetimiControl);

        _tabControl.TabPages.AddRange(new TabPage[] { tabKabul, tabServis, tabArac, tabParca, tabUsta });
        _tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;

        Controls.Add(_tabControl);
        Controls.Add(ustPanel);

        Shown += AnaForm_Shown;
    }

    private void AnaForm_Shown(object? sender, EventArgs e)
    {
        if (_baslangicBaglantiDurumu)
        {
            _aracKabulControl.Yenile();
        }
    }

    private void TabControl_SelectedIndexChanged(object? sender, EventArgs e)
    {
        AktifSekmeyiYenile();
    }

    private void AktifSekmeyiYenile()
    {
        switch (_tabControl.SelectedIndex)
        {
            case 0:
                _aracKabulControl.Yenile();
                break;
            case 1:
                _servisIslemleriControl.Yenile();
                break;
            case 2:
                _aracYonetimiControl.Yenile();
                break;
            case 3:
                _parcaYonetimiControl.Yenile();
                break;
            case 4:
                _ustaYonetimiControl.Yenile();
                break;
        }
    }

    private void BtnYenileBaglanti_Click(object? sender, EventArgs e)
    {
        BaglantiSonucu sonuc = _servisler.VeritabaniBaglantisiniTestEt();
        BaglantiEtiketiGuncelle(sonuc.Basarili);
        UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Bağlantı Testi");
        if (sonuc.Basarili)
        {
            AktifSekmeyiYenile();
        }
    }

    private void BaglantiEtiketiGuncelle(bool basarili)
    {
        _lblBaglantiDurumu.Text = basarili ? "● MySQL Bağlı" : "● Bağlantı Yok";
        _lblBaglantiDurumu.ForeColor = basarili
            ? Color.FromArgb(134, 239, 172)
            : Color.FromArgb(252, 165, 165);
    }
}
