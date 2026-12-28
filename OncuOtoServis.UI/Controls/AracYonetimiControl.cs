using OncuOtoServis.BLL;
using OncuOtoServis.Entities.Models;

namespace OncuOtoServis.UI.Controls;

public sealed class AracYonetimiControl : UserControl
{
    private readonly ServiceContainer _servisler;
    private readonly TextBox _txtArama;
    private readonly CheckBox _chkPasifGoster;
    private readonly DataGridView _dgvAraclar;

    private readonly TextBox _txtPlaka;
    private readonly TextBox _txtMarka;
    private readonly TextBox _txtModel;
    private readonly NumericUpDown _numModelYili;
    private readonly TextBox _txtMusteriAdi;
    private readonly TextBox _txtTelefon;
    private readonly NumericUpDown _numSonBakimKm;
    private readonly NumericUpDown _numGuncelKm;
    private readonly NumericUpDown _numBakimPeriyodu;
    private readonly Button _btnDurumDegistir;

    private int? _seciliAracId;
    private bool _seciliAracAktif = true;
    private List<Arac> _araclar = new List<Arac>();

    private sealed class AracSatiri
    {
        public int Id { get; set; }
        public string Plaka { get; set; } = string.Empty;
        public string Marka { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Yıl { get; set; }
        public string Müşteri { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string SonBakımKM { get; set; } = string.Empty;
        public string GüncelKM { get; set; } = string.Empty;
        public string PeriyotKM { get; set; } = string.Empty;
        public string Durum { get; set; } = string.Empty;
    }

    public AracYonetimiControl(ServiceContainer servisler)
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
            Text = " Kayıtlı Araçlar ",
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
        Label lblAra = new Label() { Text = "Ara (Plaka/Müşteri):", AutoSize = true, Margin = new Padding(0, 8, 6, 0), Font = UiStil.KalinFont };
        _txtArama = new TextBox { Width = 200, Margin = new Padding(0, 4, 8, 0) };
        _txtArama.KeyDown += TxtArama_KeyDown;
        Button btnAra = UiStil.ButonOlustur("Ara", UiStil.VurguMavi, 74, 28);
        btnAra.Margin = new Padding(0, 2, 12, 0);
        btnAra.Click += BtnAra_Click;
        _chkPasifGoster = new CheckBox { Text = "Pasifleri Göster", AutoSize = true, Margin = new Padding(0, 7, 0, 0) };
        _chkPasifGoster.CheckedChanged += ChkPasifGoster_CheckedChanged;
        aramaPanel.Controls.AddRange(new Control[] { lblAra, _txtArama, btnAra, _chkPasifGoster });

        _dgvAraclar = new DataGridView { Dock = DockStyle.Fill };
        UiStil.GridStilUygula(_dgvAraclar);
        _dgvAraclar.SelectionChanged += DgvAraclar_SelectionChanged;

        listeLayout.Controls.Add(aramaPanel, 0, 0);
        listeLayout.Controls.Add(_dgvAraclar, 0, 1);
        grpListe.Controls.Add(listeLayout);

        GroupBox grpForm = new GroupBox()
        {
            Text = " Araç Bilgileri ",
            Dock = DockStyle.Fill,
            Font = UiStil.AltBaslikFont,
            ForeColor = UiStil.AnaLacivert,
            BackColor = UiStil.KartBeyaz,
            Padding = new Padding(14)
        };

        TableLayoutPanel formLayout = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 11, Font = UiStil.AnaFont };
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130f));
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        for (int i = 0; i < 9; i++)
        {
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
        }

        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88f));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        _txtPlaka = new TextBox { Dock = DockStyle.Fill, CharacterCasing = CharacterCasing.Upper };
        _txtMarka = new TextBox { Dock = DockStyle.Fill };
        _txtModel = new TextBox { Dock = DockStyle.Fill };
        _numModelYili = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1950, Maximum = DateTime.Now.Year + 1, Value = Math.Min(2022, DateTime.Now.Year) };
        _txtMusteriAdi = new TextBox { Dock = DockStyle.Fill };
        _txtTelefon = new TextBox { Dock = DockStyle.Fill };
        _numSonBakimKm = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0, Maximum = 2000000, ThousandsSeparator = true };
        _numGuncelKm = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0, Maximum = 2000000, ThousandsSeparator = true };
        _numBakimPeriyodu = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1000, Maximum = 100000, Increment = 1000, ThousandsSeparator = true, Value = 10000 };

        SatirEkle(formLayout, 0, "Plaka:", _txtPlaka);
        SatirEkle(formLayout, 1, "Marka:", _txtMarka);
        SatirEkle(formLayout, 2, "Model:", _txtModel);
        SatirEkle(formLayout, 3, "Model Yılı:", _numModelYili);
        SatirEkle(formLayout, 4, "Müşteri Adı:", _txtMusteriAdi);
        SatirEkle(formLayout, 5, "Telefon:", _txtTelefon);
        SatirEkle(formLayout, 6, "Son Bakım KM:", _numSonBakimKm);
        SatirEkle(formLayout, 7, "Güncel KM:", _numGuncelKm);
        SatirEkle(formLayout, 8, "Periyot (KM):", _numBakimPeriyodu);

        TableLayoutPanel butonGrid = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Margin = new Padding(0, 8, 0, 0) };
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

        formLayout.Controls.Add(butonGrid, 0, 9);
        formLayout.SetColumnSpan(butonGrid, 2);

        grpForm.Controls.Add(formLayout);

        anaLayout.Controls.Add(grpListe, 0, 0);
        anaLayout.Controls.Add(grpForm, 1, 0);
        Controls.Add(anaLayout);
    }

    public void Yenile(int? seciliId = null)
    {
        int? hedefId = seciliId ?? _seciliAracId;
        IslemSonucu<List<Arac>> sonuc = _servisler.AracService.Listele(_txtArama.Text, !_chkPasifGoster.Checked);
        if (!sonuc.Basarili || sonuc.Veri == null)
        {
            _araclar = new List<Arac>();
            _dgvAraclar.DataSource = null;
            return;
        }

        _araclar = sonuc.Veri;
        List<AracSatiri> satirlar = new List<AracSatiri>();
        foreach (Arac a in _araclar)
        {
            AracSatiri satir = new AracSatiri();
            satir.Id = a.Id;
            satir.Plaka = a.Plaka;
            satir.Marka = a.Marka;
            satir.Model = a.Model;
            satir.Yıl = a.ModelYili;
            satir.Müşteri = a.MusteriAdi;
            satir.Telefon = a.MusteriTelefon;
            satir.SonBakımKM = $"{a.SonBakimKm:N0}";
            satir.GüncelKM = $"{a.GuncelKm:N0}";
            satir.PeriyotKM = $"{a.BakimPeriyoduKm:N0}";
            satir.Durum = a.Aktif ? "Aktif" : "Pasif";
            satirlar.Add(satir);
        }

        _dgvAraclar.DataSource = satirlar;
        DataGridViewColumn? colId = _dgvAraclar.Columns["Id"];
        if (colId != null)
        {
            colId.Visible = false;
        }

        KolonAyarla("Plaka", "Plaka", 102);
        KolonAyarla("Marka", "Marka", 88);
        KolonAyarla("Model", "Model", 78);
        KolonAyarla("Yıl", "Yıl", 66);
        KolonAyarla("Müşteri", "Müşteri", 105);
        KolonAyarla("Telefon", "Telefon", 112);
        KolonAyarla("SonBakımKM", "Son KM", 85);
        KolonAyarla("GüncelKM", "Güncel KM", 92);
        KolonAyarla("PeriyotKM", "Periyot", 78);
        KolonAyarla("Durum", "Durum", 72);

        bool secildi = false;
        if (hedefId.HasValue)
        {
            foreach (DataGridViewRow row in _dgvAraclar.Rows)
            {
                object? idDegeri = row.Cells["Id"].Value;
                if (idDegeri != null && idDegeri is int && (int)idDegeri == hedefId.Value)
                {
                    row.Selected = true;
                    _dgvAraclar.CurrentCell = row.Cells["Plaka"];
                    secildi = true;
                    break;
                }
            }
        }

        if (!secildi && _dgvAraclar.Rows.Count > 0)
        {
            _dgvAraclar.Rows[0].Selected = true;
            _dgvAraclar.CurrentCell = _dgvAraclar.Rows[0].Cells["Plaka"];
        }
    }

    private void KolonAyarla(string kolonAdi, string baslik, float agirlik)
    {
        DataGridViewColumn? col = _dgvAraclar.Columns[kolonAdi];
        if (col != null)
        {
            col.HeaderText = baslik;
            col.FillWeight = agirlik;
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

    private void ChkPasifGoster_CheckedChanged(object? sender, EventArgs e)
    {
        Yenile();
    }

    private void BtnTemizle_Click(object? sender, EventArgs e)
    {
        FormuTemizle();
    }

    private void DgvAraclar_SelectionChanged(object? sender, EventArgs e)
    {
        if (_dgvAraclar.CurrentRow == null)
        {
            return;
        }

        object? idDegeri = _dgvAraclar.CurrentRow.Cells["Id"].Value;
        if (idDegeri == null || !(idDegeri is int))
        {
            return;
        }

        int id = (int)idDegeri;
        Arac? secili = null;
        foreach (Arac a in _araclar)
        {
            if (a.Id == id)
            {
                secili = a;
                break;
            }
        }

        if (secili == null)
        {
            return;
        }

        _seciliAracId = secili.Id;
        _seciliAracAktif = secili.Aktif;
        DurumButonunuGuncelle(secili.Aktif);
        _txtPlaka.Text = secili.Plaka;
        _txtMarka.Text = secili.Marka;
        _txtModel.Text = secili.Model;
        _numModelYili.Value = Math.Clamp(secili.ModelYili, _numModelYili.Minimum, _numModelYili.Maximum);
        _txtMusteriAdi.Text = secili.MusteriAdi;
        _txtTelefon.Text = secili.MusteriTelefon;
        _numSonBakimKm.Value = Math.Clamp(secili.SonBakimKm, _numSonBakimKm.Minimum, _numSonBakimKm.Maximum);
        _numGuncelKm.Value = Math.Clamp(secili.GuncelKm, _numGuncelKm.Minimum, _numGuncelKm.Maximum);
        _numBakimPeriyodu.Value = Math.Clamp(secili.BakimPeriyoduKm, _numBakimPeriyodu.Minimum, _numBakimPeriyodu.Maximum);
    }

    private void BtnEkle_Click(object? sender, EventArgs e)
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

        UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Araç Ekleme");
        if (sonuc.Basarili)
        {
            FormuTemizle();
            Yenile();
        }
    }

    private void BtnGuncelle_Click(object? sender, EventArgs e)
    {
        if (!_seciliAracId.HasValue)
        {
            UiStil.MesajGoster(false, "Lütfen listeden güncellenecek aracı seçiniz.");
            return;
        }

        IslemSonucu sonuc = _servisler.AracService.Guncelle(
            _seciliAracId.Value,
            _txtPlaka.Text,
            _txtMarka.Text,
            _txtModel.Text,
            (int)_numModelYili.Value,
            _txtMusteriAdi.Text,
            _txtTelefon.Text,
            (int)_numSonBakimKm.Value,
            (int)_numGuncelKm.Value,
            (int)_numBakimPeriyodu.Value);

        UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Araç Güncelleme");
        if (sonuc.Basarili)
        {
            Yenile(_seciliAracId);
        }
    }

    private void BtnPasifeAl_Click(object? sender, EventArgs e)
    {
        if (!_seciliAracId.HasValue)
        {
            UiStil.MesajGoster(false, "Lütfen listeden işlem yapılacak aracı seçiniz.");
            return;
        }

        if (_seciliAracAktif)
        {
            DialogResult onay = MessageBox.Show(
                $"'{_txtPlaka.Text}' plakalı aracı pasife almak istediğinize emin misiniz?",
                "Pasife Alma Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
            {
                return;
            }

            IslemSonucu sonuc = _servisler.AracService.PasifeAl(_seciliAracId.Value);
            UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Pasife Alma");
            if (sonuc.Basarili)
            {
                int hedefId = _seciliAracId.Value;
                FormuTemizle();
                Yenile(_chkPasifGoster.Checked ? hedefId : null);
            }
        }
        else
        {
            DialogResult onay = MessageBox.Show(
                $"'{_txtPlaka.Text}' plakalı aracı tekrar aktif etmek istediğinize emin misiniz?",
                "Aktif Etme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
            {
                return;
            }

            IslemSonucu sonuc = _servisler.AracService.AktifEt(_seciliAracId.Value);
            UiStil.MesajGoster(sonuc.Basarili, sonuc.Mesaj, "Aktif Etme");
            if (sonuc.Basarili)
            {
                Yenile(_seciliAracId);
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
        _seciliAracId = null;
        _seciliAracAktif = true;
        DurumButonunuGuncelle(true);
        _txtPlaka.Clear();
        _txtMarka.Clear();
        _txtModel.Clear();
        _numModelYili.Value = Math.Min(2022, DateTime.Now.Year);
        _txtMusteriAdi.Clear();
        _txtTelefon.Clear();
        _numSonBakimKm.Value = 0;
        _numGuncelKm.Value = 0;
        _numBakimPeriyodu.Value = 10000;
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
