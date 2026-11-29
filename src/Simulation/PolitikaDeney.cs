using System.Text;
using Core;
using static Simulation.Olcutler;

namespace Simulation;

/// <summary>
/// Politika kural uyumu (rapor 7.1 Hedef 2, 7.3 madde 2).
/// Uzman kurallari algoritmanin S, D, P skorlarini KULLANMAZ; yalnizca ham gozlemlere
/// (N, C/N, dt, W_exam) dayanir. Esikler Ekim 2026 oneri raporundaki uzman kural setinden
/// alinmistir (n &lt; 5 teshis, basari &lt; %50 ogren+pratik, basari >= %70 ve d > 10 aralikli tekrar).
/// Yuksek uyum bagimsiz bir basari kaniti degildir; tanimli politika ile ic tutarliligi gosterir.
/// </summary>
public static class PolitikaDeney
{
    public const int SeedSayisi = 30;

    private const int NMinUzman = 5;
    private const double DusukOran = 0.50;
    private const double BasariliOran = 0.70;
    private const int EskiGun = 10;    // dt > 10: aralikli tekrar gerekir
    private const int TazeGun = 3;     // dt <= 3: taze
    private const double YuksekAgirlik = 2.0;

    // ---- Uzman kurallari (ham gozlemler) ----
    private static double Oran(SyntheticTopic k) => (double)k.C / k.N;

    private static bool TazeBasarili(SyntheticTopic k)
        => k.N >= NMinUzman && Oran(k) >= BasariliOran && k.Dt <= TazeGun;

    private static bool AgirEksik(SyntheticTopic k)
        => k.N >= NMinUzman && Oran(k) < DusukOran && k.ExamWeight >= YuksekAgirlik;

    private static readonly (string Kod, string Aciklama, StudyAction Beklenen)[] EylemKurallari =
    {
        ("U1 (K1)", "N < 5 -> SeviyeTespitIlaveSoru", StudyAction.SeviyeTespitIlaveSoru),
        ("U2 (K2)", "N >= 5, C/N < 0,50 -> AcilKonuTekrari", StudyAction.AcilKonuTekrari),
        ("U3 (K3)", "N >= 5, C/N >= 0,70, dt > 10 -> Tekrar", StudyAction.Tekrar),
        ("U4 (K4)", "N >= 5, C/N >= 0,70, dt <= 3 -> DuzenliDenemeIlePekistir", StudyAction.DuzenliDenemeIlePekistir),
    };

    /// <summary>Konunun hangi eylem kuralina girdigi (-1: hicbiri; 0,50-0,70 arasi ve dt 4-10 gibi).</summary>
    private static int KuralIndeksi(SyntheticTopic k)
    {
        if (k.N < NMinUzman) return 0;
        double o = Oran(k);
        if (o < DusukOran) return 1;
        if (o >= BasariliOran && k.Dt > EskiGun) return 2;
        if (o >= BasariliOran && k.Dt <= TazeGun) return 3;
        return -1;
    }

    // ---- Yontemler ----
    private record Yontem(string Ad, Func<SyntheticTopic, (StudyAction Eylem, double Skor)> Degerlendir);

    private static Yontem[] Yontemler()
    {
        var p = new AlgorithmParameters();
        var ps = p with { FrequencyMode = FrequencyMode.Sessions };

        (StudyAction, double) Tam(SyntheticTopic k, AlgorithmParameters prm)
        {
            var r = RecommendationEngine.Evaluate(
                new TopicProgress(k.Konu, k.N, k.C, k.Dt, k.ExamWeight, 7.0, k.S14), prm);
            return (r.Action, r.Priority);
        }

        return new[]
        {
            // Naive: yalnizca C/N. Teshis ve tekrar eylemi yoktur.
            new Yontem("M1 Naive", k =>
            {
                double o = Oran(k);
                return (o < DusukOran ? StudyAction.AcilKonuTekrari : StudyAction.DuzenliDenemeIlePekistir, 1.0 - o);
            }),
            new Yontem("M6 Tam (F aralik)", k => Tam(k, p)),
            new Yontem("M6 Tam (F seans)", k => Tam(k, ps)),
        };
    }

