using OncuOtoServis.BLL;
using OncuOtoServis.BLL.Services;
using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.UI.Controls;

public sealed class UstaYonetimiControl : UserControl
{
    private readonly ServiceContainer _servisler;
    private readonly CheckBox _chkPasifGoster;
    private readonly DataGridView _dgvUstalar;
    private readonly DataGridView _dgvAktifAraclar;
    private readonly TextBox _txtAdSoyad;
    private readonly TextBox _txtUzmanlik;
    private readonly TextBox _txtTelefon;
    private readonly Button _btnDurumDegistir;

    private int? _seciliUstaId;
    private bool _seciliUstaAktif = true;
    private List<Usta> _ustalar = new List<Usta>();

    private sealed class UstaSatiri
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Uzmanlık { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string AktifAraç { get; set; } = string.Empty;
        public int ToplamSaat { get; set; }
        public string Durum { get; set; } = string.Empty;
    }

    private sealed class UstaAktifAracSatiri
    {
        public string Plaka { get; set; } = string.Empty;
        public string Araç { get; set; } = string.Empty;
        public string Müşteri { get; set; } = string.Empty;
        public string İşlemTürü { get; set; } = string.Empty;
        public int TahminiSüre { get; set; }
        public string TahminiBitiş { get; set; } = string.Empty;
        public decimal GenelToplam { get; set; }
    }

