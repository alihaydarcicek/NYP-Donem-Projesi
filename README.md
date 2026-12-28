# Öncü Oto Servis – Özel Oto Servis ve Bakım Kabul Sistemi

**Grup / Geliştirici:** G15 – Ali Haydar Çiçek (Bireysel Proje)  
**Ders:** Bursa Uludağ Üniversitesi YBS – IYZ2209 Nesne Yönelimli Programlama Dönem Projesi  
**Teknoloji Yığını:** C#, .NET 8, Windows Forms (WinForms), MySQL (`MySqlConnector`)

---

## 1. Proje Özeti

Öncü Oto Servis uygulaması; özel oto servislerin araç kabul, kilometre (KM) bazlı periyodik bakım uygunluk kontrolü, usta atama ve iş yükü takibi, yedek parça stok düşümü/iadesi (MySQL Transaction ile), çok biçimli tamir süresi ve işçilik hesabı ile araç teslim süreçlerini tek bir masaüstü uygulamasında yönetir.

ORM kullanılmamış olup tüm veri tabanı işlemleri `MySqlConnector` üzerinden **parametreli SQL (`@Parametre`)** sorgularıyla yürütülmektedir.

---

## 2. Çok Katmanlı Mimari (`OncuOtoServis.sln`)

| Proje | Hedef | Sorumluluk | Referansları |
|---|---|---|---|
| `OncuOtoServis.Entities` | `net8.0` | Model sınıfları, enum'lar, soyut/somut işlem türü sınıfları, `I...Repository` arayüzleri | Yok |
| `OncuOtoServis.DAL` | `net8.0` | `DbConnectionFactory` ve MySQL repository uygulamaları (`MySqlConnector`) | `Entities` |
| `OncuOtoServis.BLL` | `net8.0` | İş kuralları, doğrulamalar, çok biçimli hesap orkestrasyonu ve `ServiceContainer` | `Entities`, `DAL` |
| `OncuOtoServis.UI` | `net8.0-windows` | Windows Forms arayüz ekranları (yalnızca BLL servislerini çağırır) | `BLL`, `Entities` |

> `OncuOtoServis.UI` projesinin `OncuOtoServis.DAL` projesine hiçbir referansı yoktur.

---

## 3. Uygulanan NYP İlkeleri

1. **Sınıf ve Nesne:** `Arac`, `Usta`, `Parca`, `ServisKaydi`, `ServisParcaKalemi`, `IslemSonucu`, `IslemSonucu<T>`.
2. **Kapsülleme (Encapsulation):**
   - `ServisKaydi` üzerindeki `Durum`, `TahminiTamirSuresiSaat`, `IscilikUcreti`, `ParcaToplami`, `GenelToplam`, `TeslimTarihi`, `RedNedeni` alanları `private set` ile korunur; geçişler yalnızca `KabulEt`, `Reddet`, `UstayaAta`, `IslemeAl`, `MaliyetVeSureGuncelle`, `Tamamla` ve `TeslimEt` metotlarıyla yapılır.
   - `Parca.StokAdedi` yalnızca `StokDus(int)` ve `StokEkle(int)` metotlarıyla doğrulamalı değiştirilir.
   - `Arac.SonBakimKm` ve `GuncelKm` yalnızca doğrulamalı metotlarla güncellenir.
3. **Soyutlama (Abstraction):** `IAracRepository`, `IUstaRepository`, `IParcaRepository`, `IServisKaydiRepository` arayüzleri `Entities/Interfaces` altında tanımlıdır. BLL yalnızca bu arayüzlere bağımlıdır.
4. **Kalıtım (Inheritance):** `ServisIslemTuru` soyut temel sınıfından `PeriyodikBakimIslem`, `MekanikArizaIslem` ve `AgirMotorOnarimIslem` sınıfları türetilmiştir.
5. **Çok Biçimlilik (Polymorphism):** `ServisIslemTuruFabrikasi.Olustur(IslemTuruKodu)` metodu uygun alt sınıfı üst tip (`ServisIslemTuru`) olarak döndürür; BLL aynı `TahminiSureHesapla(int)` ve `IscilikUcretiHesapla(int)` çağrılarıyla türe göre farklı süre ve işçilik hesaplar:
   - **Periyodik Bakım:** Temel 2 saat, parça başı +0,25 saat, saatlik 600,00 TL (`4+` parça değişiminde **%10 işçilik indirimi**)
   - **Mekanik Arıza:** Temel 5 saat, parça başı +0,50 saat, saatlik 850,00 TL
   - **Ağır Motor Onarımı:** Temel 12 saat, parça başı +1,00 saat, saatlik 1.200,00 TL (`3+` parça değişiminde **+2 saat motor test ve kalibrasyon süresi**)
6. **Sınıflar Arası İlişkiler (1-N):**
   - `Arac` 1 — N `ServisKaydi`
   - `Usta` 1 — N `ServisKaydi`
   - `ServisKaydi` 1 — N `ServisParcaKalemi`
   - `Parca` 1 — N `ServisParcaKalemi`

---

## 4. Temel İş Kuralları

