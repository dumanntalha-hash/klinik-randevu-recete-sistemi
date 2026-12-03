namespace TahlilLaboratuvari.Istisnalar;

/// <summary>
/// Aynı barkod numarasıyla ikinci bir numune kabul edilmeye çalışıldığında fırlatılır.
/// </summary>
public class BarkodCakismasiException : Exception
{
    public string BarkodNo { get; }

    public BarkodCakismasiException(string barkodNo)
        : base($"Aynı barkodla iki numune olamaz. (Barkod: {barkodNo})")
    {
        BarkodNo = barkodNo;
    }

    public override string ToString() => $"{nameof(BarkodCakismasiException)}: {Message}";
}
