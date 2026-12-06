namespace TahlilLaboratuvari.Tarifeler;

/// <summary>22:00-06:00 arası %10 indirim.</summary>
public class GeceTarifesi : IZamanTarifesi
{
    public const int BaslangicSaati = 22;
    public const int BitisSaati = 6;
    public const decimal IndirimCarpani = 0.90m;

    public string Ad => "Gece Tarifesi";

    public decimal Carpan(int saat, DayOfWeek gun)
    {
        SaatKontrol.Dogrula(saat);
        bool gece = saat >= BaslangicSaati || saat < BitisSaati;
        return gece ? IndirimCarpani : 1.00m;
    }

    public override string ToString() => $"{Ad} (22:00-06:00 %10 indirim)";
}
