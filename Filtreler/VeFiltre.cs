using TahlilLaboratuvari.Modeller;

namespace TahlilLaboratuvari.Filtreler;

/// <summary>Tüm alt filtreler uygunsa kaydı seçer.</summary>
public class VeFiltre : IFiltre
{
    private readonly IReadOnlyList<IFiltre> _filtreler;

    public VeFiltre(params IFiltre[] filtreler)
    {
        if (filtreler is null || filtreler.Length < 2)
            throw new ArgumentException("VeFiltre en az iki filtre ister.");
        _filtreler = filtreler;
    }

    public bool Uygun(Numune numune) => _filtreler.All(f => f.Uygun(numune));

    public override string ToString() => "(" + string.Join(" VE ", _filtreler) + ")";
}
