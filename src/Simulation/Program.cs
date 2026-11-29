// Kullanim (cozum klasorunden):
//   dotnet run --project src/Simulation                     -> ornek cikti (ciktilar/ornek_ogrenciler.csv)
//   dotnet run --project src/Simulation -- sinir            -> sinir analizi
//   dotnet run --project src/Simulation -- metrik ayar      -> eksik konu belirleme (ciktilar/metrik_ayar.csv)
//   dotnet run --project src/Simulation -- siralama ayar    -> siralama kalitesi (ciktilar/siralama_ayar.csv)
//   dotnet run --project src/Simulation -- duyarlilik ayar  -> duyarlilik analizi (ciktilar/duyarlilik_*.csv)
//   dotnet run --project src/Simulation -- fseans ayar      -> F aralik / F seans karsilastirmasi (ciktilar/fseans_ayar.csv)
//   dotnet run --project src/Simulation -- politika ayar    -> politika kural uyumu (ciktilar/politika_ayar.csv)
// Test seti yalnizca '<mod> test nihai' ile calisir.

using Simulation;

string mod = args.Length > 0 ? args[0] : "ornek";

if (mod == "sinir")
{
    SinirAnalizi.Calistir();
    return;
}

if (mod is "metrik" or "siralama" or "duyarlilik" or "fseans" or "politika")
{
    string set = args.Length > 1 ? args[1] : "ayar";

    if (set == "test" && !(args.Length > 2 && args[2] == "nihai"))
    {
        Console.WriteLine("DIKKAT: Test seti yalnizca nihai deneyde calistirilmalidir.");
        Console.WriteLine($"Ayar setiyle calisin: dotnet run --project src/Simulation -- {mod} ayar");
        return;
    }

    int baseSeed = set == "test" ? 5000 : 1000;

    if (mod == "metrik")
        MetrikDeney.Calistir(baseSeed, set);
    else if (mod == "siralama")
        SiralamaDeney.Calistir(baseSeed, set);
    else if (mod == "duyarlilik")
        DuyarlilikDeney.Calistir(baseSeed, set);
    else if (mod == "fseans")
        FSeansDeney.Calistir(baseSeed, set);
    else
        PolitikaDeney.Calistir(baseSeed, set);
}
else
{
    OrnekCikti.Calistir();
}