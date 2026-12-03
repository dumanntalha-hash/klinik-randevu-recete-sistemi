namespace TahlilLaboratuvari.Modeller;

/// <summary>Kan testi numunesi. Katsayı 1,25.</summary>
public class KanTesti : Numune
{
    public const int MinTup = 1;
    public const int MaxTup = 6;

    private int _tupSayisi;

    public KanTesti(string barkodNo, string hastaNo, DateTime alinmaZamani, int tupSayisi)
        : base(barkodNo, hastaNo, alinmaZamani)
    {
        TupSayisi = tupSayisi;
    }

    public int TupSayisi
    {
        get => _tupSayisi;
        private set
        {
            if (value < MinTup || value > MaxTup)
                throw new ArgumentOutOfRangeException(nameof(TupSayisi), value,
                    $"Tüp sayısı {MinTup}-{MaxTup} aralığında olmalıdır.");
            _tupSayisi = value;
        }
    }

    public override string Tur => "Kan Testi";
    protected override decimal Katsayi => 1.25m;

    public override decimal Hesapla(int test) => TemelUcret(test);

    public override string ToString() => $"{base.ToString()} | Tüp: {TupSayisi}";
}
