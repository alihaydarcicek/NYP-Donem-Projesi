namespace OncuOtoServis.UI;

internal static class UiStil
{
    public static readonly Color AnaLacivert = Color.FromArgb(24, 49, 83);
    public static readonly Color VurguMavi = Color.FromArgb(37, 99, 235);
    public static readonly Color BasariYesil = Color.FromArgb(22, 163, 74);
    public static readonly Color HataKirmizi = Color.FromArgb(220, 38, 38);
    public static readonly Color UyariTuruncu = Color.FromArgb(217, 119, 6);
    public static readonly Color ArkaPlanAcik = Color.FromArgb(244, 246, 249);
    public static readonly Color KartBeyaz = Color.White;
    public static readonly Color SinirGri = Color.FromArgb(215, 220, 228);
    public static readonly Color YaziKoyu = Color.FromArgb(30, 41, 59);
    public static readonly Color YaziSoluk = Color.FromArgb(100, 116, 139);

    public static readonly Font AnaFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
    public static readonly Font KalinFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
    public static readonly Font BaslikFont = new Font("Segoe UI", 14f, FontStyle.Bold);
    public static readonly Font AltBaslikFont = new Font("Segoe UI", 10.5f, FontStyle.Bold);
    public static readonly Font BuyukTutarFont = new Font("Segoe UI", 12.5f, FontStyle.Bold);

    public static Button ButonOlustur(string metin, Color arkaPlan, int genislik = 140, int yukseklik = 34)
    {
        return new Button
        {
            Text = metin,
            BackColor = arkaPlan,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = KalinFont,
            Width = genislik,
            Height = yukseklik,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
            FlatAppearance = { BorderSize = 0 }
        };
    }

    public static void GridStilUygula(DataGridView grid)
    {
        grid.BackgroundColor = KartBeyaz;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Color.FromArgb(230, 234, 240);
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 32;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = AnaLacivert,
            ForeColor = Color.White,
            Font = KalinFont,
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(4, 0, 4, 0)
        };
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = KartBeyaz,
            ForeColor = YaziKoyu,
            Font = AnaFont,
            SelectionBackColor = Color.FromArgb(219, 234, 254),
            SelectionForeColor = YaziKoyu,
            Padding = new Padding(4, 0, 4, 0)
        };
        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = YaziKoyu,
            Font = AnaFont,
            SelectionBackColor = Color.FromArgb(219, 234, 254),
            SelectionForeColor = YaziKoyu,
            Padding = new Padding(4, 0, 4, 0)
        };
        grid.RowTemplate.Height = 28;
    }

    public static void MesajGoster(bool basarili, string mesaj, string baslik = "Bilgi")
    {
        MessageBox.Show(
            mesaj,
            basarili ? baslik : "Uyarı / Hata",
            MessageBoxButtons.OK,
            basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }

    public sealed class ComboSecenek<T>
    {
        public T Deger { get; }
        public string Metin { get; }

        public ComboSecenek(T deger, string metin)
        {
            Deger = deger;
            Metin = metin;
        }

        public override string ToString()
        {
            return Metin;
        }
    }
}