    public UstaYonetimiControl(ServiceContainer servisler)
    {
        _servisler = servisler;
        BackColor = UiStil.ArkaPlanAcik;
        Font = UiStil.AnaFont;
        Padding = new Padding(12);

        TableLayoutPanel anaLayout = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        anaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        anaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380f));

        TableLayoutPanel solLayout = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = new Padding(0, 0, 10, 0) };
        solLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
        solLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

        GroupBox grpUstalar = new GroupBox()
        {
            Text = " Ustalar ve Aktif İş Yükü ",
            Dock = DockStyle.Fill,
            Font = UiStil.AltBaslikFont,
            ForeColor = UiStil.AnaLacivert,
            BackColor = UiStil.KartBeyaz,
            Padding = new Padding(10),
            Margin = new Padding(0, 0, 0, 8)
        };

        TableLayoutPanel ustaListeLayout = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Font = UiStil.AnaFont };
        ustaListeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32f));
        ustaListeLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        _chkPasifGoster = new CheckBox { Text = "Pasif ustaları da göster", AutoSize = true, Dock = DockStyle.Left };
        _chkPasifGoster.CheckedChanged += ChkPasifGoster_CheckedChanged;

        _dgvUstalar = new DataGridView { Dock = DockStyle.Fill };
        UiStil.GridStilUygula(_dgvUstalar);
        _dgvUstalar.SelectionChanged += DgvUstalar_SelectionChanged;

        ustaListeLayout.Controls.Add(_chkPasifGoster, 0, 0);
        ustaListeLayout.Controls.Add(_dgvUstalar, 0, 1);
        grpUstalar.Controls.Add(ustaListeLayout);

        GroupBox grpAktifAraclar = new GroupBox()
        {
            Text = " Seçili Ustanın Üzerindeki Aktif Araçlar (İşlemde) ",
            Dock = DockStyle.Fill,
            Font = UiStil.AltBaslikFont,
            ForeColor = UiStil.AnaLacivert,
            BackColor = UiStil.KartBeyaz,
            Padding = new Padding(10)
        };

        _dgvAktifAraclar = new DataGridView { Dock = DockStyle.Fill };
        UiStil.GridStilUygula(_dgvAktifAraclar);
        grpAktifAraclar.Controls.Add(_dgvAktifAraclar);

        solLayout.Controls.Add(grpUstalar, 0, 0);
        solLayout.Controls.Add(grpAktifAraclar, 0, 1);

        GroupBox grpForm = new GroupBox()
        {
            Text = " Usta Bilgileri ",
            Dock = DockStyle.Fill,
            Font = UiStil.AltBaslikFont,
            ForeColor = UiStil.AnaLacivert,
            BackColor = UiStil.KartBeyaz,
            Padding = new Padding(14)
        };

        TableLayoutPanel formLayout = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6, Font = UiStil.AnaFont };
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120f));
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 98f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        _txtAdSoyad = new TextBox { Dock = DockStyle.Fill };
        _txtUzmanlik = new TextBox { Dock = DockStyle.Fill };
        _txtTelefon = new TextBox { Dock = DockStyle.Fill };

        SatirEkle(formLayout, 0, "Ad Soyad:", _txtAdSoyad);
        SatirEkle(formLayout, 1, "Uzmanlık:", _txtUzmanlik);
        SatirEkle(formLayout, 2, "Telefon:", _txtTelefon);

        TableLayoutPanel butonGrid = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Margin = new Padding(0, 10, 0, 8) };
        butonGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        butonGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        butonGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
        butonGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

        Button btnEkle = UiStil.ButonOlustur("Yeni Ekle", UiStil.BasariYesil, 150, 34);
        btnEkle.Dock = DockStyle.Fill;
        btnEkle.Margin = new Padding(0, 2, 4, 4);
        btnEkle.Click += BtnEkle_Click;

        Button btnGuncelle = UiStil.ButonOlustur("Güncelle", UiStil.VurguMavi, 150, 34);
        btnGuncelle.Dock = DockStyle.Fill;
        btnGuncelle.Margin = new Padding(4, 2, 0, 4);
        btnGuncelle.Click += BtnGuncelle_Click;

        _btnDurumDegistir = UiStil.ButonOlustur("Pasife Al", UiStil.HataKirmizi, 150, 34);
        _btnDurumDegistir.Dock = DockStyle.Fill;
        _btnDurumDegistir.Margin = new Padding(0, 4, 4, 2);
        _btnDurumDegistir.Click += BtnPasifeAl_Click;

        Button btnTemizle = UiStil.ButonOlustur("Formu Temizle", UiStil.YaziSoluk, 150, 34);
        btnTemizle.Dock = DockStyle.Fill;
        btnTemizle.Margin = new Padding(4, 4, 0, 2);
        btnTemizle.Click += BtnTemizle_Click;

        butonGrid.Controls.Add(btnEkle, 0, 0);
        butonGrid.Controls.Add(btnGuncelle, 1, 0);
        butonGrid.Controls.Add(_btnDurumDegistir, 0, 1);
        butonGrid.Controls.Add(btnTemizle, 1, 1);

        formLayout.Controls.Add(butonGrid, 0, 3);
        formLayout.SetColumnSpan(butonGrid, 2);

        Label lblKural = new Label()
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(239, 246, 255),
            ForeColor = UiStil.AnaLacivert,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(8),
            Text = $"İş Kuralı: Her ustanın aynı anda üzerinde en fazla {UstaService.MaksimumAktifArac} aktif (İşlemde) araç bulunabilir. Kapasitesi dolan ustaya yeni araç atanamaz."
        };
        formLayout.Controls.Add(lblKural, 0, 4);
        formLayout.SetColumnSpan(lblKural, 2);

        grpForm.Controls.Add(formLayout);

        anaLayout.Controls.Add(solLayout, 0, 0);
        anaLayout.Controls.Add(grpForm, 1, 0);
        Controls.Add(anaLayout);
    }

    public void Yenile(int? seciliId = null)
    {
        int? hedefId = seciliId ?? _seciliUstaId;
        IslemSonucu<List<Usta>> sonuc = _servisler.UstaService.Listele(!_chkPasifGoster.Checked);
        if (!sonuc.Basarili || sonuc.Veri == null)
        {
            _ustalar = new List<Usta>();
            _dgvUstalar.DataSource = null;
            _dgvAktifAraclar.DataSource = null;
            return;
        }

        _ustalar = sonuc.Veri;
        List<UstaSatiri> satirlar = new List<UstaSatiri>();
        foreach (Usta u in _ustalar)
        {
            UstaSatiri satir = new UstaSatiri();
            satir.Id = u.Id;
            satir.AdSoyad = u.AdSoyad;
            satir.Uzmanlık = u.UzmanlikAlani;
            satir.Telefon = u.Telefon;
            satir.AktifAraç = $"{u.AktifAracSayisi} / {UstaService.MaksimumAktifArac}";
            satir.ToplamSaat = u.ToplamTahminiSaat;
            satir.Durum = u.Aktif ? "Aktif" : "Pasif";
            satirlar.Add(satir);
        }

        _dgvUstalar.DataSource = satirlar;
        DataGridViewColumn? colId = _dgvUstalar.Columns["Id"];
        if (colId != null)
        {
            colId.Visible = false;
        }

        DataGridViewColumn? colAdSoyad = _dgvUstalar.Columns["AdSoyad"];
        if (colAdSoyad != null)
        {
            colAdSoyad.HeaderText = "Ad Soyad";
            colAdSoyad.FillWeight = 110;
        }

        DataGridViewColumn? colUzmanlik = _dgvUstalar.Columns["Uzmanlık"];
        if (colUzmanlik != null)
        {
            colUzmanlik.FillWeight = 135;
        }

        DataGridViewColumn? colTelefon = _dgvUstalar.Columns["Telefon"];
        if (colTelefon != null)
        {
            colTelefon.FillWeight = 100;
        }

        DataGridViewColumn? colAktifArac = _dgvUstalar.Columns["AktifAraç"];
        if (colAktifArac != null)
        {
            colAktifArac.HeaderText = "Aktif Araç";
            colAktifArac.FillWeight = 78;
        }

        DataGridViewColumn? colToplamSaat = _dgvUstalar.Columns["ToplamSaat"];
        if (colToplamSaat != null)
        {
            colToplamSaat.HeaderText = "Toplam Saat";
            colToplamSaat.FillWeight = 82;
        }

        DataGridViewColumn? colDurum = _dgvUstalar.Columns["Durum"];
        if (colDurum != null)
        {
            colDurum.FillWeight = 62;
        }

        bool secildi = false;
        if (hedefId.HasValue)
        {
            foreach (DataGridViewRow row in _dgvUstalar.Rows)
            {
                object? idDegeri = row.Cells["Id"].Value;
                if (idDegeri != null && idDegeri is int && (int)idDegeri == hedefId.Value)
                {
                    row.Selected = true;
                    _dgvUstalar.CurrentCell = row.Cells["AdSoyad"];
                    secildi = true;
                    break;
                }
            }
        }

        if (!secildi && _dgvUstalar.Rows.Count > 0)
        {
            _dgvUstalar.Rows[0].Selected = true;
            _dgvUstalar.CurrentCell = _dgvUstalar.Rows[0].Cells["AdSoyad"];
        }

        AktifAraclariYukle();
    }

    private void ChkPasifGoster_CheckedChanged(object? sender, EventArgs e)
    {
        Yenile();
    }

    private void BtnTemizle_Click(object? sender, EventArgs e)
    {
        FormuTemizle();
    }

    private void DgvUstalar_SelectionChanged(object? sender, EventArgs e)
    {
        if (_dgvUstalar.CurrentRow == null)
        {
            return;
        }

        object? idDegeri = _dgvUstalar.CurrentRow.Cells["Id"].Value;
        if (idDegeri == null || !(idDegeri is int))
        {
            return;
        }

        int id = (int)idDegeri;
        Usta? secili = null;
        foreach (Usta u in _ustalar)
        {
            if (u.Id == id)
            {
                secili = u;
                break;
            }
        }

        if (secili == null)
        {
            return;
        }

        _seciliUstaId = secili.Id;
        _seciliUstaAktif = secili.Aktif;
        DurumButonunuGuncelle(secili.Aktif);
        _txtAdSoyad.Text = secili.AdSoyad;
        _txtUzmanlik.Text = secili.UzmanlikAlani;
        _txtTelefon.Text = secili.Telefon;
        AktifAraclariYukle();
    }

    private void AktifAraclariYukle()
    {
        if (!_seciliUstaId.HasValue)
        {
            _dgvAktifAraclar.DataSource = null;
            return;
        }

        IslemSonucu<List<ServisKaydi>> sonuc = _servisler.UstaService.UstaninAktifAraclariniGetir(_seciliUstaId.Value);
        if (!sonuc.Basarili || sonuc.Veri == null)
        {
            _dgvAktifAraclar.DataSource = null;
            return;
        }

        List<UstaAktifAracSatiri> satirlar = new List<UstaAktifAracSatiri>();
        foreach (ServisKaydi k in sonuc.Veri)
        {
            UstaAktifAracSatiri satir = new UstaAktifAracSatiri();
            satir.Plaka = k.AracPlaka;
            satir.Araç = k.AracBilgi;
            satir.Müşteri = k.MusteriAdi;
            satir.İşlemTürü = k.IslemTuruAdi;
            satir.TahminiSüre = k.TahminiTamirSuresiSaat;
            satir.TahminiBitiş = k.TahminiBitisTarihi.HasValue ? k.TahminiBitisTarihi.Value.ToString("dd.MM.yyyy HH:mm") : "-";
            satir.GenelToplam = k.GenelToplam;
            satirlar.Add(satir);
        }

        _dgvAktifAraclar.DataSource = satirlar;
        DataGridViewColumn? colIslemTuru = _dgvAktifAraclar.Columns["İşlemTürü"];
        if (colIslemTuru != null)
        {
            colIslemTuru.HeaderText = "İşlem Türü";
        }

        DataGridViewColumn? colTahminiSure = _dgvAktifAraclar.Columns["TahminiSüre"];
        if (colTahminiSure != null)
        {
            colTahminiSure.HeaderText = "Süre (Saat)";
        }

        DataGridViewColumn? colTahminiBitis = _dgvAktifAraclar.Columns["TahminiBitiş"];
        if (colTahminiBitis != null)
        {
            colTahminiBitis.HeaderText = "Tahmini Bitiş";
        }

        DataGridViewColumn? colGenelToplam = _dgvAktifAraclar.Columns["GenelToplam"];
        if (colGenelToplam != null)
        {
            colGenelToplam.HeaderText = "Toplam (TL)";
            colGenelToplam.DefaultCellStyle.Format = "N2";
        }
    }

    private void BtnEkle_Click(object? sender, EventArgs e)
    {
        IslemSonucu<Usta> sonuc = _servisler.UstaService.Ekle(_txtAdSoyad.Text, _txtUzmanlik.Text, _txtTelefon.Text);
        UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Usta Ekleme");
        if (sonuc.Basarili)
        {
            FormuTemizle();
            Yenile();
        }
    }

    private void BtnGuncelle_Click(object? sender, EventArgs e)
    {
        if (!_seciliUstaId.HasValue)
        {
            UiStil.MesajGoster(false, "Lütfen listeden güncellenecek ustayı seçiniz.");
            return;
        }

        IslemSonucu sonuc = _servisler.UstaService.Guncelle(_seciliUstaId.Value, _txtAdSoyad.Text, _txtUzmanlik.Text, _txtTelefon.Text);
        UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Usta Güncelleme");
        if (sonuc.Basarili)
        {
            Yenile(_seciliUstaId);
        }
    }

    private void BtnPasifeAl_Click(object? sender, EventArgs e)
    {
        if (!_seciliUstaId.HasValue)
        {
            UiStil.MesajGoster(false, "Lütfen listeden işlem yapılacak ustayı seçiniz.");
            return;
        }

        if (_seciliUstaAktif)
        {
            DialogResult onay = MessageBox.Show(
                $"'{_txtAdSoyad.Text}' adlı ustayı pasife almak istediğinize emin misiniz?",
                "Pasife Alma Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
            {
                return;
            }

            IslemSonucu sonuc = _servisler.UstaService.PasifeAl(_seciliUstaId.Value);
            UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Pasife Alma");
            if (sonuc.Basarili)
            {
                int hedefId = _seciliUstaId.Value;
                FormuTemizle();
                Yenile(_chkPasifGoster.Checked ? hedefId : null);
            }
        }
        else
        {
            DialogResult onay = MessageBox.Show(
                $"'{_txtAdSoyad.Text}' adlı ustayı tekrar aktif etmek istediğinize emin misiniz?",
                "Aktif Etme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
            {
                return;
            }

            IslemSonucu sonuc = _servisler.UstaService.AktifEt(_seciliUstaId.Value);
            UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Aktif Etme");
            if (sonuc.Basarili)
            {
                Yenile(_seciliUstaId);
            }
        }
    }

    private void DurumButonunuGuncelle(bool aktif)
    {
        _btnDurumDegistir.Text = aktif ? "Pasife Al" : "Aktif Et";
        _btnDurumDegistir.BackColor = aktif ? UiStil.HataKirmizi : UiStil.BasariYesil;
    }

    private void FormuTemizle()
    {
        _seciliUstaId = null;
        _seciliUstaAktif = true;
        DurumButonunuGuncelle(true);
        _txtAdSoyad.Clear();
        _txtUzmanlik.Clear();
        _txtTelefon.Clear();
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
}