    public static void Calistir(int baseSeed, string setAdi)
    {
        var ys = Yontemler();
        int Y = ys.Length;
        int PC = Profiles.All.Length;
        int K = EylemKurallari.Length;

        // Ana 5 profil: [tohum][profil]
        var ana = new List<SyntheticTopic>[SeedSayisi, PC];
        for (int s = 0; s < SeedSayisi; s++)
            for (int pi = 0; pi < PC; pi++)
                ana[s, pi] = SyntheticStudentGenerator.Generate(Profiles.All[pi], baseSeed + s * 10 + pi);

        // EK karma profil (N_min deneyiyle ayni tohumlar)
        var ek = new List<SyntheticTopic>();
        for (int s = 0; s < SeedSayisi; s++)
            ek.AddRange(SyntheticStudentGenerator.Generate(Profiles.EkKarma, baseSeed + 300 + s));

        var veriler = new (string Ad, List<SyntheticTopic> Konular)[]
        {
            ("Ana 5 profil", Enumerable.Range(0, SeedSayisi)
                .SelectMany(s => Enumerable.Range(0, PC).SelectMany(pi => ana[s, pi])).ToList()),
            ("EK karma profil", ek),
        };

        var csv = new StringBuilder();
        csv.AppendLine("Bolum,Veri,Kural,Yontem,Uygun,Toplam,Oran");

        Console.WriteLine($"Set: {setAdi}, {SeedSayisi} tohum, tohum {baseSeed}..{baseSeed + SeedSayisi * 10 - 1} (EK: {baseSeed + 300}..{baseSeed + 329})");
        Console.WriteLine("Uzman kurallari yalnizca ham gozlemlere (N, C/N, dt, W_exam) dayanir; S, D, P kullanilmaz.");

        // ---- 1. Eylem kurallari ----
        var ihlalOrnek = new List<string>();
        foreach (var (vAd, konular) in veriler)
        {
            Console.WriteLine();
            Console.WriteLine($"=== EYLEM KURALLARI: {vAd} ({konular.Count} konu) ===");
            Console.Write($"{"Kural",-8} {"Kosul",-52} {"Konu",5}");
            foreach (var y in ys) Console.Write($" {y.Ad,18}");
            Console.WriteLine();

            for (int ki = 0; ki < K; ki++)
            {
                var kapsam = konular.Where(k => KuralIndeksi(k) == ki).ToList();
                Console.Write($"{EylemKurallari[ki].Kod,-8} {EylemKurallari[ki].Aciklama,-52} {kapsam.Count,5}");
                for (int m = 0; m < Y; m++)
                {
                    int uygun = 0;
                    foreach (var k in kapsam)
                    {
                        var eylem = ys[m].Degerlendir(k).Eylem;
                        if (eylem == EylemKurallari[ki].Beklenen) uygun++;
                        else if (m == 1 && ihlalOrnek.Count < 12)
                            ihlalOrnek.Add($"{vAd}, {EylemKurallari[ki].Kod}: N={k.N} C={k.C} (C/N={Oran(k):F2}) dt={k.Dt} " +
                                           $"-> {eylem}, beklenen {EylemKurallari[ki].Beklenen}");
                    }
                    Console.Write($" {Yuzde(uygun, kapsam.Count),18}");
                    csv.AppendLine(string.Join(",", "Eylem", "\"" + vAd + "\"", "\"" + EylemKurallari[ki].Kod + "\"",
                        "\"" + ys[m].Ad + "\"", uygun, kapsam.Count, F4(Bol(uygun, kapsam.Count))));
                }
                Console.WriteLine();
            }
            int kurala = konular.Count(k => KuralIndeksi(k) >= 0);
            Console.WriteLine($"Herhangi bir kurala giren konu: {kurala}/{konular.Count} " +
                              "(kalanlar 0,50 <= C/N < 0,70 ya da C/N >= 0,70 ve 4 <= dt <= 10; uzman kurali tanimsiz)");
        }

        Console.WriteLine();
        Console.WriteLine("M6 Tam (F aralik) icin ihlal ornekleri (en fazla 12):");
        if (ihlalOrnek.Count == 0) Console.WriteLine("  (ihlal yok)");
        foreach (var x in ihlalOrnek) Console.WriteLine("  " + x);

        // ---- 2. Siralama kurallari: karma ogrenciler ----
        // Her tohum icin 5 profilin her birinden ilk 2 konu alinir (10 konuluk karma ogrenci).
        // Tek profilli ogrencide tum konular ayni turden oldugu icin siralama kurallari sinanamaz.
        Console.WriteLine();
        Console.WriteLine($"=== SIRALAMA KURALLARI: karma ogrenciler ({SeedSayisi} ogrenci, her profilden 2 konu) ===");
        Console.WriteLine("S1 (K2 onceligi): W_exam >= 2,0 olan eksik konu (N >= 5, C/N < 0,50), her taze basarili");
        Console.WriteLine("                  konunun (N >= 5, C/N >= 0,70, dt <= 3) ustunde siralanmali (cift bazinda).");
        Console.WriteLine("S2 (K4):          taze basarili konu ilk 3'e girmemeli (yalnizca en az 3 taze basarili");
        Console.WriteLine("                  olmayan konusu bulunan ogrencilerde sayilir).");

        var s1u = new int[Y]; var s1t = new int[Y];
        var s2u = new int[Y]; var s2t = new int[Y];
        for (int s = 0; s < SeedSayisi; s++)
        {
            var karma = Enumerable.Range(0, PC).SelectMany(pi => ana[s, pi].Take(2)).ToList();
            var taze = Enumerable.Range(0, karma.Count).Where(i => TazeBasarili(karma[i])).ToList();
            var agir = Enumerable.Range(0, karma.Count).Where(i => AgirEksik(karma[i])).ToList();
            bool s2Uygulanir = karma.Count - taze.Count >= 3;

            for (int m = 0; m < Y; m++)
            {
                var poz = Pozisyon(karma.Select(k => ys[m].Degerlendir(k).Skor).ToArray());
                foreach (int i in agir)
                    foreach (int j in taze)
                    {
                        s1t[m]++;
                        if (poz[i] < poz[j]) s1u[m]++;
                    }
                if (s2Uygulanir)
                    foreach (int t in taze)
                    {
                        s2t[m]++;
                        if (poz[t] >= 3) s2u[m]++;
                    }
            }
        }

        Console.Write($"{"Kural",-8} {"Sayim",-12}");
        foreach (var y in ys) Console.Write($" {y.Ad,18}");
        Console.WriteLine();
        foreach (var (kod, sayim, u, t) in new[] { ("S1", "cift", s1u, s1t), ("S2", "taze konu", s2u, s2t) })
        {
            Console.Write($"{kod,-8} {sayim + " = " + t[1],-12}");
            for (int m = 0; m < Y; m++)
            {
                Console.Write($" {Yuzde(u[m], t[m]),18}");
                csv.AppendLine(string.Join(",", "Siralama", "\"Karma ogrenciler\"", kod,
                    "\"" + ys[m].Ad + "\"", u[m], t[m], F4(Bol(u[m], t[m]))));
            }
            Console.WriteLine();
        }

        Directory.CreateDirectory("ciktilar");
        string yol = Path.Combine("ciktilar", $"politika_{setAdi}.csv");
        File.WriteAllText(yol, csv.ToString(), Encoding.UTF8);
        Console.WriteLine();
        Console.WriteLine($"CSV yazildi: {yol}");
    }

    private static double Bol(int a, int b) => b == 0 ? double.NaN : (double)a / b;

    private static string Yuzde(int a, int b)
        => b == 0 ? "-" : $"{a}/{b} ({100.0 * a / b:F1}%)";
}
