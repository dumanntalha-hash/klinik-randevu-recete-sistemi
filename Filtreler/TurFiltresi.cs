using TahlilLaboratuvari.Modeller;

namespace TahlilLaboratuvari.Filtreler;

/// <summary>Belirli bir numune türünü seçer.</summary>
public class TurFiltresi<T> : IFiltre where T : Numune
{
    public bool Uygun(Numune numune) => numune is T;

    public override string ToString() => $"Tür = {typeof(T).Name}";
}
