using TahlilLaboratuvari.Modeller;

namespace TahlilLaboratuvari.Istisnalar;

/// <summary>
/// Durum makinesinde izin verilmeyen bir geçiş denendiğinde fırlatılır.
/// </summary>
public class DurumGecisiException : Exception
{
    public NumuneDurumu Mevcut { get; }
    public NumuneDurumu Hedef { get; }

    public DurumGecisiException(NumuneDurumu mevcut, NumuneDurumu hedef)
        : base($"Geçersiz durum geçişi: {mevcut} -> {hedef}")
    {
        Mevcut = mevcut;
        Hedef = hedef;
    }

    public override string ToString() => $"{nameof(DurumGecisiException)}: {Message}";
}
