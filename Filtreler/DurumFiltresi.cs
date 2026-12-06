using TahlilLaboratuvari.Modeller;

namespace TahlilLaboratuvari.Filtreler;

/// <summary>Belirli bir durumdaki kayıtları seçer.</summary>
public class DurumFiltresi : IFiltre
{
    public NumuneDurumu Durum { get; }

    public DurumFiltresi(NumuneDurumu durum) => Durum = durum;

    public bool Uygun(Numune numune) => numune.Durum == Durum;

    public override string ToString() => $"Durum = {Durum}";
}
