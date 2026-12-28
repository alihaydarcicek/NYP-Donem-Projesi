using OncuOtoServis.BLL;
using OncuOtoServis.Entities.Enums;
using OncuOtoServis.Entities.IslemTurleri;
using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.UI.Controls;

public sealed class ServisIslemleriControl : UserControl
{
    private readonly ServiceContainer _servisler;
    private readonly TextBox _txtArama;
    private readonly ComboBox _cmbDurumFiltre;
    private readonly ComboBox _cmbUstaFiltre;
    private readonly ComboBox _cmbTurFiltre;
    private readonly DataGridView _dgvKayitlar;

    private readonly Label _lblSeciliKayit;
    private readonly ComboBox _cmbUstaAta;
    private readonly Button _btnUstaAta;
    private readonly Button _btnIptalEt;
    private readonly Label _lblSureVeBitis;

    private readonly ComboBox _cmbParcaSec;
    private readonly NumericUpDown _numParcaAdet;
    private readonly Button _btnParcaEkle;
    private readonly Button _btnParcaCikar;
    private readonly DataGridView _dgvParcalar;

    private readonly Label _lblParcaToplami;
    private readonly Label _lblIscilikUcreti;
    private readonly Label _lblTahminiSure;
    private readonly Label _lblGenelToplam;
    private readonly TextBox _txtServisNotu;
    private readonly Button _btnTamamla;
    private readonly Button _btnTeslimEt;

    private bool _filtreYukleniyor;
    private List<ServisKaydi> _kayitlar = new List<ServisKaydi>();
    private ServisKaydi? _seciliKayit;

    private sealed class ServisKaydiSatiri
    {
        public int Id { get; set; }
        public string Plaka { get; set; } = string.Empty;
        public string Müşteri { get; set; } = string.Empty;
        public string GirişKM { get; set; } = string.Empty;
        public string İşlemTürü { get; set; } = string.Empty;
        public string Usta { get; set; } = string.Empty;
        public int TahminiSüre { get; set; }
        public string TahminiBitiş { get; set; } = string.Empty;
        public decimal ParçaToplamı { get; set; }
        public decimal İşçilik { get; set; }
        public decimal GenelToplam { get; set; }
        public string Durum { get; set; } = string.Empty;
    }

    private sealed class ServisParcaSatiri
    {
        public int Id { get; set; }
        public string Kod { get; set; } = string.Empty;
        public string Parça { get; set; } = string.Empty;
        public int Adet { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal Tutar { get; set; }
    }

