//////////Console.WriteLine("Hello, World!");
////////using System.Globalization;
////////using System.Text;
////////using Core;
////////using Simulation;

////////var p = new AlgorithmParameters();
////////const int BaseSeed = 1000;
////////var inv = CultureInfo.InvariantCulture;
////////string F(double d) => d.ToString("F4", inv);

////////var csv = new StringBuilder();
////////csv.AppendLine("Seed,Profil,Konu,Theta,LambdaUretici,Dt,N,C,S14,ThetaEtkin,GercekEksik,ExamWeight," +
////////               "S,Gamma,R,F,D,P,Status,Action");

////////int idx = 0;
////////foreach (var spec in Profiles.All)
////////{
////////    int seed = BaseSeed + idx++;
////////    var konular = SyntheticStudentGenerator.Generate(spec, seed);

////////    Console.WriteLine();
////////    Console.WriteLine($"=== {spec.Ad} (seed={seed}) ===");

////////    int gercekEksik = 0, eksikDedi = 0, tespitGerekli = 0;

////////    foreach (var k in konular)
////////    {
////////        var r = RecommendationEngine.Evaluate(
////////            new TopicProgress(k.Konu, k.N, k.C, k.Dt, k.ExamWeight), p);

////////        if (k.GercekEksik) gercekEksik++;
////////        if (r.Status == TopicStatus.Eksik) eksikDedi++;
////////        if (r.Status == TopicStatus.SeviyeTespitGerekli) tespitGerekli++;

////////        Console.WriteLine(
////////            $"{k.Konu} N={k.N,3} C={k.C,3} dt={k.Dt,2} thetaEtkin={k.ThetaEtkin:F2} " +
////////            $"gercekEksik={(k.GercekEksik ? "E" : "-")} | S={r.SmoothedAccuracy:F2} D={r.Deficiency:F2} " +
////////            $"P={r.Priority:F2} | {r.Status} / {r.Action}");

////////        csv.AppendLine(string.Join(",",
////////            k.Seed, k.Profil, k.Konu, F(k.Theta), F(k.LambdaUretici), k.Dt, k.N, k.C, k.S14,
////////            F(k.ThetaEtkin), k.GercekEksik, F(k.ExamWeight),
////////            F(r.SmoothedAccuracy), F(r.Confidence), F(r.Recency), F(r.FrequencyGap),
////////            F(r.Deficiency), F(r.Priority), r.Status, r.Action));
////////    }

////////    Console.WriteLine(
////////        $"Ozet: gercek eksik={gercekEksik}/10, algoritma 'Eksik' dedi={eksikDedi}, " +
////////        $"'Seviye Tespit Gerekli'={tespitGerekli}");
////////}

////////Directory.CreateDirectory("ciktilar");
////////File.WriteAllText(Path.Combine("ciktilar", "ornek_ogrenciler.csv"), csv.ToString(), Encoding.UTF8);
////////Console.WriteLine();
////////Console.WriteLine("CSV yazildi: ciktilar/ornek_ogrenciler.csv");

//////using Simulation;

//////string mod = args.Length > 0 ? args[0] : "ornek";

//////if (mod == "metrik")
//////{
//////    string set = args.Length > 1 ? args[1] : "ayar";

//////    if (set == "test" && !(args.Length > 2 && args[2] == "nihai"))
//////    {
//////        Console.WriteLine("DIKKAT: Test seti yalnizca nihai deneyde calistirilmalidir.");
//////        Console.WriteLine("Ayar setiyle calisin: dotnet run --project src/Simulation -- metrik ayar");
//////        return;
//////    }

//////    int baseSeed = set == "test" ? 5000 : 1000;
//////    MetrikDeney.Calistir(baseSeed, set);
//////}
//////else
//////{
//////    OrnekCikti.Calistir();
//////}
////using Simulation;

////string mod = args.Length > 0 ? args[0] : "ornek";

////if (mod == "metrik" || mod == "siralama")
////{
////    string set = args.Length > 1 ? args[1] : "ayar";

////    if (set == "test" && !(args.Length > 2 && args[2] == "nihai"))
////    {
////        Console.WriteLine("DIKKAT: Test seti yalnizca nihai deneyde calistirilmalidir.");
////        Console.WriteLine($"Ayar setiyle calisin: dotnet run --project src/Simulation -- {mod} ayar");
////        return;
////    }

////    int baseSeed = set == "test" ? 5000 : 1000;

////    if (mod == "metrik")
////        MetrikDeney.Calistir(baseSeed, set);
////    else
////        SiralamaDeney.Calistir(baseSeed, set);
////}
////else
////{
////    OrnekCikti.Calistir();
////}
//using Simulation;

//string mod = args.Length > 0 ? args[0] : "ornek";

//if (mod == "sinir")
//{
//    SinirAnalizi.Calistir();
//    return;
//}

//if (mod == "metrik" || mod == "siralama")
//{
//    string set = args.Length > 1 ? args[1] : "ayar";

//    if (set == "test" && !(args.Length > 2 && args[2] == "nihai"))
//    {
//        Console.WriteLine("DIKKAT: Test seti yalnizca nihai deneyde calistirilmalidir.");
//        Console.WriteLine($"Ayar setiyle calisin: dotnet run --project src/Simulation -- {mod} ayar");
//        return;
//    }

//    int baseSeed = set == "test" ? 5000 : 1000;

//    if (mod == "metrik")
//        MetrikDeney.Calistir(baseSeed, set);
//    else
//        SiralamaDeney.Calistir(baseSeed, set);
//}
//else
//{
//    OrnekCikti.Calistir();
//}
//cd C:\Users\CASPER\YksOneriSistemi

using Simulation;

string mod = args.Length > 0 ? args[0] : "ornek";

if (mod == "sinir")
{
    SinirAnalizi.Calistir();
    return;
}

if (mod == "metrik" || mod == "siralama" || mod == "duyarlilik")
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
    else
        DuyarlilikDeney.Calistir(baseSeed, set);
}
else
{
    OrnekCikti.Calistir();
}