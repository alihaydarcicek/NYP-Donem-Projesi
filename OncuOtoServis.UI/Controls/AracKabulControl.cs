using OncuOtoServis.BLL;
using OncuOtoServis.Entities.Enums;
using OncuOtoServis.Entities.IslemTurleri;
using OncuOtoServis.Entities.Models;
using OncuOtoServis.UI.Forms;

namespace OncuOtoServis.UI.Controls;

public sealed class AracKabulControl : UserControl
{
    private readonly ServiceContainer _servisler;
    private readonly ComboBox _cmbArac;
    private readonly TextBox _txtSonBakimKm;
    private readonly TextBox _txtBakimPeriyodu;
    private readonly NumericUpDown _numGuncelKm;
    private readonly ComboBox _cmbIslemTuru;
    private readonly Label _lblIslemOzet;
    private readonly TextBox _txtSikayet;
    private readonly Panel _pnlSonuc;
    private readonly Label _lblSonuc;
    private readonly DataGridView _dgvSonKayitlar;
    private List<Arac> _araclar = new List<Arac>();

    private sealed class SonKayitSatiri
    {
        public int Id { get; set; }
        public string Plaka { get; set; } = string.Empty;
        public string Müşteri { get; set; } = string.Empty;
        public string GirişKM { get; set; } = string.Empty;
        public string İşlemTürü { get; set; } = string.Empty;
        public string Durum { get; set; } = string.Empty;
        public int TahminiSaat { get; set; }
        public decimal GenelToplam { get; set; }
        public string Açıklama { get; set; } = string.Empty;
        public string Tarih { get; set; } = string.Empty;
    }

