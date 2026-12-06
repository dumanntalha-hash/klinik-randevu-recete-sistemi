namespace TahlilLaboratuvari.Tarifeler;

/// <summary>Her zaman çarpan 1.</summary>
public class NormalTarife : IZamanTarifesi
{
    public string Ad => "Normal Tarife";

    public decimal Carpan(int saat, DayOfWeek gun)
    {
        SaatKontrol.Dogrula(saat);
        return 1.00m;
    }

    public override string ToString() => $"{Ad} (x1,00)";
}

internal static class SaatKontrol
{
    public static void Dogrula(int saat)
    {
        if (saat < 0 || saat > 23)
            throw new ArgumentOutOfRangeException(nameof(saat), saat, "Saat 0-23 aralığında olmalıdır.");
    }
}
