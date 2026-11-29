using System.Text;
using Core;
using static Simulation.Olcutler;

namespace Simulation;

/// <summary>
/// F bileseninin iki tanimini karsilastirir (rapor 5.3 ve 9. bolum, IP-3):
///   F aralik = min(1, dt / T_ideal)          (varsayilan, R ile ayni degiskene, dt'ye bagli)
///   F seans  = 1 - min(1, S14 / 4)           (son 14 gundeki oturum sayisi, dt'den ayri bilgi)
/// Referans olarak F bileseni kapatilmis model (w_f = 0) de verilir.
/// Tohumlar, profiller ve diger tum ayarlar metrik/siralama/duyarlilik deneyleriyle aynidir.
/// </summary>
public static class FSeansDeney
{
    public const int SeedSayisi = 30;

    private record Varyant(string Ad, AlgorithmParameters P);

    private static Varyant[] Varyantlar()
    {
        var d = new AlgorithmParameters();
        return new[]
        {
            new Varyant("F aralik (varsayilan)", d),
            new Varyant("F seans (S14 / 4)", d with { FrequencyMode = FrequencyMode.Sessions }),
            new Varyant("F yok (w_f = 0)", d with { Wf = 0 }),
        };
    }

    private record Ogrenci(int Pi, List<SyntheticTopic> Konular, double[] RefA, double[] RefB);

