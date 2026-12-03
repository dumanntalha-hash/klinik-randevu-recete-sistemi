using TahlilLaboratuvari.Istisnalar;

namespace TahlilLaboratuvari.Modeller;

/// <summary>
/// Numune durumları arasındaki geçiş kuralları.
/// Beklemede -> Aktif -> Kapandi, ayrıca Beklemede/Aktif -> Iptal.
/// </summary>
public static class DurumMakinesi
{
    /// <summary>İzin verilen tüm geçişler yalnızca bu metotta tanımlıdır.</summary>
    public static bool GecisGecerliMi(NumuneDurumu mevcut, NumuneDurumu hedef) => (mevcut, hedef) switch
    {
        (NumuneDurumu.Beklemede, NumuneDurumu.Aktif) => true,
        (NumuneDurumu.Beklemede, NumuneDurumu.Iptal) => true,
        (NumuneDurumu.Aktif, NumuneDurumu.Kapandi) => true,
        (NumuneDurumu.Aktif, NumuneDurumu.Iptal) => true,
        _ => false
    };

    /// <summary>Geçiş geçerliyse hedef durumu döndürür, değilse DurumGecisiException fırlatır.</summary>
    public static NumuneDurumu Gecis(NumuneDurumu mevcut, NumuneDurumu hedef)
    {
        if (!GecisGecerliMi(mevcut, hedef))
            throw new DurumGecisiException(mevcut, hedef);
        return hedef;
    }
}
