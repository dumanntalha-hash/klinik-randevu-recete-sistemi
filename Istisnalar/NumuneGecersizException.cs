namespace TahlilLaboratuvari.Istisnalar;

/// <summary>
/// Alındıktan 8 saat sonra geçersiz hale gelen bir numuneyle işlem yapılmaya çalışıldığında fırlatılır.
/// </summary>
public class NumuneGecersizException : Exception
{
    public string BarkodNo { get; }
    public double GecenSaat { get; }

    public NumuneGecersizException(string barkodNo, double gecenSaat)
        : base($"Numune alındıktan {gecenSaat:0.#} saat geçmiş; 8 saat sınırı aşıldığı için geçersiz. (Barkod: {barkodNo})")
    {
        BarkodNo = barkodNo;
        GecenSaat = gecenSaat;
    }

    public override string ToString() => $"{nameof(NumuneGecersizException)}: {Message}";
}
