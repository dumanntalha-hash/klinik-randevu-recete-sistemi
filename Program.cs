using System.Globalization;
using System.Text;
using TahlilLaboratuvari.Istisnalar;
using TahlilLaboratuvari.Modeller;
using TahlilLaboratuvari.Tarifeler;

namespace TahlilLaboratuvari;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

        // Senaryonun her çalıştırmada aynı sonucu vermesi için sabit saat: 05.12.2026 Cumartesi 23:30
        var simdi = new DateTime(2026, 12, 5, 23, 30, 0);
        DateTime Saat(int s, int dk) => new DateTime(2026, 12, 5, s, dk, 0);

        // 1. Laboratuvar: kapasite 50, GeceTarifesi (DI)
        Baslik("1. Laboratuvar oluşturuluyor");
        var lab = new Laboratuvar(Laboratuvar.VarsayilanKapasite, new GeceTarifesi(), () => simdi);
        Console.WriteLine(lab);
        Console.WriteLine($"Şu an: {simdi:dd.MM.yyyy dddd HH:mm}");

        // 2. Her türden en az iki, toplam 10 numune
        Baslik("2. Numune kabulü (10 kayıt)");
        var numuneler = new Numune[]
        {
            new KanTesti("K-001", "H-101", Saat(21, 0), 3),
            new KanTesti("K-002", "H-102", Saat(21, 15), 2),
            new KanTesti("K-003", "H-103", Saat(22, 40), 5),
            new IdrarTesti("I-001", "H-104", Saat(20, 10), 85),
            new IdrarTesti("I-002", "H-105", Saat(21, 30), 40),
            new IdrarTesti("I-003", "H-106", Saat(22, 0), 95),
            new IdrarTesti("I-004", "H-110", Saat(23, 0), 60),
            new GenetikTest("G-001", "H-107", Saat(19, 45), 12),
            new GenetikTest("G-002", "H-108", Saat(20, 30), 30),
            new GenetikTest("G-003", "H-109", Saat(22, 15), 4),
        };
        foreach (var n in numuneler)
            lab.NumuneKabul(n);
        foreach (var n in lab.Numuneler)
            Console.WriteLine(n);
        Console.WriteLine(lab);

        // 3. İdrar testi, HacimMl = 85, 3 test: %10 ek ücret
        Baslik("3. İdrar testi (85 ml) için 3 test hesabı");
        var idrar = (IdrarTesti)lab.Numuneler.First(n => n.BarkodNo == "I-001");
        decimal temel = idrar.TemelUcret(3);
        decimal ek = idrar.EkUcret(3);
        decimal carpan = lab.Tarife.Carpan(simdi.Hour, simdi.DayOfWeek);
        decimal ucretIdrar = lab.TestHesapla("I-001", 3);
        Console.WriteLine($"Temel ücret   : 90 TL x 3 test x 1,25 = {temel:N2} TL");
        Console.WriteLine($"Hacim {idrar.HacimMl} ml > {IdrarTesti.EkUcretEsigiMl} ml -> %10 ek ücret UYGULANDI: +{ek:N2} TL");
        Console.WriteLine($"Ek ile toplam : {temel + ek:N2} TL");
        Console.WriteLine($"{lab.Tarife.Ad} çarpanı x{carpan:N2} -> TestUcreti = {ucretIdrar:N2} TL");

        // 4. Kural ihlali: sonucu onaylanmış teste değer girilemez
        Baslik("4. Kural ihlali denemesi");
        lab.TestHesapla("K-001", 2);
        lab.SonucGir("K-001", "Hemogram normal");
        Console.WriteLine("K-001 sonucu girildi ve onaylandı (Kapandi).");
        try
        {
            Console.WriteLine("K-001 için test sayısı 4 olarak değiştirilmeye çalışılıyor...");
            lab.TestHesapla("K-001", 4);
        }
        catch (SonucKilitliException ex)
        {
            Console.WriteLine($"Yakalandı -> {ex.Message}");
        }

        // 5. SonucKilitliException senaryosu: program çökmeden devam eder
        Baslik("5. SonucKilitliException senaryosu");
        try
        {
            Console.WriteLine("K-001 için yeni sonuç girilmeye çalışılıyor...");
            lab.SonucGir("K-001", "Değiştirilmiş sonuç");
        }
        catch (SonucKilitliException ex)
        {
            Console.WriteLine($"Yakalandı -> {ex.GetType().Name}: {ex.Message}");
        }
        Console.WriteLine("Program çökmeden devam ediyor.");
    }

    private static void Baslik(string metin)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {metin} ===");
    }

    private static void Dene(Action islem, string aciklama)
    {
        Console.WriteLine($"{aciklama}...");
        try
        {
            islem();
            Console.WriteLine("  İşlem başarılı.");
        }
        catch (Exception ex)
        {
            // ArgumentException mesajındaki .NET ekini ("(Parameter ...)") göstermeden yalnızca kendi mesajımızı yaz
            string mesaj = ex is ArgumentException
                ? ex.Message.Split(new[] { " (", "\r", "\n" }, StringSplitOptions.None)[0]
                : ex.Message;
            Console.WriteLine($"  Yakalandı -> {ex.GetType().Name}: {mesaj}");
        }
    }
}
