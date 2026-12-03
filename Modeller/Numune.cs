using TahlilLaboratuvari.Istisnalar;

namespace TahlilLaboratuvari.Modeller;

/// <summary>
/// Tüm numune türlerinin ortak soyut sınıfı.
/// Ücret formülü: birim fiyat (90 TL) × test sayısı × tür katsayısı.
/// </summary>
public abstract class Numune
{
    public const decimal BirimFiyat = 90m;
    public const int GecerlilikSaati = 8;

    private static int _sayac;

    private readonly int _id;
    private string _barkodNo = string.Empty;
    private string _hastaNo = string.Empty;
    private NumuneDurumu _durum = NumuneDurumu.Beklemede;
    private int _testSayisi;
    private decimal _testUcreti;
    private string? _sonuc;

    protected Numune(string barkodNo, string hastaNo, DateTime alinmaZamani)
    {
        _id = ++_sayac;
        BarkodNo = barkodNo;
        HastaNo = hastaNo;
        AlinmaZamani = alinmaZamani;
    }

    public int Id => _id;

    public string BarkodNo
    {
        get => _barkodNo;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Barkod numarası boş olamaz.", nameof(BarkodNo));
            _barkodNo = value.Trim().ToUpperInvariant();
        }
    }

    public string HastaNo
    {
        get => _hastaNo;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Hasta numarası boş olamaz.", nameof(HastaNo));
            _hastaNo = value.Trim();
        }
    }

    public DateTime AlinmaZamani { get; }
    public NumuneDurumu Durum => _durum;
    public int TestSayisi => _testSayisi;
    public decimal TestUcreti => _testUcreti;
    public string? Sonuc => _sonuc;

    /// <summary>Numunenin görünen tür adı.</summary>
    public abstract string Tur { get; }

    /// <summary>Türe özgü ücret katsayısı.</summary>
    protected abstract decimal Katsayi { get; }

    /// <summary>Verilen test sayısı için tarife uygulanmamış test ücretini hesaplar.</summary>
    public abstract decimal Hesapla(int test);

    /// <summary>Birim fiyat × test × katsayı.</summary>
    public decimal TemelUcret(int test)
    {
        if (test <= 0)
            throw new ArgumentOutOfRangeException(nameof(test), test, "Test sayısı en az 1 olmalıdır.");
        return BirimFiyat * test * Katsayi;
    }

    /// <summary>Numune, alındıktan 8 saat sonra geçersizdir.</summary>
    public bool GecerliMi(DateTime simdi) => simdi - AlinmaZamani <= TimeSpan.FromHours(GecerlilikSaati);

    internal void DurumDegistir(NumuneDurumu hedef) => _durum = DurumMakinesi.Gecis(_durum, hedef);

    internal void UcretAta(int test, decimal ucret)
    {
        if (_durum == NumuneDurumu.Kapandi)
            throw new SonucKilitliException(BarkodNo);
        _testSayisi = test;
        _testUcreti = ucret;
    }

    /// <summary>Sonucu yazar ve kaydı onaylayarak kapatır.</summary>
    internal void SonucuOnayla(string sonuc)
    {
        if (_durum == NumuneDurumu.Kapandi)
            throw new SonucKilitliException(BarkodNo);
        if (string.IsNullOrWhiteSpace(sonuc))
            throw new ArgumentException("Sonuç boş olamaz.", nameof(sonuc));

        var yeniDurum = DurumMakinesi.Gecis(_durum, NumuneDurumu.Kapandi);
        _sonuc = sonuc.Trim();
        _durum = yeniDurum;
    }

    public override string ToString() =>
        $"#{Id,-2} {Tur,-12} {BarkodNo,-6} Hasta:{HastaNo,-5} {Durum,-9} Test:{TestSayisi,2}  Ücret:{TestUcreti,9:N2} TL";
}
