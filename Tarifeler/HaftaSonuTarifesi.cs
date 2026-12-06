namespace TahlilLaboratuvari.Tarifeler;

/// <summary>Cumartesi ve pazar %10 zam.</summary>
public class HaftaSonuTarifesi : IZamanTarifesi
{
    public const decimal ZamCarpani = 1.10m;

    public string Ad => "Hafta Sonu Tarifesi";

    public decimal Carpan(int saat, DayOfWeek gun)
    {
        SaatKontrol.Dogrula(saat);
        bool haftaSonu = gun == DayOfWeek.Saturday || gun == DayOfWeek.Sunday;
        return haftaSonu ? ZamCarpani : 1.00m;
    }

    public override string ToString() => $"{Ad} (Cumartesi-Pazar %10 zam)";
}