    public static void Calistir(int baseSeed, string setAdi)
    {
        var vs = Varyantlar();
        int V = vs.Length;
        int PC = Profiles.All.Length;

        // [tohum][profil] ogrencileri
        var ogr = new Ogrenci[SeedSayisi, PC];
        for (int s = 0; s < SeedSayisi; s++)
            for (int pi = 0; pi < PC; pi++)
            {
                var k = SyntheticStudentGenerator.Generate(Profiles.All[pi], baseSeed + s * 10 + pi);
                ogr[s, pi] = new Ogrenci(pi, k,
                    k.Select(x => 1.0 - x.ThetaEtkin).ToArray(),
                    k.Select(x => (1.0 - x.ThetaEtkin) * x.ExamWeight).ToArray());
            }

        // Tohum bazinda olcutler: [varyant][tohum]
        var prec = Bos(V); var rec2 = Bos(V); var rec1 = Bos(V); var f1 = Bos(V); var fpr = Bos(V);
        var p3a = Bos(V); var spa = Bos(V); var p3b = Bos(V); var spb = Bos(V);

        // Profil bazinda havuzlanmis sayaclar (Protokol 2): [varyant, profil]
        var profil = new Sayac[V, PC];
        var mudahale = new int[V, PC];
        for (int v = 0; v < V; v++)
            for (int pi = 0; pi < PC; pi++)
                profil[v, pi] = new Sayac();

        for (int v = 0; v < V; v++)
        {
            var p = vs[v].P;
            for (int s = 0; s < SeedSayisi; s++)
            {
                var a1 = new Sayac();
                var a2 = new Sayac();
                var lp3a = new List<double>(); var lspa = new List<double>();
                var lp3b = new List<double>(); var lspb = new List<double>();

                for (int pi = 0; pi < PC; pi++)
                {
                    var og = ogr[s, pi];
                    var items = og.Konular.Select(k => RecommendationEngine.Evaluate(
                        new TopicProgress(k.Konu, k.N, k.C, k.Dt, k.ExamWeight, 7.0, k.S14), p)).ToList();

                    for (int j = 0; j < items.Count; j++)
                    {
                        var it = items[j];
                        bool gercek = og.Konular[j].GercekEksik;
                        bool karar = it.Status != TopicStatus.SeviyeTespitGerekli;
                        bool mud = karar && (it.Status == TopicStatus.Eksik || it.Deficiency >= p.DefThresh);
                        var kr = new Karar(karar, mud);
                        a2.Ekle(gercek, kr);
                        if (karar) a1.Ekle(gercek, kr);
                        profil[v, pi].Ekle(gercek, kr);
                        if (mud) mudahale[v, pi]++;
                    }

                    var psk = items.Select(x => x.Priority).ToArray();
                    lp3a.Add(PAt3(psk, og.RefA)); lspa.Add(Spearman(psk, og.RefA));
                    lp3b.Add(PAt3(psk, og.RefB)); lspb.Add(Spearman(psk, og.RefB));
                }

                prec[v].Add(a2.Precision); rec2[v].Add(a2.Recall); rec1[v].Add(a1.Recall);
                f1[v].Add(a2.F1); fpr[v].Add(a2.Fpr);
                p3a[v].Add(Ort(lp3a)); spa[v].Add(Ort(lspa));
                p3b[v].Add(Ort(lp3b)); spb[v].Add(Ort(lspb));
            }
        }

        // ---- Konsol ----
        Console.WriteLine($"Set: {setAdi}, {SeedSayisi} tohum, tohum {baseSeed}..{baseSeed + SeedSayisi * 10 - 1}");
        Console.WriteLine("F bileseni: aralik = min(1, dt/7), seans = 1 - min(1, S14/4), yok = w_f 0.");
        Console.WriteLine("Siniflandirma M6 tam model (Eksik veya D >= 0,45); Precision, F1, FPR Protokol 2.");
        Console.WriteLine();
        Console.WriteLine("=== SINIFLANDIRMA ===");
        Console.WriteLine($"{"Varyant",-24} {"Precision",9} {"Recall(Prot2)",13} {"Recall(Prot1)",13} {"F1(Prot2)",15} {"FPR(Prot2)",10}");
        for (int v = 0; v < V; v++)
            Console.WriteLine(
                $"{vs[v].Ad,-24} {Ort(prec[v]),9:F3} {Ort(rec2[v]),13:F3} {Ort(rec1[v]),13:F3} " +
                $"{Ort(f1[v]):F3}+/-{Std(f1[v]):F3}".PadLeft(15) + $" {Ort(fpr[v]),10:F3}");

        Console.WriteLine();
        Console.WriteLine("=== SIRALAMA (P skoru) ===");
        Console.WriteLine($"{"Varyant",-24} {"P@3(A)",7} {"Sp(A)",7} {"P@3(B)",7} {"Sp(B)",7}");
        for (int v = 0; v < V; v++)
            Console.WriteLine(
                $"{vs[v].Ad,-24} {Ort(p3a[v]),7:F3} {Ort(spa[v]),7:F3} {Ort(p3b[v]),7:F3} {Ort(spb[v]),7:F3}");

        Console.WriteLine();
        Console.WriteLine("=== PROFIL BAZINDA MUDAHALE (havuzlanmis, 30 tohum x 10 konu = 300 konu/profil) ===");
        Console.WriteLine("Mudahale = AcilKonuTekrari veya Tekrar. P1 ve P5'te gercek eksik yoktur, mudahale = yanlis alarm.");
        Console.Write($"{"Varyant",-24}");
        foreach (var ps in Profiles.All) Console.Write($" {ps.Ad.Split(' ')[0] + " mud/FP/FN",16}");
        Console.WriteLine();
        for (int v = 0; v < V; v++)
        {
            Console.Write($"{vs[v].Ad,-24}");
            for (int pi = 0; pi < PC; pi++)
                Console.Write($" {$"{mudahale[v, pi]}/{profil[v, pi].FP}/{profil[v, pi].FN}",16}");
            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine("=== ESLESTIRILMIS FARK (varyant - F aralik, ayni tohumlar, %95 GA) ===");
        Console.WriteLine($"{"Karsilastirma",-28} {"Olcut",-10} {"Fark",8} {"GA alt",8} {"GA ust",8}  Sonuc");
        var farkSatirlari = new List<string>();
        for (int v = 1; v < V; v++)
        {
            foreach (var (ad, l) in new[]
                     {
                         ("F1", f1), ("FPR", fpr), ("Recall", rec2),
                         ("P@3(A)", p3a), ("Sp(A)", spa), ("P@3(B)", p3b), ("Sp(B)", spb)
                     })
            {
                var r = EslesmisFark(l[0], l[v]);
                string kars = $"{vs[v].Ad.Split(' ')[0]} {vs[v].Ad.Split(' ')[1]} - F aralik";
                Console.WriteLine($"{kars,-28} {ad,-10} {r.Fark,8:+0.000;-0.000;0.000} {r.Alt,8:F3} {r.Ust,8:F3}  {r.Sonuc}");
                farkSatirlari.Add(string.Join(",", "\"" + vs[v].Ad + "\"", ad,
                    F4(r.Fark), F4(r.Alt), F4(r.Ust), r.Sonuc));
            }
        }

        // ---- CSV ----
        var csv = new StringBuilder();
        csv.AppendLine("Bolum,Varyant,Precision,RecallProt2,RecallProt1,F1Prot2,F1Std,FprProt2,P3A,SpA,P3B,SpB");
        for (int v = 0; v < V; v++)
            csv.AppendLine(string.Join(",", "Ozet", "\"" + vs[v].Ad + "\"",
                F4(Ort(prec[v])), F4(Ort(rec2[v])), F4(Ort(rec1[v])), F4(Ort(f1[v])), F4(Std(f1[v])),
                F4(Ort(fpr[v])), F4(Ort(p3a[v])), F4(Ort(spa[v])), F4(Ort(p3b[v])), F4(Ort(spb[v]))));
        csv.AppendLine();
        csv.AppendLine("Bolum,Varyant,Profil,Mudahale,TP,FP,FN,TN");
        for (int v = 0; v < V; v++)
            for (int pi = 0; pi < PC; pi++)
            {
                var c = profil[v, pi];
                csv.AppendLine(string.Join(",", "Profil", "\"" + vs[v].Ad + "\"", Profiles.All[pi].Ad,
                    mudahale[v, pi], c.TP, c.FP, c.FN, c.TN));
            }
        csv.AppendLine();
        csv.AppendLine("Bolum,Varyant,Olcut,Fark,GaAlt,GaUst,Sonuc");
        foreach (var satir in farkSatirlari) csv.AppendLine("Fark," + satir);

        Directory.CreateDirectory("ciktilar");
        string yol = Path.Combine("ciktilar", $"fseans_{setAdi}.csv");
        File.WriteAllText(yol, csv.ToString(), Encoding.UTF8);
        Console.WriteLine();
        Console.WriteLine($"CSV yazildi: {yol}");
    }

    private static List<double>[] Bos(int n)
        => Enumerable.Range(0, n).Select(_ => new List<double>()).ToArray();
}
