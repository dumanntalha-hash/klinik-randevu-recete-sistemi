# Tahlil Laboratuvarı

Bir laboratuvarda numune kabulünü, test sonuçlarını ve test ücretlerini yöneten C# konsol uygulaması.

| | |
|---|---|
| Ders | BMB203 · Nesneye Yönelik Programlama · Dönem Ödevi |
| Öğrenci | Muhammet Talha Duman — 1240606018 |
| Proje | 33 · Tahlil Laboratuvarı |
| Dil | C# (.NET 8) |

## Parametreler

| Kapasite | Eşik | Birim fiyat | Oran |
|---|---|---|---|
| 50 | 8 saat | 90 TL | %10 |

## Çalıştırma

```bash
dotnet run
```

## Klasör Yapısı

```
├── TahlilLaboratuvari.csproj
├── Program.cs                 # Main senaryosu
├── Laboratuvar.cs             # Numune kayıtlarını yöneten sınıf
├── Modeller/
│   ├── Numune.cs              # abstract taban sınıf
│   ├── KanTesti.cs
│   ├── IdrarTesti.cs
│   ├── GenetikTest.cs
│   ├── NumuneDurumu.cs        # enum
│   └── DurumMakinesi.cs       # izin verilen geçişler
├── Istisnalar/
│   ├── SonucKilitliException.cs
│   ├── BarkodCakismasiException.cs
│   ├── DurumGecisiException.cs
│   └── NumuneGecersizException.cs
├── Tarifeler/
│   ├── IZamanTarifesi.cs
│   ├── NormalTarife.cs
│   ├── GeceTarifesi.cs
│   └── HaftaSonuTarifesi.cs
└── Filtreler/
    ├── IFiltre.cs
    ├── TurFiltresi.cs
    ├── TutarAraligiFiltresi.cs
    ├── DurumFiltresi.cs
    ├── VeFiltre.cs
    └── VeyaFiltre.cs
```

## A. Sınıf Modeli

`Numune` soyut sınıftır; `Id`, `BarkodNo`, `HastaNo` alanları `private` tutulur ve doğrulama yapan property'ler üzerinden erişilir.

**Ücret formülü:** `birim fiyat (90 TL) × test × tür katsayısı`

| Sınıf | Kendi alanı | Geçerli aralık | Katsayı | Not |
|---|---|---|---|---|
| `KanTesti` | `TupSayisi` | 1–6 | 1,25 | |
| `IdrarTesti` | `HacimMl` | 10–100 | 1,25 | `HacimMl > 84` ise %10 ek |
| `GenetikTest` | `GenSayisi` | 1–50 | 1,00 | |

Her alt sınıf `base(...)` ile üst sınıf constructor'ını çağırır, `Hesapla()` ve `ToString()` metotlarını override eder.
`Laboratuvar` sınıfı `NumuneKabul()`, `TestHesapla()`, `SonucGir()`, `IptalEt()` ve `Filtrele()` işlemlerini sunar; iç liste dışarıya yalnızca `IReadOnlyList` olarak açılır.

Sınıf diyagramı: [docs/sinif-diyagrami.md](docs/sinif-diyagrami.md)

## B. İş Kuralları

| Kural | Uygulandığı yer | İhlalde |
|---|---|---|
| Sonucu onaylanmış teste değer girilemez | `Laboratuvar.TestHesapla`, `Numune.SonucuOnayla` | `SonucKilitliException` |
| Numune, alındıktan 8 saat sonra geçersizdir | `Laboratuvar.NumuneKabul`, `TestHesapla` | `NumuneGecersizException` |
| Aynı barkodla iki numune olamaz | `Laboratuvar.NumuneKabul` | `BarkodCakismasiException` |

## C. Özel İstisnalar

`SonucKilitliException`, `BarkodCakismasiException`, `DurumGecisiException`, `NumuneGecersizException` — hepsi `Exception`'dan türer, anlamlı mesaj ve ilgili değeri (`BarkodNo`, `Mevcut`/`Hedef` durum, `GecenSaat`) taşır.

## D. Strateji Arayüzü ve DI

`IZamanTarifesi.Carpan(saat, gun)`

| Tarife | Kural | Çarpan |
|---|---|---|
| `NormalTarife` | her zaman | 1,00 |
| `GeceTarifesi` | 22:00–06:00 | 0,90 (%10 indirim) |
| `HaftaSonuTarifesi` | Cumartesi, Pazar | 1,10 (%10 zam) |

`Laboratuvar` tarifeyi constructor'dan alır; `TarifeDegistir()` ile çalışma sırasında değiştirilebilir.

## E. Ek Görevler

**Durum makinesi** — `NumuneDurumu` enum'u; geçişler yalnızca `DurumMakinesi.GecisGecerliMi()` içinde tanımlıdır, geçersiz geçiş `DurumGecisiException` fırlatır.

```mermaid
stateDiagram-v2
    [*] --> Beklemede : NumuneKabul
    Beklemede --> Aktif : TestHesapla
    Aktif --> Kapandi : SonucGir
    Beklemede --> Iptal : IptalEt
    Aktif --> Iptal : IptalEt
```

**Birleşik filtre** — `IFiltre` arayüzü; `TurFiltresi<T>`, `TutarAraligiFiltresi`, `DurumFiltresi` somut filtreleri `VeFiltre` / `VeyaFiltre` ile birleştirilir.
