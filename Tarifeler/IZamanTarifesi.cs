namespace TahlilLaboratuvari.Tarifeler;

/// <summary>
/// Test ücretine saat ve güne göre uygulanacak çarpanı belirleyen strateji arayüzü.
/// </summary>
public interface IZamanTarifesi
{
    string Ad { get; }

    /// <param name="saat">0-23 arası saat.</param>
    /// <param name="gun">Haftanın günü.</param>
    decimal Carpan(int saat, DayOfWeek gun);
}
