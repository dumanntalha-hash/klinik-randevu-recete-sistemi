namespace TahlilLaboratuvari.Modeller;

/// <summary>İdrar testi numunesi. Katsayı 1,25; HacimMl 84'ü aşarsa %10 ek ücret.</summary>
public class IdrarTesti : Numune
{
    public const int MinHacim = 10;
    public const int MaxHacim = 100;
    public const int EkUcretEsigiMl = 84;
    public const decimal EkUcretOrani = 0.10m;

    private int _hacimMl;

    public IdrarTesti(string barkodNo, string hastaNo, DateTime alinmaZamani, int hacimMl)
        : base(barkodNo, hastaNo, alinmaZamani)
    {
        HacimMl = hacimMl;
    }

    public int HacimMl
    {
        get => _hacimMl;
        private set
        {
            if (value < MinHacim || value > MaxHacim)
                throw new ArgumentOutOfRangeException(nameof(HacimMl), value,
                    $"Hacim {MinHacim}-{MaxHacim} ml aralığında olmalıdır.");
            _hacimMl = value;
        }
    }

    public bool EkUcretVarMi => HacimMl > EkUcretEsigiMl;

    public override string Tur => "İdrar Testi";
    protected override decimal Katsayi => 1.25m;

    /// <summary>HacimMl &gt; 84 ise temel ücretin %10'u kadar ek ücret.</summary>
    public decimal EkUcret(int test) => EkUcretVarMi ? TemelUcret(test) * EkUcretOrani : 0m;

    public override decimal Hesapla(int test) => TemelUcret(test) + EkUcret(test);

    public override string ToString() => $"{base.ToString()} | Hacim: {HacimMl} ml";
}