    public AracKabulControl(ServiceContainer servisler)
    {
        _servisler = servisler;
        BackColor = UiStil.ArkaPlanAcik;
        Font = UiStil.AnaFont;
        Padding = new Padding(14);

        TableLayoutPanel anaLayout = new TableLayoutPanel()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        anaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 470f));
        anaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

        GroupBox grpForm = new GroupBox()
        {
            Text = " Araç Kabul ve KM Kontrol Formu ",
            Dock = DockStyle.Fill,
            Font = UiStil.AltBaslikFont,
            ForeColor = UiStil.AnaLacivert,
            BackColor = UiStil.KartBeyaz,
            Padding = new Padding(14),
            Margin = new Padding(0, 0, 12, 0)
        };

        TableLayoutPanel formLayout = new TableLayoutPanel()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 9,
            Font = UiStil.AnaFont
        };
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145f));
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        TableLayoutPanel aracSecimPanel = new TableLayoutPanel()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0)
        };
        aracSecimPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        aracSecimPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78f));

        _cmbArac = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 6, 6, 0)
        };
        _cmbArac.SelectedIndexChanged += CmbArac_SelectedIndexChanged;

        Button btnHizliArac = UiStil.ButonOlustur("+ Yeni", UiStil.VurguMavi, 72, 28);
        btnHizliArac.Dock = DockStyle.Fill;
        btnHizliArac.Margin = new Padding(0, 4, 0, 4);
        btnHizliArac.Click += BtnHizliArac_Click;

        aracSecimPanel.Controls.Add(_cmbArac, 0, 0);
        aracSecimPanel.Controls.Add(btnHizliArac, 1, 0);

        _txtSonBakimKm = new TextBox { Dock = DockStyle.Fill, ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
        _txtBakimPeriyodu = new TextBox { Dock = DockStyle.Fill, ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
        _numGuncelKm = new NumericUpDown
        {
            Dock = DockStyle.Fill,
            Minimum = 0,
            Maximum = 2000000,
            ThousandsSeparator = true,
            Increment = 500
        };

        _cmbIslemTuru = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        foreach (ServisIslemTuru tur in ServisIslemTuruFabrikasi.TumunuGetir())
        {
            _cmbIslemTuru.Items.Add(tur);
        }

        _cmbIslemTuru.SelectedIndex = 0;
        _cmbIslemTuru.SelectedIndexChanged += CmbIslemTuru_SelectedIndexChanged;

        _lblIslemOzet = new Label
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(239, 246, 255),
            ForeColor = UiStil.AnaLacivert,
            Font = new Font("Segoe UI", 9f, FontStyle.Regular),
            Padding = new Padding(8, 6, 8, 6),
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 4, 0, 4)
        };

        _txtSikayet = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Margin = new Padding(0, 6, 0, 6)
        };

        Button btnKontrolEt = UiStil.ButonOlustur("KM Kontrol Et ve Kayıt Oluştur", UiStil.BasariYesil, 280, 38);
        btnKontrolEt.Dock = DockStyle.Fill;
        btnKontrolEt.Margin = new Padding(0, 5, 0, 5);
        btnKontrolEt.Click += BtnKontrolEt_Click;

        _pnlSonuc = new Panel
        {
            Dock = DockStyle.Top,
            Height = 110,
            BackColor = Color.FromArgb(248, 250, 252),
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(10),
            Margin = new Padding(0, 8, 0, 0)
        };

        _lblSonuc = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Araç seçip güncel kilometre bilgisini girerek bakım kabul kontrolünü başlatabilirsiniz.",
            ForeColor = UiStil.YaziSoluk,
            Font = UiStil.KalinFont,
            TextAlign = ContentAlignment.MiddleLeft
        };
        _pnlSonuc.Controls.Add(_lblSonuc);

        SatirEkle(formLayout, 0, "Araç Seçimi:", aracSecimPanel);
        SatirEkle(formLayout, 1, "Son Bakım KM:", _txtSonBakimKm);
        SatirEkle(formLayout, 2, "Bakım Periyodu:", _txtBakimPeriyodu);
        SatirEkle(formLayout, 3, "Güncel KM:", _numGuncelKm);
        SatirEkle(formLayout, 4, "İşlem Türü:", _cmbIslemTuru);

        formLayout.Controls.Add(_lblIslemOzet, 0, 5);
        formLayout.SetColumnSpan(_lblIslemOzet, 2);

        SatirEkle(formLayout, 6, "Şikayet / Talep:", _txtSikayet);

        formLayout.Controls.Add(btnKontrolEt, 0, 7);
        formLayout.SetColumnSpan(btnKontrolEt, 2);

        formLayout.Controls.Add(_pnlSonuc, 0, 8);
        formLayout.SetColumnSpan(_pnlSonuc, 2);

        grpForm.Controls.Add(formLayout);

        GroupBox grpListe = new GroupBox()
        {
            Text = " Son Servis Kabul ve Red Kayıtları ",
            Dock = DockStyle.Fill,
            Font = UiStil.AltBaslikFont,
            ForeColor = UiStil.AnaLacivert,
            BackColor = UiStil.KartBeyaz,
            Padding = new Padding(10)
        };

        _dgvSonKayitlar = new DataGridView { Dock = DockStyle.Fill };
        UiStil.GridStilUygula(_dgvSonKayitlar);
        grpListe.Controls.Add(_dgvSonKayitlar);

        anaLayout.Controls.Add(grpForm, 0, 0);
        anaLayout.Controls.Add(grpListe, 1, 0);
        Controls.Add(anaLayout);

        IslemTuruOzetiGuncelle();
    }

    public void Yenile()
    {
        Arac? seciliAracOnceki = _cmbArac.SelectedItem as Arac;
        int? seciliAracId = seciliAracOnceki != null ? seciliAracOnceki.Id : null;
        IslemSonucu<List<Arac>> aracSonuc = _servisler.AracService.Listele(sadeceAktif: true);
        if (aracSonuc.Basarili && aracSonuc.Veri != null)
        {
            _araclar = aracSonuc.Veri;
            _cmbArac.Items.Clear();
            foreach (Arac arac in _araclar)
            {
                _cmbArac.Items.Add(arac);
            }

            if (seciliAracId.HasValue)
            {
                int index = -1;
                for (int i = 0; i < _araclar.Count; i++)
                {
                    if (_araclar[i].Id == seciliAracId.Value)
                    {
                        index = i;
                        break;
                    }
                }

                if (index >= 0)
                {
                    _cmbArac.SelectedIndex = index;
                }
            }
            else if (_cmbArac.Items.Count > 0)
            {
                _cmbArac.SelectedIndex = 0;
            }
        }
        else
        {
            _cmbArac.Items.Clear();
            _txtSonBakimKm.Text = string.Empty;
            _txtBakimPeriyodu.Text = string.Empty;
        }

        SonKayitlariYukle();
    }

    private void SonKayitlariYukle()
    {
        IslemSonucu<List<ServisKaydi>> sonuc = _servisler.ServisService.Listele();
        if (!sonuc.Basarili || sonuc.Veri == null)
        {
            _dgvSonKayitlar.DataSource = null;
            return;
        }

        List<SonKayitSatiri> satirlar = new List<SonKayitSatiri>();
        foreach (ServisKaydi k in sonuc.Veri)
        {
            SonKayitSatiri satir = new SonKayitSatiri();
            satir.Id = k.Id;
            satir.Plaka = k.AracPlaka;
            satir.Müşteri = k.MusteriAdi;
            satir.GirişKM = $"{k.GirisKm:N0}";
            satir.İşlemTürü = k.IslemTuruAdi;
            satir.Durum = k.DurumAdi;
            satir.TahminiSaat = k.TahminiTamirSuresiSaat;
            satir.GenelToplam = k.GenelToplam;
            satir.Açıklama = k.Durum == ServisDurumu.Reddedildi ? k.RedNedeni : k.SikayetAciklama;
            satir.Tarih = k.GirisTarihi.ToString("dd.MM.yyyy HH:mm");
            satirlar.Add(satir);
        }

        _dgvSonKayitlar.DataSource = satirlar;
        DataGridViewColumn? colId = _dgvSonKayitlar.Columns["Id"];
        if (colId != null)
        {
            colId.Visible = false;
        }

        DataGridViewColumn? colPlaka = _dgvSonKayitlar.Columns["Plaka"];
        if (colPlaka != null)
        {
            colPlaka.FillWeight = 95;
        }

        DataGridViewColumn? colMusteri = _dgvSonKayitlar.Columns["Müşteri"];
        if (colMusteri != null)
        {
            colMusteri.FillWeight = 100;
        }

        DataGridViewColumn? colGirisKm = _dgvSonKayitlar.Columns["GirişKM"];
        if (colGirisKm != null)
        {
            colGirisKm.HeaderText = "KM";
            colGirisKm.FillWeight = 72;
        }

        DataGridViewColumn? colIslemTuru = _dgvSonKayitlar.Columns["İşlemTürü"];
        if (colIslemTuru != null)
        {
            colIslemTuru.HeaderText = "İşlem";
            colIslemTuru.FillWeight = 95;
        }

        DataGridViewColumn? colDurum = _dgvSonKayitlar.Columns["Durum"];
        if (colDurum != null)
        {
            colDurum.FillWeight = 92;
        }

        DataGridViewColumn? colTahminiSaat = _dgvSonKayitlar.Columns["TahminiSaat"];
        if (colTahminiSaat != null)
        {
            colTahminiSaat.HeaderText = "Saat";
            colTahminiSaat.FillWeight = 55;
        }

        DataGridViewColumn? colGenelToplam = _dgvSonKayitlar.Columns["GenelToplam"];
        if (colGenelToplam != null)
        {
            colGenelToplam.HeaderText = "Toplam";
            colGenelToplam.DefaultCellStyle.Format = "N2";
            colGenelToplam.FillWeight = 85;
        }

        DataGridViewColumn? colAciklama = _dgvSonKayitlar.Columns["Açıklama"];
        if (colAciklama != null)
        {
            colAciklama.FillWeight = 155;
        }

        DataGridViewColumn? colTarih = _dgvSonKayitlar.Columns["Tarih"];
        if (colTarih != null)
        {
            colTarih.FillWeight = 105;
        }

        foreach (DataGridViewRow row in _dgvSonKayitlar.Rows)
        {
            object? durumDegeri = row.Cells["Durum"].Value;
            string? durum = durumDegeri != null ? durumDegeri.ToString() : null;
            if (durum == "Reddedildi")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(254, 242, 242);
                row.DefaultCellStyle.ForeColor = UiStil.HataKirmizi;
            }
            else if (durum == "Kabul Edildi")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(240, 253, 244);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(21, 128, 61);
            }
        }
    }

    private void CmbArac_SelectedIndexChanged(object? sender, EventArgs e)
    {
        Arac? secili = _cmbArac.SelectedItem as Arac;
        if (secili != null)
        {
            _txtSonBakimKm.Text = $"{secili.SonBakimKm:N0} km";
            _txtBakimPeriyodu.Text = $"{secili.BakimPeriyoduKm:N0} km";
            _numGuncelKm.Value = Math.Min(_numGuncelKm.Maximum, Math.Max(0, secili.GuncelKm));
        }
    }

    private void CmbIslemTuru_SelectedIndexChanged(object? sender, EventArgs e)
    {
        IslemTuruOzetiGuncelle();
    }

    private void IslemTuruOzetiGuncelle()
    {
        ServisIslemTuru? tur = _cmbIslemTuru.SelectedItem as ServisIslemTuru;
        if (tur == null)
        {
            return;
        }

        int temelSure = tur.TahminiSureHesapla(0);
        decimal temelIscilik = tur.IscilikUcretiHesapla(0);
        string ozet =
            $"Temel Süre: {tur.TemelTamirSuresiSaat} saat  |  Parça Başına Ek: +{tur.ParcaBasinaEkSaat:0.##} saat\n" +
            $"Saatlik İşçilik: {tur.SaatlikIscilikUcreti:N2} TL  |  Temel ({temelSure} saat): {temelIscilik:N2} TL";
        if (!string.IsNullOrWhiteSpace(tur.OzelKuralAciklamasi))
        {
            ozet += "\n" + tur.OzelKuralAciklamasi;
        }

        _lblIslemOzet.Text = ozet;
    }

    private void BtnHizliArac_Click(object? sender, EventArgs e)
    {
        using HizliAracForm form = new HizliAracForm(_servisler);
        if (form.ShowDialog(this) == DialogResult.OK && form.EklenenArac != null)
        {
            Yenile();
            int index = -1;
            for (int i = 0; i < _araclar.Count; i++)
            {
                if (_araclar[i].Id == form.EklenenArac.Id)
                {
                    index = i;
                    break;
                }
            }

            if (index >= 0)
            {
                _cmbArac.SelectedIndex = index;
            }
        }
    }

    private void BtnKontrolEt_Click(object? sender, EventArgs e)
    {
        Arac? seciliArac = _cmbArac.SelectedItem as Arac;
        if (seciliArac == null)
        {
            UiStil.MesajGoster(false, "Lütfen önce bir araç seçiniz.");
            return;
        }

        ServisIslemTuru? seciliTur = _cmbIslemTuru.SelectedItem as ServisIslemTuru;
        if (seciliTur == null)
        {
            UiStil.MesajGoster(false, "Lütfen bir işlem/arıza türü seçiniz.");
            return;
        }

        IslemSonucu<ServisKaydi> sonuc = _servisler.ServisService.AracKabulEt(
            seciliArac.Id,
            (int)_numGuncelKm.Value,
            seciliTur.Kod,
            _txtSikayet.Text);

        if (!sonuc.Basarili || sonuc.Veri == null)
        {
            _pnlSonuc.BackColor = Color.FromArgb(254, 242, 242);
            _lblSonuc.ForeColor = UiStil.HataKirmizi;
            _lblSonuc.Text = sonuc.Mesaj;
            UiStil.MesajGoster(false, sonuc.Mesaj);
            return;
        }

        bool kabulEdildi = sonuc.Veri.Durum == ServisDurumu.KabulEdildi;
        if (kabulEdildi)
        {
            _pnlSonuc.BackColor = Color.FromArgb(240, 253, 244);
            _lblSonuc.ForeColor = UiStil.BasariYesil;
            _lblSonuc.Text = sonuc.Mesaj;
            _txtSikayet.Clear();
        }
        else
        {
            _pnlSonuc.BackColor = Color.FromArgb(254, 242, 242);
            _lblSonuc.ForeColor = UiStil.HataKirmizi;
            _lblSonuc.Text = sonuc.Mesaj;
        }

        UiStil.MesajGoster(kabulEdildi, sonuc.Mesaj, kabulEdildi ? "Servis Kabul Edildi" : "Servis Kabul Reddedildi");
        SonKayitlariYukle();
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
        if (kontrol.Margin == new Padding(3))
        {
            kontrol.Margin = new Padding(0, 6, 0, 6);
        }

        layout.Controls.Add(lbl, 0, satir);
        layout.Controls.Add(kontrol, 1, satir);
    }
}