- **KM Kontrolü:** Güncel KM sıfırdan büyük olmalı ve hem `Arac.SonBakimKm` hem de `Arac.GuncelKm` değerinden küçük olmamalıdır.
- **Periyodik Bakım Eşiği:** Varsayılan bakım periyodu `10.000 km`'dir. `(GuncelKm - SonBakimKm) < BakimPeriyoduKm` ise periyodik bakım talebi `Reddedildi` durumuyla ve kalan KM açıklamasıyla kaydedilir. Mekanik arıza ve ağır motor onarımlarında KM geçerliyse periyodik eşik aranmaz.
- **Çift Aktif Kayıt Engeli:** Aktif (`KabulEdildi` veya `Islemde`) kaydı olan bir araca ikinci aktif servis kaydı açılamaz.
- **Kabul İptali ve Stok İadesi:** Henüz işleme alınmamış (`KabulEdildi`) servis kayıtları iptal edilip `Reddedildi` durumuna alınabilir; varsa eklenmiş parçalar MySQL Transaction ile otomatik olarak stoğa iade edilir.
- **Pasife Alma ve Tekrar Aktif Etme:** Araç, parça ve usta kayıtları silinmek yerine pasife alınabilir ve gerektiğinde tekrar aktif edilebilir.
- **Usta Kapasitesi:** Sistemde varsayılan olarak 2 usta (`Ahmet Yılmaz`, `Mehmet Kaya`) gelir. Her usta aynı anda en fazla **3 aktif (`Islemde`)** araç alabilir.
- **Atomik Stok Yönetimi:** Servise parça ekleme (stok düşme) ve parça çıkarma (stok iade) işlemleri tek bir **MySQL Transaction** içinde yapılır; stok yetersizse işlem geri alınır ve veri bütünlüğü korunur.
- **Tamamlama ve Teslim:** Bakım tamamlanmadan teslim edilemez; `PeriyodikBakim` tamamlandığında `Arac.SonBakimKm` giriş KM değerine güncellenir. Teslim edilen araç ikinci kez teslim edilemez ve değiştirilemez.
- **Kritik Stok:** Stoğu `5` ve altında olan parçalar kritik stok filtresinde ve kırmızı renkle vurgulanır.

---

## 5. Kurulum ve Çalıştırma

### 5.1 MySQL Veri Tabanı Kurulumu
Fakülte laboratuvar MySQL 8.0 sunucusu (`172.21.54.250:30306`) kampüs iç ağındadır; kampüs dışından erişim için Uludağ Üniversitesi **Check Point VPN (`vpn.uludag.edu.tr`)** bağlantısının açık olması gerekir.

phpMyAdmin (`http://172.21.54.250:30307`), MySQL Workbench veya MySQL CLI üzerinden kendi veritabanınızı (`db_<OgrenciNumaraniz>`) seçip sırasıyla aşağıdaki iki dosyayı çalıştırın:
1. `database/schema.sql`
2. `database/seed.sql`

### 5.2 Bağlantı Ayarları
`OncuOtoServis.UI/appsettings.example.json` dosyasını aynı klasöre `appsettings.json` adıyla kopyalayın ve kendi öğrenci numaranızı/parolanızı girin:

```json
{
  "ConnectionStrings": {
    "MySqlConnection": "Server=172.21.54.250;Port=30306;Database=db_OGRENCI_NUMARANIZ;User ID=OGRENCI_NUMARANIZ;Password=PAROLA;Charset=utf8mb4;SslMode=Preferred;"
  }
}
```

> `appsettings.json` dosyası `.gitignore` içinde yer alır ve depoya eklenmez.

### 5.3 Derleme ve Çalıştırma
```bash
dotnet restore OncuOtoServis.sln
dotnet build OncuOtoServis.sln
dotnet run --project OncuOtoServis.UI
```

---

## 6. Uygulama Ekranları

### 6.1 Araç Kabul ve KM Kontrolü
Araç seçimi, hızlı araç ekleme, KM eşiği kontrolü, çok biçimli temel süre/işçilik önizlemesi ve renkli Kabul/Red sonuç listesi.

![Araç Kabul ve KM Kontrolü](docs/screenshots/01-arac-kabul.png)

### 6.2 Servis İşlemleri
Plaka/müşteri arama, durum/usta/işlem türü filtreleri, usta atama, kabul edilmiş kaydı iptal etme (stok iadeli), parça ekleme/çıkarma (stok düşüm/iade), fiyat özeti, bakım tamamlama ve teslim.

![Servis İşlemleri](docs/screenshots/02-servis-islemleri.png)

### 6.3 Araç Yönetimi
Araç ekleme, listeleme, güncelleme, pasife alma/aktif etme ve plaka/müşteri araması.

![Araç Yönetimi](docs/screenshots/03-arac-yonetimi.png)

### 6.4 Parça ve Stok Yönetimi
Parça ekleme, listeleme, güncelleme, stok artırma, pasife alma/aktif etme, arama ve kritik stok (`≤ 5`) vurgusu.

![Parça ve Stok Yönetimi](docs/screenshots/04-parca-stok.png)

### 6.5 Ustalar ve İş Yükü
Usta CRUD işlemleri, pasife alma/aktif etme, aktif araç kapasitesi (`en fazla 3`), toplam tahmini çalışma saati ve seçili ustanın aktif araç listesi.

![Ustalar ve İş Yükü](docs/screenshots/05-ustalar-is-yuku.png)