    public ServisIslemleriControl(ServiceContainer servisler)
    {
        _servisler = servisler;
        BackColor = UiStil.ArkaPlanAcik;
        Font = UiStil.AnaFont;
        Padding = new Padding(12);

        TableLayoutPanel anaLayout = new TableLayoutPanel()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        anaLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54f));
        anaLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 44f));
        anaLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 56f));

        Panel filtrePanel = new Panel()
        {
            Dock = DockStyle.Fill,
            BackColor = UiStil.KartBeyaz,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(10, 9, 10, 6),
            Margin = new Padding(0, 0, 0, 8)
        };

        FlowLayoutPanel filtreAkis = new FlowLayoutPanel()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false
        };

        Label lblAra = new Label() { Text = "Plaka/Müşteri:", AutoSize = true, Margin = new Padding(0, 6, 4, 0), Font = UiStil.KalinFont };
        _txtArama = new TextBox { Width = 155, Margin = new Padding(0, 2, 12, 0) };
        _txtArama.KeyDown += TxtArama_KeyDown;

        Label lblDurum = new Label() { Text = "Durum:", AutoSize = true, Margin = new Padding(0, 6, 4, 0), Font = UiStil.KalinFont };
        _cmbDurumFiltre = new ComboBox { Width = 135, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 2, 12, 0) };

        Label lblUsta = new Label() { Text = "Usta:", AutoSize = true, Margin = new Padding(0, 6, 4, 0), Font = UiStil.KalinFont };
        _cmbUstaFiltre = new ComboBox { Width = 145, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 2, 12, 0) };

        Label lblTur = new Label() { Text = "İşlem Türü:", AutoSize = true, Margin = new Padding(0, 6, 4, 0), Font = UiStil.KalinFont };
        _cmbTurFiltre = new ComboBox { Width = 145, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 2, 12, 0) };

        Button btnFiltrele = UiStil.ButonOlustur("Filtrele", UiStil.VurguMavi, 88, 28);
        btnFiltrele.Click += BtnFiltrele_Click;

        Button btnTemizle = UiStil.ButonOlustur("Temizle", UiStil.YaziSoluk, 80, 28);
        btnTemizle.Margin = new Padding(6, 0, 0, 0);
        btnTemizle.Click += BtnTemizle_Click;

        filtreAkis.Controls.AddRange(new Control[] { lblAra, _txtArama, lblDurum, _cmbDurumFiltre, lblUsta, _cmbUstaFiltre, lblTur, _cmbTurFiltre, btnFiltrele, btnTemizle });
        filtrePanel.Controls.Add(filtreAkis);

        _dgvKayitlar = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 8) };
        UiStil.GridStilUygula(_dgvKayitlar);
        _dgvKayitlar.SelectionChanged += DgvKayitlar_SelectionChanged;

        TableLayoutPanel altPanel = new TableLayoutPanel()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Margin = new Padding(0)
        };
        altPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27f));
        altPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43f));
        altPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30f));

        GroupBox grpUsta = new GroupBox()
        {
            Text = " 1. Usta Atama ve İşlem Süresi ",
            Dock = DockStyle.Fill,
            Font = UiStil.AltBaslikFont,
            ForeColor = UiStil.AnaLacivert,
            BackColor = UiStil.KartBeyaz,
            Padding = new Padding(10),
            Margin = new Padding(0, 0, 8, 0)
        };

        TableLayoutPanel ustaLayout = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Font = UiStil.AnaFont };
        ustaLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58f));
        ustaLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22f));
        ustaLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32f));
        ustaLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
        ustaLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        _lblSeciliKayit = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Listeden bir servis kaydı seçiniz.",
            ForeColor = UiStil.YaziKoyu,
            Font = UiStil.KalinFont,
            BackColor = Color.FromArgb(241, 245, 249),
            Padding = new Padding(6),
            BorderStyle = BorderStyle.FixedSingle
        };

        Label lblUstaSec = new Label() { Text = "Atanacak Usta (Kapasite: 3 aktif araç):", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft, Font = UiStil.KalinFont };
        _cmbUstaAta = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 4, 0, 4) };

        TableLayoutPanel ustaButonRow = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2, Margin = new Padding(0) };
        ustaButonRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66f));
        ustaButonRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));

        _btnUstaAta = UiStil.ButonOlustur("Ustaya Ata / İşleme Al", UiStil.VurguMavi, 160, 34);
        _btnUstaAta.Dock = DockStyle.Fill;
        _btnUstaAta.Margin = new Padding(0, 3, 4, 3);
        _btnUstaAta.Click += BtnUstaAta_Click;

        _btnIptalEt = UiStil.ButonOlustur("İptal Et", UiStil.HataKirmizi, 90, 34);
        _btnIptalEt.Dock = DockStyle.Fill;
        _btnIptalEt.Margin = new Padding(4, 3, 0, 3);
        _btnIptalEt.Click += BtnIptalEt_Click;

        ustaButonRow.Controls.Add(_btnUstaAta, 0, 0);
        ustaButonRow.Controls.Add(_btnIptalEt, 1, 0);

        _lblSureVeBitis = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = UiStil.AnaLacivert,
            Font = new Font("Segoe UI", 9f, FontStyle.Regular),
            Padding = new Padding(4, 4, 4, 2),
            Text = "Tahmini Süre: -\nTahmini Bitiş: -\nRed Nedeni / Şikayet: -"
        };

        ustaLayout.Controls.Add(_lblSeciliKayit, 0, 0);
        ustaLayout.Controls.Add(lblUstaSec, 0, 1);
        ustaLayout.Controls.Add(_cmbUstaAta, 0, 2);
        ustaLayout.Controls.Add(ustaButonRow, 0, 3);
        ustaLayout.Controls.Add(_lblSureVeBitis, 0, 4);
        grpUsta.Controls.Add(ustaLayout);

        GroupBox grpParca = new GroupBox()
        {
            Text = " 2. Değişecek Parçalar ve Stok İşlemleri ",
            Dock = DockStyle.Fill,
            Font = UiStil.AltBaslikFont,
            ForeColor = UiStil.AnaLacivert,
            BackColor = UiStil.KartBeyaz,
            Padding = new Padding(10),
            Margin = new Padding(0, 0, 8, 0)
        };

        TableLayoutPanel parcaLayout = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Font = UiStil.AnaFont };
        parcaLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f));
        parcaLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));
        parcaLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        TableLayoutPanel parcaSecRow = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 3 };
        parcaSecRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72f));
        parcaSecRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56f));
        parcaSecRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28f));

        _cmbParcaSec = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 4, 6, 4) };
        Label lblAdet = new Label() { Text = "Adet:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Font = UiStil.KalinFont };
        _numParcaAdet = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1, Maximum = 100, Value = 1, Margin = new Padding(4, 4, 0, 4) };

        parcaSecRow.Controls.Add(_cmbParcaSec, 0, 0);
        parcaSecRow.Controls.Add(lblAdet, 1, 0);
        parcaSecRow.Controls.Add(_numParcaAdet, 2, 0);

        TableLayoutPanel parcaButonRow = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2 };
        parcaButonRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        parcaButonRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

        _btnParcaEkle = UiStil.ButonOlustur("Parça Ekle (Stoktan Düş)", UiStil.BasariYesil, 180, 32);
        _btnParcaEkle.Dock = DockStyle.Fill;
        _btnParcaEkle.Margin = new Padding(0, 2, 4, 4);
        _btnParcaEkle.Click += BtnParcaEkle_Click;

        _btnParcaCikar = UiStil.ButonOlustur("Seçili Parçayı Çıkar (İade)", UiStil.UyariTuruncu, 180, 32);
        _btnParcaCikar.Dock = DockStyle.Fill;
        _btnParcaCikar.Margin = new Padding(4, 2, 0, 4);
        _btnParcaCikar.Click += BtnParcaCikar_Click;

        parcaButonRow.Controls.Add(_btnParcaEkle, 0, 0);
        parcaButonRow.Controls.Add(_btnParcaCikar, 1, 0);

        _dgvParcalar = new DataGridView { Dock = DockStyle.Fill };
        UiStil.GridStilUygula(_dgvParcalar);

        parcaLayout.Controls.Add(parcaSecRow, 0, 0);
        parcaLayout.Controls.Add(parcaButonRow, 0, 1);
        parcaLayout.Controls.Add(_dgvParcalar, 0, 2);
        grpParca.Controls.Add(parcaLayout);

        GroupBox grpOzet = new GroupBox()
        {
            Text = " 3. Fiyat Özeti, Tamamlama ve Teslim ",
            Dock = DockStyle.Fill,
            Font = UiStil.AltBaslikFont,
            ForeColor = UiStil.AnaLacivert,
            BackColor = UiStil.KartBeyaz,
            Padding = new Padding(10),
            Margin = new Padding(0)
        };

        TableLayoutPanel ozetLayout = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 7, Font = UiStil.AnaFont };
        ozetLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f));
        ozetLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f));
        ozetLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f));
        ozetLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f));
        ozetLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22f));
        ozetLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        ozetLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));

        _lblParcaToplami = new Label { Text = "Parça Toplamı: 0,00 TL", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = UiStil.KalinFont };
        _lblIscilikUcreti = new Label { Text = "İşçilik Ücreti: 0,00 TL", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = UiStil.KalinFont };
        _lblTahminiSure = new Label { Text = "Tahmini Süre: 0 saat", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = UiStil.KalinFont };
        _lblGenelToplam = new Label
        {
            Text = "Genel Toplam: 0,00 TL",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = UiStil.BuyukTutarFont,
            ForeColor = UiStil.AnaLacivert,
            BackColor = Color.FromArgb(239, 246, 255),
            Padding = new Padding(6, 0, 0, 0),
            BorderStyle = BorderStyle.FixedSingle
        };

        Label lblNot = new Label() { Text = "Servis Notu / Yapılan İşlemler:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft, Font = UiStil.KalinFont };
        _txtServisNotu = new TextBox { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical, Margin = new Padding(0, 4, 0, 6) };

        TableLayoutPanel teslimRow = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2 };
        teslimRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        teslimRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

        _btnTamamla = UiStil.ButonOlustur("Bakımı Tamamla", UiStil.BasariYesil, 140, 36);
        _btnTamamla.Dock = DockStyle.Fill;
        _btnTamamla.Margin = new Padding(0, 2, 4, 2);
        _btnTamamla.Click += BtnTamamla_Click;

        _btnTeslimEt = UiStil.ButonOlustur("Aracı Teslim Et", UiStil.AnaLacivert, 140, 36);
        _btnTeslimEt.Dock = DockStyle.Fill;
        _btnTeslimEt.Margin = new Padding(4, 2, 0, 2);
        _btnTeslimEt.Click += BtnTeslimEt_Click;

        teslimRow.Controls.Add(_btnTamamla, 0, 0);
        teslimRow.Controls.Add(_btnTeslimEt, 1, 0);

        ozetLayout.Controls.Add(_lblParcaToplami, 0, 0);
        ozetLayout.Controls.Add(_lblIscilikUcreti, 0, 1);
        ozetLayout.Controls.Add(_lblTahminiSure, 0, 2);
        ozetLayout.Controls.Add(_lblGenelToplam, 0, 3);
        ozetLayout.Controls.Add(lblNot, 0, 4);
        ozetLayout.Controls.Add(_txtServisNotu, 0, 5);
        ozetLayout.Controls.Add(teslimRow, 0, 6);
        grpOzet.Controls.Add(ozetLayout);

        altPanel.Controls.Add(grpUsta, 0, 0);
        altPanel.Controls.Add(grpParca, 1, 0);
        altPanel.Controls.Add(grpOzet, 2, 0);

        anaLayout.Controls.Add(filtrePanel, 0, 0);
        anaLayout.Controls.Add(_dgvKayitlar, 0, 1);
        anaLayout.Controls.Add(altPanel, 0, 2);
        Controls.Add(anaLayout);

        SabitFiltreleriDoldur();
    }

    public void Yenile(int? seciliServisId = null)
    {
        UstaVeParcaListeleriniYukle();
        int? hedefId = seciliServisId;
        if (!hedefId.HasValue && _seciliKayit != null)
        {
            hedefId = _seciliKayit.Id;
        }

        KayitlariListele(hedefId);
    }

    private void SabitFiltreleriDoldur()
    {
        _filtreYukleniyor = true;
        _cmbDurumFiltre.Items.Clear();
        _cmbDurumFiltre.Items.Add(new UiStil.ComboSecenek<ServisDurumu?>(null, "Tümü"));
        foreach (ServisDurumu durum in Enum.GetValues<ServisDurumu>())
        {
            _cmbDurumFiltre.Items.Add(new UiStil.ComboSecenek<ServisDurumu?>(durum, EnumMetinleri.DurumAdi(durum)));
        }

        _cmbDurumFiltre.SelectedIndex = 0;

        _cmbTurFiltre.Items.Clear();
        _cmbTurFiltre.Items.Add(new UiStil.ComboSecenek<IslemTuruKodu?>(null, "Tümü"));
        foreach (ServisIslemTuru tur in ServisIslemTuruFabrikasi.TumunuGetir())
        {
            _cmbTurFiltre.Items.Add(new UiStil.ComboSecenek<IslemTuruKodu?>(tur.Kod, tur.Ad));
        }

        _cmbTurFiltre.SelectedIndex = 0;
        _filtreYukleniyor = false;
    }

    private void UstaVeParcaListeleriniYukle()
    {
        UiStil.ComboSecenek<int?>? seciliUstaFiltre = _cmbUstaFiltre.SelectedItem as UiStil.ComboSecenek<int?>;
        int? seciliUstaFiltreId = seciliUstaFiltre != null ? seciliUstaFiltre.Deger : null;

        Usta? seciliUstaAta = _cmbUstaAta.SelectedItem as Usta;
        int? seciliUstaAtaId = seciliUstaAta != null ? seciliUstaAta.Id : null;

        Parca? seciliParca = _cmbParcaSec.SelectedItem as Parca;
        int? seciliParcaId = seciliParca != null ? seciliParca.Id : null;

        _filtreYukleniyor = true;
        _cmbUstaFiltre.Items.Clear();
        _cmbUstaFiltre.Items.Add(new UiStil.ComboSecenek<int?>(null, "Tümü"));
        _cmbUstaAta.Items.Clear();

        IslemSonucu<List<Usta>> ustaSonuc = _servisler.UstaService.Listele(sadeceAktif: true);
        if (ustaSonuc.Basarili && ustaSonuc.Veri != null)
        {
            foreach (Usta usta in ustaSonuc.Veri)
            {
                _cmbUstaFiltre.Items.Add(new UiStil.ComboSecenek<int?>(usta.Id, usta.AdSoyad));
                _cmbUstaAta.Items.Add(usta);
            }

            if (seciliUstaAtaId.HasValue)
            {
                int idx = -1;
                for (int i = 0; i < ustaSonuc.Veri.Count; i++)
                {
                    if (ustaSonuc.Veri[i].Id == seciliUstaAtaId.Value)
                    {
                        idx = i;
                        break;
                    }
                }

                if (idx >= 0)
                {
                    _cmbUstaAta.SelectedIndex = idx;
                }
            }
            else if (_cmbUstaAta.Items.Count > 0)
            {
                _cmbUstaAta.SelectedIndex = 0;
            }
        }

        int filtreIdx = 0;
        if (seciliUstaFiltreId.HasValue)
        {
            for (int i = 0; i < _cmbUstaFiltre.Items.Count; i++)
            {
                UiStil.ComboSecenek<int?>? secenek = _cmbUstaFiltre.Items[i] as UiStil.ComboSecenek<int?>;
                if (secenek != null && secenek.Deger == seciliUstaFiltreId)
                {
                    filtreIdx = i;
                    break;
                }
            }
        }

        _cmbUstaFiltre.SelectedIndex = filtreIdx;
        _filtreYukleniyor = false;

        _cmbParcaSec.Items.Clear();
        IslemSonucu<List<Parca>> parcaSonuc = _servisler.ParcaService.Listele(sadeceAktif: true);
        if (parcaSonuc.Basarili && parcaSonuc.Veri != null)
        {
            foreach (Parca parca in parcaSonuc.Veri)
            {
                _cmbParcaSec.Items.Add(parca);
            }

            if (seciliParcaId.HasValue)
            {
                int idx = -1;
                for (int i = 0; i < parcaSonuc.Veri.Count; i++)
                {
                    if (parcaSonuc.Veri[i].Id == seciliParcaId.Value)
                    {
                        idx = i;
                        break;
                    }
                }

                if (idx >= 0)
                {
                    _cmbParcaSec.SelectedIndex = idx;
                }
            }
            else if (_cmbParcaSec.Items.Count > 0)
            {
                _cmbParcaSec.SelectedIndex = 0;
            }
        }
    }

    private void KayitlariListele(int? seciliId = null)
    {
        if (_filtreYukleniyor)
        {
            return;
        }

        UiStil.ComboSecenek<ServisDurumu?>? durumSecenek = _cmbDurumFiltre.SelectedItem as UiStil.ComboSecenek<ServisDurumu?>;
        ServisDurumu? durum = durumSecenek != null ? durumSecenek.Deger : null;

        UiStil.ComboSecenek<int?>? ustaSecenek = _cmbUstaFiltre.SelectedItem as UiStil.ComboSecenek<int?>;
        int? ustaId = ustaSecenek != null ? ustaSecenek.Deger : null;

        UiStil.ComboSecenek<IslemTuruKodu?>? turSecenek = _cmbTurFiltre.SelectedItem as UiStil.ComboSecenek<IslemTuruKodu?>;
        IslemTuruKodu? tur = turSecenek != null ? turSecenek.Deger : null;

        IslemSonucu<List<ServisKaydi>> sonuc = _servisler.ServisService.Listele(_txtArama.Text, durum, ustaId, tur);
        if (!sonuc.Basarili || sonuc.Veri == null)
        {
            _kayitlar = new List<ServisKaydi>();
            _dgvKayitlar.DataSource = null;
            DetayTemizle();
            return;
        }

        _kayitlar = sonuc.Veri;
        List<ServisKaydiSatiri> satirlar = new List<ServisKaydiSatiri>();
        foreach (ServisKaydi k in _kayitlar)
        {
            ServisKaydiSatiri satir = new ServisKaydiSatiri();
            satir.Id = k.Id;
            satir.Plaka = k.AracPlaka;
            satir.Müşteri = k.MusteriAdi;
            satir.GirişKM = $"{k.GirisKm:N0}";
            satir.İşlemTürü = k.IslemTuruAdi;
            satir.Usta = k.UstaAdi;
            satir.TahminiSüre = k.TahminiTamirSuresiSaat;
            satir.TahminiBitiş = k.TahminiBitisTarihi.HasValue ? k.TahminiBitisTarihi.Value.ToString("dd.MM.yyyy HH:mm") : "-";
            satir.ParçaToplamı = k.ParcaToplami;
            satir.İşçilik = k.IscilikUcreti;
            satir.GenelToplam = k.GenelToplam;
            satir.Durum = k.DurumAdi;
            satirlar.Add(satir);
        }

        _dgvKayitlar.DataSource = satirlar;
        DataGridViewColumn? colId = _dgvKayitlar.Columns["Id"];
        if (colId != null)
        {
            colId.Visible = false;
        }

        KolonAyarla("Plaka", "Plaka", null, 95);
        KolonAyarla("Müşteri", "Müşteri", null, 105);
        KolonAyarla("GirişKM", "Giriş KM", null, 75);
        KolonAyarla("İşlemTürü", "İşlem Türü", null, 110);
        KolonAyarla("Usta", "Usta", null, 105);
        KolonAyarla("TahminiSüre", "Saat", null, 58);
        KolonAyarla("TahminiBitiş", "Tahmini Bitiş", null, 115);
        KolonAyarla("ParçaToplamı", "Parça (TL)", "N2", 85);
        KolonAyarla("İşçilik", "İşçilik (TL)", "N2", 85);
        KolonAyarla("GenelToplam", "Toplam (TL)", "N2", 95);

        if (seciliId.HasValue)
        {
            foreach (DataGridViewRow row in _dgvKayitlar.Rows)
            {
                object? idDegeri = row.Cells["Id"].Value;
                if (idDegeri != null && idDegeri is int && (int)idDegeri == seciliId.Value)
                {
                    row.Selected = true;
                    _dgvKayitlar.CurrentCell = row.Cells["Plaka"];
                    break;
                }
            }
        }
        else if (_dgvKayitlar.Rows.Count > 0)
        {
            _dgvKayitlar.Rows[0].Selected = true;
            _dgvKayitlar.CurrentCell = _dgvKayitlar.Rows[0].Cells["Plaka"];
        }

        SeciliKaydiYukle();
    }

    private void KolonAyarla(string kolonAdi, string baslik, string? format, float agirlik)
    {
        DataGridViewColumn? col = _dgvKayitlar.Columns[kolonAdi];
        if (col != null)
        {
            col.HeaderText = baslik;
            col.FillWeight = agirlik;
            if (!string.IsNullOrEmpty(format))
            {
                col.DefaultCellStyle.Format = format;
            }
        }
    }

    private void TxtArama_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            KayitlariListele();
        }
    }

    private void BtnFiltrele_Click(object? sender, EventArgs e)
    {
        KayitlariListele();
    }

    private void DgvKayitlar_SelectionChanged(object? sender, EventArgs e)
    {
        SeciliKaydiYukle();
    }

    private void SeciliKaydiYukle()
    {
        if (_dgvKayitlar.CurrentRow == null)
        {
            DetayTemizle();
            return;
        }

        object? idDegeri = _dgvKayitlar.CurrentRow.Cells["Id"].Value;
        if (idDegeri == null || !(idDegeri is int))
        {
            DetayTemizle();
            return;
        }

        int servisId = (int)idDegeri;
        IslemSonucu<ServisKaydi> detaySonuc = _servisler.ServisService.DetayGetir(servisId);
        if (!detaySonuc.Basarili || detaySonuc.Veri == null)
        {
            DetayTemizle();
            return;
        }

        _seciliKayit = detaySonuc.Veri;
        _lblSeciliKayit.Text = $"{_seciliKayit.AracPlaka} - {_seciliKayit.MusteriAdi}\n{_seciliKayit.IslemTuruAdi} | Durum: {_seciliKayit.DurumAdi}";

        string aciklama = _seciliKayit.Durum == ServisDurumu.Reddedildi
            ? $"Red Nedeni: {_seciliKayit.RedNedeni}"
            : $"Şikayet: {(string.IsNullOrWhiteSpace(_seciliKayit.SikayetAciklama) ? "-" : _seciliKayit.SikayetAciklama)}";

        string teslimBilgi = _seciliKayit.TeslimTarihi.HasValue
            ? $"\nTeslim Tarihi: {_seciliKayit.TeslimTarihi:dd.MM.yyyy HH:mm}"
            : string.Empty;

        string bitisMetin = _seciliKayit.TahminiBitisTarihi.HasValue
            ? _seciliKayit.TahminiBitisTarihi.Value.ToString("dd.MM.yyyy HH:mm")
            : "-";

        _lblSureVeBitis.Text =
            $"Mevcut Usta: {_seciliKayit.UstaAdi}\n" +
            $"Tahmini Süre: {_seciliKayit.TahminiTamirSuresiSaat} saat\n" +
            $"Tahmini Bitiş: {bitisMetin}\n" +
            $"{aciklama}{teslimBilgi}";

        List<ServisParcaSatiri> parcaSatirlari = new List<ServisParcaSatiri>();
        foreach (ServisParcaKalemi p in _seciliKayit.ParcaKalemleri)
        {
            ServisParcaSatiri parcaSatir = new ServisParcaSatiri();
            parcaSatir.Id = p.Id;
            parcaSatir.Kod = p.ParcaKodu;
            parcaSatir.Parça = p.ParcaAdi;
            parcaSatir.Adet = p.Adet;
            parcaSatir.BirimFiyat = p.BirimFiyat;
            parcaSatir.Tutar = p.ToplamTutar;
            parcaSatirlari.Add(parcaSatir);
        }

        _dgvParcalar.DataSource = parcaSatirlari;
        DataGridViewColumn? colParcaId = _dgvParcalar.Columns["Id"];
        if (colParcaId != null)
        {
            colParcaId.Visible = false;
        }

        DataGridViewColumn? colBirimFiyat = _dgvParcalar.Columns["BirimFiyat"];
        if (colBirimFiyat != null)
        {
            colBirimFiyat.HeaderText = "Birim (TL)";
            colBirimFiyat.DefaultCellStyle.Format = "N2";
        }

        DataGridViewColumn? colTutar = _dgvParcalar.Columns["Tutar"];
        if (colTutar != null)
        {
            colTutar.HeaderText = "Tutar (TL)";
            colTutar.DefaultCellStyle.Format = "N2";
        }

        _lblParcaToplami.Text = $"Parça Toplamı: {_seciliKayit.ParcaToplami:N2} TL";
        _lblIscilikUcreti.Text = $"İşçilik Ücreti: {_seciliKayit.IscilikUcreti:N2} TL";
        _lblTahminiSure.Text = $"Tahmini Süre: {_seciliKayit.TahminiTamirSuresiSaat} saat";
        _lblGenelToplam.Text = $"Genel Toplam: {_seciliKayit.GenelToplam:N2} TL";
        _txtServisNotu.Text = _seciliKayit.ServisNotu;

        bool kabulEdildi = _seciliKayit.Durum == ServisDurumu.KabulEdildi;
        bool islemde = _seciliKayit.Durum == ServisDurumu.Islemde;
        bool tamamlandi = _seciliKayit.Durum == ServisDurumu.Tamamlandi;

        _btnUstaAta.Enabled = kabulEdildi;
        _btnIptalEt.Enabled = kabulEdildi;
        _cmbUstaAta.Enabled = kabulEdildi;
        _btnParcaEkle.Enabled = kabulEdildi || islemde;
        _btnParcaCikar.Enabled = kabulEdildi || islemde;
        _cmbParcaSec.Enabled = kabulEdildi || islemde;
        _numParcaAdet.Enabled = kabulEdildi || islemde;
        _txtServisNotu.ReadOnly = !islemde;
        _btnTamamla.Enabled = islemde;
        _btnTeslimEt.Enabled = tamamlandi;
    }

    private void DetayTemizle()
    {
        _seciliKayit = null;
        _lblSeciliKayit.Text = "Listeden bir servis kaydı seçiniz.";
        _lblSureVeBitis.Text = "Tahmini Süre: -\nTahmini Bitiş: -\nRed Nedeni / Şikayet: -";
        _dgvParcalar.DataSource = null;
        _lblParcaToplami.Text = "Parça Toplamı: 0,00 TL";
        _lblIscilikUcreti.Text = "İşçilik Ücreti: 0,00 TL";
        _lblTahminiSure.Text = "Tahmini Süre: 0 saat";
        _lblGenelToplam.Text = "Genel Toplam: 0,00 TL";
        _txtServisNotu.Clear();
        _btnUstaAta.Enabled = false;
        _btnIptalEt.Enabled = false;
        _cmbUstaAta.Enabled = false;
        _btnParcaEkle.Enabled = false;
        _btnParcaCikar.Enabled = false;
        _cmbParcaSec.Enabled = false;
        _numParcaAdet.Enabled = false;
        _txtServisNotu.ReadOnly = true;
        _btnTamamla.Enabled = false;
        _btnTeslimEt.Enabled = false;
    }

    private void BtnTemizle_Click(object? sender, EventArgs e)
    {
        _txtArama.Clear();
        _cmbDurumFiltre.SelectedIndex = 0;
        _cmbUstaFiltre.SelectedIndex = 0;
        _cmbTurFiltre.SelectedIndex = 0;
        KayitlariListele();
    }

    private void BtnUstaAta_Click(object? sender, EventArgs e)
    {
        if (_seciliKayit == null)
        {
            UiStil.MesajGoster(false, "Lütfen bir servis kaydı seçiniz.");
            return;
        }

        Usta? seciliUsta = _cmbUstaAta.SelectedItem as Usta;
        if (seciliUsta == null)
        {
            UiStil.MesajGoster(false, "Lütfen bir usta seçiniz.");
            return;
        }

        IslemSonucu<ServisKaydi> sonuc = _servisler.ServisService.UstaAtaVeIslemeAl(_seciliKayit.Id, seciliUsta.Id);
        UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Usta Atama");
        if (sonuc.Basarili)
        {
            Yenile(_seciliKayit.Id);
        }
    }

    private void BtnIptalEt_Click(object? sender, EventArgs e)
    {
        if (_seciliKayit == null)
        {
            UiStil.MesajGoster(false, "Lütfen bir servis kaydı seçiniz.");
            return;
        }

        DialogResult onay = MessageBox.Show(
            $"'{_seciliKayit.AracPlaka}' plakalı aracın kabul edilmiş servis kaydı iptal edilsin mi?\nVarsa eklenmiş parçalar stoğa iade edilecektir.",
            "Servis Kaydı İptal Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (onay != DialogResult.Yes)
        {
            return;
        }

        IslemSonucu<ServisKaydi> sonuc = _servisler.ServisService.KaydiIptalEt(_seciliKayit.Id, "Servis kabul iptal edildi.");
        UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Servis Kaydı İptali");
        if (sonuc.Basarili)
        {
            Yenile(_seciliKayit.Id);
        }
    }

    private void BtnParcaEkle_Click(object? sender, EventArgs e)
    {
        if (_seciliKayit == null)
        {
            UiStil.MesajGoster(false, "Lütfen bir servis kaydı seçiniz.");
            return;
        }

        Parca? seciliParca = _cmbParcaSec.SelectedItem as Parca;
        if (seciliParca == null)
        {
            UiStil.MesajGoster(false, "Lütfen eklenecek parçayı seçiniz.");
            return;
        }

        IslemSonucu<ServisKaydi> sonuc = _servisler.ServisService.ParcaEkle(_seciliKayit.Id, seciliParca.Id, (int)_numParcaAdet.Value);
        UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Parça Ekleme");
        if (sonuc.Basarili)
        {
            _numParcaAdet.Value = 1;
            Yenile(_seciliKayit.Id);
        }
    }

    private void BtnParcaCikar_Click(object? sender, EventArgs e)
    {
        if (_seciliKayit == null)
        {
            UiStil.MesajGoster(false, "Lütfen bir servis kaydı seçiniz.");
            return;
        }

        if (_dgvParcalar.CurrentRow == null)
        {
            UiStil.MesajGoster(false, "Lütfen çıkarılacak parça kalemini seçiniz.");
            return;
        }

        object? kalemIdDegeri = _dgvParcalar.CurrentRow.Cells["Id"].Value;
        if (kalemIdDegeri == null || !(kalemIdDegeri is int))
        {
            UiStil.MesajGoster(false, "Lütfen çıkarılacak parça kalemini seçiniz.");
            return;
        }

        int kalemId = (int)kalemIdDegeri;
        IslemSonucu<ServisKaydi> sonuc = _servisler.ServisService.ParcaCikar(_seciliKayit.Id, kalemId);
        UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Parça İade");
        if (sonuc.Basarili)
        {
            Yenile(_seciliKayit.Id);
        }
    }

    private void BtnTamamla_Click(object? sender, EventArgs e)
    {
        if (_seciliKayit == null)
        {
            UiStil.MesajGoster(false, "Lütfen bir servis kaydı seçiniz.");
            return;
        }

        IslemSonucu<ServisKaydi> sonuc = _servisler.ServisService.BakimiTamamla(_seciliKayit.Id, _txtServisNotu.Text);
        UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Bakım Tamamlama");
        if (sonuc.Basarili)
        {
            Yenile(_seciliKayit.Id);
        }
    }

    private void BtnTeslimEt_Click(object? sender, EventArgs e)
    {
        if (_seciliKayit == null)
        {
            UiStil.MesajGoster(false, "Lütfen bir servis kaydı seçiniz.");
            return;
        }

        DialogResult onay = MessageBox.Show(
            $"'{_seciliKayit.AracPlaka}' plakalı araç teslim edilsin mi?\nGenel Toplam: {_seciliKayit.GenelToplam:N2} TL",
            "Teslim Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (onay != DialogResult.Yes)
        {
            return;
        }

        IslemSonucu<ServisKaydi> sonuc = _servisler.ServisService.AraciTeslimEt(_seciliKayit.Id);
        UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Araç Teslimi");
        if (sonuc.Basarili)
        {
            Yenile(_seciliKayit.Id);
        }
    }
}
