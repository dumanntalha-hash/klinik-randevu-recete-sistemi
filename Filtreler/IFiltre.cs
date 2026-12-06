using TahlilLaboratuvari.Modeller;

namespace TahlilLaboratuvari.Filtreler;

/// <summary>Numune kayıtlarını süzmek için ortak arayüz.</summary>
public interface IFiltre
{
    bool Uygun(Numune numune);
}
