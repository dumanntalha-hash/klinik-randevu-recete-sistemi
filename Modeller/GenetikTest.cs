namespace TahlilLaboratuvari.Modeller;

/// <summary>Genetik test numunesi. Katsayı 1,00.</summary>
public class GenetikTest : Numune
{
    public const int MinGen = 1;
    public const int MaxGen = 50;

    private int _genSayisi;

    public GenetikTest(string barkodNo, string hastaNo, DateTime alinmaZamani, int genSayisi)
        : base(barkodNo, hastaNo, alinmaZamani)
    {
        GenSayisi = genSayisi;
    }

    public int GenSayisi
    {
        get => _genSayisi;
        private set
        {
            if (value < MinGen || value > MaxGen)
                throw new ArgumentOutOfRangeException(nameof(GenSayisi), value,
                    $"Gen sayısı {MinGen}-{MaxGen} aralığında olmalıdır.");
            _genSayisi = value;
        }
    }

    public override string Tur => "Genetik Test";
    protected override decimal Katsayi => 1.00m;

    public override decimal Hesapla(int test) => TemelUcret(test);

    public override string ToString() => $"{base.ToString()} | Gen: {GenSayisi}";
}
