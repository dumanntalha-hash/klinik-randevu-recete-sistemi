using TahlilLaboratuvari.Filtreler;
using TahlilLaboratuvari.Istisnalar;
using TahlilLaboratuvari.Modeller;
using TahlilLaboratuvari.Tarifeler;

namespace TahlilLaboratuvari;

/// <summary>
/// Numune kabulünü, test ücretlerini ve sonuç girişini yöneten sınıf.
/// İç koleksiyon dışarıya yalnızca salt okunur olarak açılır.
/// </summary>
public class Laboratuvar
{
    public const int VarsayilanKapasite = 50;

    private readonly List<Numune> _numuneler = new();
    private readonly Func<DateTime> _saat;
    private IZamanTarifesi _tarife;

    /// <param name="kapasite">En fazla kayıt sayısı.</param>
    /// <param name="tarife">Başlangıç ücret stratejisi (DI).</param>
    /// <param name="saat">Zaman kaynağı; verilmezse sistem saati kullanılır.</param>
    public Laboratuvar(int kapasite, IZamanTarifesi tarife, Func<DateTime>? saat = null)
    {
        if (kapasite <= 0)
            throw new ArgumentOutOfRangeException(nameof(kapasite), kapasite, "Kapasite pozitif olmalıdır.");
        Kapasite = kapasite;
        _tarife = tarife ?? throw new ArgumentNullException(nameof(tarife));
        _saat = saat ?? (() => DateTime.Now);
    }

    public int Kapasite { get; }
    public int NumuneSayisi => _numuneler.Count;
    public IZamanTarifesi Tarife => _tarife;
    public IReadOnlyList<Numune> Numuneler => _numuneler.AsReadOnly();

    public decimal ToplamTestUcreti =>
        _numuneler.Where(n => n.Durum != NumuneDurumu.Iptal).Sum(n => n.TestUcreti);

    /// <summary>Çalışma sırasında ücret stratejisini değiştirir.</summary>
    public void TarifeDegistir(IZamanTarifesi yeniTarife) =>
        _tarife = yeniTarife ?? throw new ArgumentNullException(nameof(yeniTarife));

    public void NumuneKabul(Numune numune)
    {
        ArgumentNullException.ThrowIfNull(numune);

        if (_numuneler.Count >= Kapasite)
            throw new InvalidOperationException($"Laboratuvar kapasitesi ({Kapasite}) dolu.");
        if (_numuneler.Any(n => n.BarkodNo == numune.BarkodNo))
            throw new BarkodCakismasiException(numune.BarkodNo);
        GecerlilikKontrol(numune);

        _numuneler.Add(numune);
    }

    /// <summary>Test sayısını girer, tarifeyi uygulayıp TestUcreti'ni hesaplar.</summary>
    public decimal TestHesapla(string barkodNo, int test)
    {
        var numune = Bul(barkodNo);

        if (numune.Durum == NumuneDurumu.Kapandi)
            throw new SonucKilitliException(numune.BarkodNo);
        GecerlilikKontrol(numune);

        var simdi = _saat();
        decimal ham = numune.Hesapla(test);
        decimal ucret = Math.Round(ham * _tarife.Carpan(simdi.Hour, simdi.DayOfWeek), 2, MidpointRounding.AwayFromZero);

        if (numune.Durum != NumuneDurumu.Aktif)
            numune.DurumDegistir(NumuneDurumu.Aktif);
        numune.UcretAta(test, ucret);
        return ucret;
    }

    /// <summary>Sonucu girer ve kaydı onaylayarak kapatır.</summary>
    public void SonucGir(string barkodNo, string sonuc) => Bul(barkodNo).SonucuOnayla(sonuc);

    public void IptalEt(string barkodNo) => Bul(barkodNo).DurumDegistir(NumuneDurumu.Iptal);

    public IReadOnlyList<Numune> Filtrele(IFiltre filtre)
    {
        ArgumentNullException.ThrowIfNull(filtre);
        return _numuneler.Where(filtre.Uygun).ToList().AsReadOnly();
    }

    private Numune Bul(string barkodNo)
    {
        var aranan = (barkodNo ?? string.Empty).Trim().ToUpperInvariant();
        return _numuneler.FirstOrDefault(n => n.BarkodNo == aranan)
               ?? throw new KeyNotFoundException($"Barkod bulunamadı: {barkodNo}");
    }

    private void GecerlilikKontrol(Numune numune)
    {
        var simdi = _saat();
        if (!numune.GecerliMi(simdi))
            throw new NumuneGecersizException(numune.BarkodNo, (simdi - numune.AlinmaZamani).TotalHours);
    }

    public override string ToString() =>
        $"Laboratuvar [Kapasite: {Kapasite}, Kayıt: {NumuneSayisi}, Tarife: {_tarife.Ad}]";
}
