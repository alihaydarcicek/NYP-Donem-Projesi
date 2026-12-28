using OncuOtoServis.BLL;
using OncuOtoServis.BLL.Services;
using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.UI.Controls;

public sealed class ParcaYonetimiControl : UserControl
{
    private readonly ServiceContainer _servisler;
    private readonly TextBox _txtArama;
    private readonly CheckBox _chkKritikStok;
    private readonly CheckBox _chkPasifGoster;
    private readonly DataGridView _dgvParcalar;

    private readonly TextBox _txtParcaKodu;
    private readonly TextBox _txtParcaAdi;
    private readonly NumericUpDown _numBirimFiyat;
    private readonly NumericUpDown _numBaslangicStok;
    private readonly NumericUpDown _numStokGiris;
    private readonly Button _btnDurumDegistir;

    private int? _seciliParcaId;
    private bool _seciliParcaAktif = true;
    private List<Parca> _parcalar = new List<Parca>();

    private sealed class ParcaSatiri
    {
        public int Id { get; set; }
        public string ParçaKodu { get; set; } = string.Empty;
        public string ParçaAdı { get; set; } = string.Empty;
        public decimal BirimFiyat { get; set; }
        public int Stok { get; set; }
        public string Durum { get; set; } = string.Empty;
    }

    public ParcaYonetimiControl(ServiceContainer servisler)
    {
        _servisler = servisler;
        BackColor = UiStil.ArkaPlanAcik;
        Font = UiStil.AnaFont;
        Padding = new Padding(12);

        TableLayoutPanel anaLayout = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        anaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        anaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 390f));

        GroupBox grpListe = new GroupBox()
        {
            Text = " Yedek Parça ve Stok Listesi ",
            Dock = DockStyle.Fill,
            Font = UiStil.AltBaslikFont,
            ForeColor = UiStil.AnaLacivert,
            BackColor = UiStil.KartBeyaz,
            Padding = new Padding(10),
            Margin = new Padding(0, 0, 10, 0)
        };

        TableLayoutPanel listeLayout = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Font = UiStil.AnaFont };
        listeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42f));
        listeLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        FlowLayoutPanel aramaPanel = new FlowLayoutPanel() { Dock = DockStyle.Fill, WrapContents = false };
        Label lblAra = new Label() { Text = "Ara:", AutoSize = true, Margin = new Padding(0, 8, 6, 0), Font = UiStil.KalinFont };
        _txtArama = new TextBox { Width = 185, Margin = new Padding(0, 4, 8, 0) };
        _txtArama.KeyDown += TxtArama_KeyDown;
        Button btnAra = UiStil.ButonOlustur("Ara", UiStil.VurguMavi, 70, 28);
        btnAra.Margin = new Padding(0, 2, 12, 0);
        btnAra.Click += BtnAra_Click;

        _chkKritikStok = new CheckBox { Text = $"Kritik Stok (<= {ParcaService.KritikStokEsigi})", AutoSize = true, Margin = new Padding(0, 7, 12, 0), Font = UiStil.KalinFont, ForeColor = UiStil.HataKirmizi };
        _chkKritikStok.CheckedChanged += ChkFiltre_CheckedChanged;

        _chkPasifGoster = new CheckBox { Text = "Pasifleri Göster", AutoSize = true, Margin = new Padding(0, 7, 0, 0) };
        _chkPasifGoster.CheckedChanged += ChkFiltre_CheckedChanged;

        aramaPanel.Controls.AddRange(new Control[] { lblAra, _txtArama, btnAra, _chkKritikStok, _chkPasifGoster });

        _dgvParcalar = new DataGridView { Dock = DockStyle.Fill };
        UiStil.GridStilUygula(_dgvParcalar);
        _dgvParcalar.SelectionChanged += DgvParcalar_SelectionChanged;

        listeLayout.Controls.Add(aramaPanel, 0, 0);
        listeLayout.Controls.Add(_dgvParcalar, 0, 1);
        grpListe.Controls.Add(listeLayout);

        GroupBox grpForm = new GroupBox()
        {
            Text = " Parça Bilgileri ve Stok Girişi ",
            Dock = DockStyle.Fill,
            Font = UiStil.AltBaslikFont,
            ForeColor = UiStil.AnaLacivert,
            BackColor = UiStil.KartBeyaz,
            Padding = new Padding(14)
        };

        TableLayoutPanel formLayout = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 8, Font = UiStil.AnaFont };
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145f));
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        _txtParcaKodu = new TextBox { Dock = DockStyle.Fill, CharacterCasing = CharacterCasing.Upper };
        _txtParcaAdi = new TextBox { Dock = DockStyle.Fill };
        _numBirimFiyat = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0, Maximum = 500000, DecimalPlaces = 2, ThousandsSeparator = true };
        _numBaslangicStok = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0, Maximum = 100000, Value = 10 };

        SatirEkle(formLayout, 0, "Parça Kodu:", _txtParcaKodu);
        SatirEkle(formLayout, 1, "Parça Adı:", _txtParcaAdi);
        SatirEkle(formLayout, 2, "Fiyat (TL):", _numBirimFiyat);
        SatirEkle(formLayout, 3, "Stok Adedi:", _numBaslangicStok);

        TableLayoutPanel butonGrid = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Margin = new Padding(0, 8, 0, 8) };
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

        formLayout.Controls.Add(butonGrid, 0, 4);
        formLayout.SetColumnSpan(butonGrid, 2);

        Label lblStokBaslik = new Label()
        {
            Text = "Seçili Parçaya Stok Girişi (Artırma):",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            Font = UiStil.KalinFont,
            ForeColor = UiStil.AnaLacivert
        };
        formLayout.Controls.Add(lblStokBaslik, 0, 5);
        formLayout.SetColumnSpan(lblStokBaslik, 2);

        _numStokGiris = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1, Maximum = 10000, Value = 5, Margin = new Padding(0, 6, 8, 6) };
        Button btnStokEkle = UiStil.ButonOlustur("Stoğa Ekle (+)", UiStil.UyariTuruncu, 150, 34);
        btnStokEkle.Dock = DockStyle.Fill;
        btnStokEkle.Margin = new Padding(0, 3, 0, 3);
        btnStokEkle.Click += BtnStokEkle_Click;

        formLayout.Controls.Add(_numStokGiris, 0, 6);
        formLayout.Controls.Add(btnStokEkle, 1, 6);

        grpForm.Controls.Add(formLayout);

        anaLayout.Controls.Add(grpListe, 0, 0);
        anaLayout.Controls.Add(grpForm, 1, 0);
        Controls.Add(anaLayout);
    }

    public void Yenile(int? seciliId = null)
    {
        int? hedefId = seciliId ?? _seciliParcaId;
        IslemSonucu<List<Parca>> sonuc = _servisler.ParcaService.Listele(_txtArama.Text, _chkKritikStok.Checked, !_chkPasifGoster.Checked);
        if (!sonuc.Basarili || sonuc.Veri == null)
        {
            _parcalar = new List<Parca>();
            _dgvParcalar.DataSource = null;
            return;
        }

        _parcalar = sonuc.Veri;
        List<ParcaSatiri> satirlar = new List<ParcaSatiri>();
        foreach (Parca p in _parcalar)
        {
            ParcaSatiri satir = new ParcaSatiri();
            satir.Id = p.Id;
            satir.ParçaKodu = p.ParcaKodu;
            satir.ParçaAdı = p.ParcaAdi;
            satir.BirimFiyat = p.BirimFiyat;
            satir.Stok = p.StokAdedi;
            if (p.Aktif)
            {
                satir.Durum = p.StokAdedi <= ParcaService.KritikStokEsigi ? "Kritik Stok" : "Aktif";
            }
            else
            {
                satir.Durum = "Pasif";
            }

            satirlar.Add(satir);
        }

        _dgvParcalar.DataSource = satirlar;
        DataGridViewColumn? colId = _dgvParcalar.Columns["Id"];
        if (colId != null)
        {
            colId.Visible = false;
        }

        DataGridViewColumn? colKod = _dgvParcalar.Columns["ParçaKodu"];
        if (colKod != null)
        {
            colKod.HeaderText = "Parça Kodu";
        }

        DataGridViewColumn? colAd = _dgvParcalar.Columns["ParçaAdı"];
        if (colAd != null)
        {
            colAd.HeaderText = "Parça Adı";
            colAd.FillWeight = 160;
        }

        DataGridViewColumn? colFiyat = _dgvParcalar.Columns["BirimFiyat"];
        if (colFiyat != null)
        {
            colFiyat.HeaderText = "Birim Fiyat (TL)";
            colFiyat.DefaultCellStyle.Format = "N2";
        }

        foreach (DataGridViewRow row in _dgvParcalar.Rows)
        {
            object? durumDegeri = row.Cells["Durum"].Value;
            if (durumDegeri != null && durumDegeri.ToString() == "Kritik Stok")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(254, 242, 242);
                row.DefaultCellStyle.ForeColor = UiStil.HataKirmizi;
            }
        }

        bool secildi = false;
        if (hedefId.HasValue)
        {
            foreach (DataGridViewRow row in _dgvParcalar.Rows)
            {
                object? idDegeri = row.Cells["Id"].Value;
                if (idDegeri != null && idDegeri is int && (int)idDegeri == hedefId.Value)
                {
                    row.Selected = true;
                    _dgvParcalar.CurrentCell = row.Cells["ParçaKodu"];
                    secildi = true;
                    break;
                }
            }
        }

        if (!secildi && _dgvParcalar.Rows.Count > 0)
        {
            _dgvParcalar.Rows[0].Selected = true;
            _dgvParcalar.CurrentCell = _dgvParcalar.Rows[0].Cells["ParçaKodu"];
        }
    }

    private void TxtArama_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            Yenile();
        }
    }

    private void BtnAra_Click(object? sender, EventArgs e)
    {
        Yenile();
    }

    private void ChkFiltre_CheckedChanged(object? sender, EventArgs e)
    {
        Yenile();
    }

    private void BtnTemizle_Click(object? sender, EventArgs e)
    {
        FormuTemizle();
    }

    private void DgvParcalar_SelectionChanged(object? sender, EventArgs e)
    {
        if (_dgvParcalar.CurrentRow == null)
        {
            return;
        }

        object? idDegeri = _dgvParcalar.CurrentRow.Cells["Id"].Value;
        if (idDegeri == null || !(idDegeri is int))
        {
            return;
        }

        int id = (int)idDegeri;
        Parca? secili = null;
        foreach (Parca p in _parcalar)
        {
            if (p.Id == id)
            {
                secili = p;
                break;
            }
        }

        if (secili == null)
        {
            return;
        }

        _seciliParcaId = secili.Id;
        _seciliParcaAktif = secili.Aktif;
        DurumButonunuGuncelle(secili.Aktif);
        _txtParcaKodu.Text = secili.ParcaKodu;
        _txtParcaAdi.Text = secili.ParcaAdi;
        _numBirimFiyat.Value = Math.Clamp(secili.BirimFiyat, _numBirimFiyat.Minimum, _numBirimFiyat.Maximum);
        _numBaslangicStok.Value = Math.Clamp(secili.StokAdedi, _numBaslangicStok.Minimum, _numBaslangicStok.Maximum);
        _numBaslangicStok.Enabled = false;
    }

    private void BtnEkle_Click(object? sender, EventArgs e)
    {
        IslemSonucu<Parca> sonuc = _servisler.ParcaService.Ekle(
            _txtParcaKodu.Text,
            _txtParcaAdi.Text,
            _numBirimFiyat.Value,
            (int)_numBaslangicStok.Value);

        UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Parça Ekleme");
        if (sonuc.Basarili)
        {
            FormuTemizle();
            Yenile();
        }
    }

    private void BtnGuncelle_Click(object? sender, EventArgs e)
    {
        if (!_seciliParcaId.HasValue)
        {
            UiStil.MesajGoster(false, "Lütfen listeden güncellenecek parçayı seçiniz.");
            return;
        }

        IslemSonucu sonuc = _servisler.ParcaService.Guncelle(
            _seciliParcaId.Value,
            _txtParcaKodu.Text,
            _txtParcaAdi.Text,
            _numBirimFiyat.Value);

        UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Parça Güncelleme");
        if (sonuc.Basarili)
        {
            Yenile(_seciliParcaId);
        }
    }

    private void BtnStokEkle_Click(object? sender, EventArgs e)
    {
        if (!_seciliParcaId.HasValue)
        {
            UiStil.MesajGoster(false, "Lütfen stok girişi yapılacak parçayı listeden seçiniz.");
            return;
        }

        IslemSonucu sonuc = _servisler.ParcaService.StokEkle(_seciliParcaId.Value, (int)_numStokGiris.Value);
        UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Stok Girişi");
        if (sonuc.Basarili)
        {
            Yenile(_seciliParcaId);
        }
    }

    private void BtnPasifeAl_Click(object? sender, EventArgs e)
    {
        if (!_seciliParcaId.HasValue)
        {
            UiStil.MesajGoster(false, "Lütfen listeden işlem yapılacak parçayı seçiniz.");
            return;
        }

        if (_seciliParcaAktif)
        {
            DialogResult onay = MessageBox.Show(
                $"'{_txtParcaAdi.Text}' parçasını pasife almak istediğinize emin misiniz?",
                "Pasife Alma Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
            {
                return;
            }

            IslemSonucu sonuc = _servisler.ParcaService.PasifeAl(_seciliParcaId.Value);
            UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Pasife Alma");
            if (sonuc.Basarili)
            {
                int hedefId = _seciliParcaId.Value;
                FormuTemizle();
                Yenile(_chkPasifGoster.Checked ? hedefId : null);
            }
        }
        else
        {
            DialogResult onay = MessageBox.Show(
                $"'{_txtParcaAdi.Text}' parçasını tekrar aktif etmek istediğinize emin misiniz?",
                "Aktif Etme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
            {
                return;
            }

            IslemSonucu sonuc = _servisler.ParcaService.AktifEt(_seciliParcaId.Value);
            UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Aktif Etme");
            if (sonuc.Basarili)
            {
                Yenile(_seciliParcaId);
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
        _seciliParcaId = null;
        _seciliParcaAktif = true;
        DurumButonunuGuncelle(true);
        _txtParcaKodu.Clear();
        _txtParcaAdi.Clear();
        _numBirimFiyat.Value = 0;
        _numBaslangicStok.Value = 10;
        _numBaslangicStok.Enabled = true;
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
