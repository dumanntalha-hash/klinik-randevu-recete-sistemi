namespace TahlilLaboratuvari.Istisnalar;

/// <summary>
/// Sonucu onaylanmış (kapanmış) bir teste değer girilmeye çalışıldığında fırlatılır.
/// </summary>
public class SonucKilitliException : Exception
{
    public string BarkodNo { get; }

    public SonucKilitliException(string barkodNo)
        : base($"Sonucu onaylanmış teste değer girilemez. (Barkod: {barkodNo})")
    {
        BarkodNo = barkodNo;
    }

    public override string ToString() => $"{nameof(SonucKilitliException)}: {Message}";
}
