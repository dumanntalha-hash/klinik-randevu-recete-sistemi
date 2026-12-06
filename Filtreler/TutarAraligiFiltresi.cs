using TahlilLaboratuvari.Modeller;

namespace TahlilLaboratuvari.Filtreler;

/// <summary>Test ücreti verilen aralıkta (sınırlar dahil) olan kayıtları seçer.</summary>
public class TutarAraligiFiltresi : IFiltre
{
    public decimal Min { get; }
    public decimal Max { get; }

    public TutarAraligiFiltresi(decimal min, decimal max)
    {
        if (min < 0 || max < min)
            throw new ArgumentException("Geçersiz tutar aralığı.");
        Min = min;
        Max = max;
    }

    public bool Uygun(Numune numune) => numune.TestUcreti >= Min && numune.TestUcreti <= Max;

    public override string ToString() => $"Tutar {Min:N2}-{Max:N2} TL";
}
