using TahlilLaboratuvari.Modeller;

namespace TahlilLaboratuvari.Filtreler;

/// <summary>Alt filtrelerden en az biri uygunsa kaydı seçer.</summary>
public class VeyaFiltre : IFiltre
{
    private readonly IReadOnlyList<IFiltre> _filtreler;

    public VeyaFiltre(params IFiltre[] filtreler)
    {
        if (filtreler is null || filtreler.Length < 2)
            throw new ArgumentException("VeyaFiltre en az iki filtre ister.");
        _filtreler = filtreler;
    }

    public bool Uygun(Numune numune) => _filtreler.Any(f => f.Uygun(numune));

    public override string ToString() => "(" + string.Join(" VEYA ", _filtreler) + ")";
}
