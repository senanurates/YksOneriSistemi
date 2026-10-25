//using System.Globalization;
//using System.Text;
//using Core;

//namespace Simulation;

//public static class SiralamaDeney
//{
//    public const int SeedSayisi = 30;
//    private const int K3 = 3;
//    private const int K5 = 5;

//    private static readonly string[] YontemAdlari =
//    {
//        "M0 Rastgele",
//        "M1 Naive 1-C/N",
//        "M2 Bayes 1-S",
//        "M3 Bayes+gamma kesif",
//        "M5 D skoru",
//        "M6 P skoru (tam)"
//    };

//    private static readonly string[] ReferansAdlari =
//    {
//        "REFERANS A: saf aciliyet = 1 - thetaEtkin",
//        "REFERANS B: sinav agirlikli = (1 - thetaEtkin) x W_exam"
//    };

//    private static double[] Skorlar(
//        int m, List<RecommendationItem> items, AlgorithmParameters p, Random rng)
//    {
//        var s = new double[items.Count];
//        for (int i = 0; i < s.Length; i++)
//        {
//            var it = items[i];
//            s[i] = m switch
//            {
//                0 => rng.NextDouble(),
//                1 => it.SolvedCount == 0 ? 0.0 : 1.0 - (double)it.CorrectCount / it.SolvedCount,
//                2 => 1.0 - it.SmoothedAccuracy,
//                3 => (1.0 - it.SmoothedAccuracy) * (1.0 + p.ExplorationCoef * (1.0 - it.Confidence)),
//                4 => it.Deficiency,
//                _ => it.Priority
//            };
//        }
//        return s;
//    }

//    public static void Calistir(int baseSeed, string setAdi)
//    {
//        var p = new AlgorithmParameters();
//        int Y = YontemAdlari.Length;
//        int R = ReferansAdlari.Length;
//        int PC = Profiles.All.Length;

//        // [referans, yontem, profil, tohum, metrik(0=P@3, 1=NDCG@5, 2=Spearman)]
//        var v = new double[R, Y, PC, SeedSayisi, 3];

//        var inv = CultureInfo.InvariantCulture;
//        string F(double d) => double.IsNaN(d) ? "" : d.ToString("F4", inv);

//        var csv = new StringBuilder();
//        csv.AppendLine("Set,Referans,Yontem,Profil,Seed,PrecisionAt3,NdcgAt5,Spearman");

//        for (int s = 0; s < SeedSayisi; s++)
//        {
//            for (int pi = 0; pi < PC; pi++)
//            {
//                int seed = baseSeed + s * 10 + pi;
//                var konular = SyntheticStudentGenerator.Generate(Profiles.All[pi], seed);
//                var items = konular
//                    .Select(k => RecommendationEngine.Evaluate(
//                        new TopicProgress(k.Konu, k.N, k.C, k.Dt, k.ExamWeight), p))
//                    .ToList();

//                var refler = new double[R][];
//                refler[0] = konular.Select(k => 1.0 - k.ThetaEtkin).ToArray();
//                refler[1] = konular.Select(k => (1.0 - k.ThetaEtkin) * k.ExamWeight).ToArray();

//                for (int m = 0; m < Y; m++)
//                {
//                    var rng = new Random(seed * 31 + 7);
//                    var skor = Skorlar(m, items, p, rng);

//                    for (int r = 0; r < R; r++)
//                    {
//                        double p3 = PAt3(skor, refler[r]);
//                        double nd = Ndcg(skor, refler[r], K5);
//                        double sp = Spearman(skor, refler[r]);
//                        v[r, m, pi, s, 0] = p3;
//                        v[r, m, pi, s, 1] = nd;
//                        v[r, m, pi, s, 2] = sp;

//                        csv.AppendLine(string.Join(",",
//                            setAdi, r == 0 ? "A" : "B", YontemAdlari[m], Profiles.All[pi].Ad,
//                            seed, F(p3), F(nd), F(sp)));
//                    }
//                }
//            }
//        }

//        Console.WriteLine($"Set: {setAdi}, {SeedSayisi} tohum, tohum {baseSeed}..{baseSeed + SeedSayisi * 10 - 1}");
//        Console.WriteLine("Her ogrenci 10 konu siralar. Genel tablo: once 5 profilin ortalamasi, sonra 30 tohum ortalamasi +/- std.");
//        Console.WriteLine($"Beklenti: rastgele siralamada P@3 yaklasik {(double)K3 / 10:F2}, Spearman yaklasik 0.");

//        for (int r = 0; r < R; r++)
//        {
//            Console.WriteLine();
//            Console.WriteLine(ReferansAdlari[r]);
//            Console.WriteLine($"{"Yontem",-24} {"Precision@3",-16} {"NDCG@5",-16} {"Spearman",-16}");

//            for (int m = 0; m < Y; m++)
//            {
//                int rr = r, mm = m;
//                string Hucre(int j) => OrtStd(
//                    Enumerable.Range(0, SeedSayisi).Select(s =>
//                        OrtNan(Enumerable.Range(0, PC).Select(pi => v[rr, mm, pi, s, j]))));

//                Console.WriteLine($"{YontemAdlari[m],-24} {Hucre(0),-16} {Hucre(1),-16} {Hucre(2),-16}");
//            }

//            foreach (var (metrikAdi, j) in new[] { ("Precision@3", 0), ("Spearman", 2) })
//            {
//                Console.WriteLine();
//                Console.WriteLine($"  Profil bazli {metrikAdi} (30 tohum ortalamasi)");
//                Console.Write($"  {"Yontem",-24}");
//                foreach (var spec in Profiles.All) Console.Write($"{spec.Ad,-20}");
//                Console.WriteLine();

//                for (int m = 0; m < Y; m++)
//                {
//                    Console.Write($"  {YontemAdlari[m],-24}");
//                    for (int pi = 0; pi < PC; pi++)
//                    {
//                        int rr = r, mm = m, pp = pi, jj = j;
//                        double ort = OrtNan(
//                            Enumerable.Range(0, SeedSayisi).Select(s => v[rr, mm, pp, s, jj]));
//                        Console.Write($"{ort,-20:F3}");
//                    }
//                    Console.WriteLine();
//                }
//            }
//        }

//        Directory.CreateDirectory("ciktilar");
//        string yol = Path.Combine("ciktilar", $"siralama_{setAdi}.csv");
//        File.WriteAllText(yol, csv.ToString(), Encoding.UTF8);
//        Console.WriteLine();
//        Console.WriteLine($"CSV yazildi: {yol}");
//    }

//    // ---- Siralama ve metrik yardimcilari ----

//    // Skoru buyukten kucuge sirala; esitlikte konu sirasi korunur (kararli).
//    private static int[] Sirala(double[] v)
//        => Enumerable.Range(0, v.Length).OrderByDescending(i => v[i]).ToArray();

//    private static double PAt3(double[] skor, double[] referans)
//    {
//        var tahmin = Sirala(skor).Take(K3).ToHashSet();
//        var gercek = Sirala(referans).Take(K3).ToHashSet();
//        return tahmin.Intersect(gercek).Count() / (double)K3;
//    }

//    private static double Ndcg(double[] skor, double[] referans, int k)
//    {
//        double Dcg(int[] sira)
//        {
//            double d = 0;
//            for (int i = 0; i < k && i < sira.Length; i++)
//                d += referans[sira[i]] / Math.Log2(i + 2);
//            return d;
//        }

//        double ideal = Dcg(Sirala(referans));
//        return ideal == 0 ? double.NaN : Dcg(Sirala(skor)) / ideal;
//    }

//    // Esit degerlere ortalama rutbe verilir.
//    private static double[] Rutbe(double[] v)
//    {
//        int n = v.Length;
//        var idx = Enumerable.Range(0, n).OrderBy(i => v[i]).ToArray();
//        var rutbe = new double[n];
//        int a = 0;
//        while (a < n)
//        {
//            int b = a;
//            while (b + 1 < n && v[idx[b + 1]] == v[idx[a]]) b++;
//            double ort = (a + b) / 2.0 + 1;
//            for (int j = a; j <= b; j++) rutbe[idx[j]] = ort;
//            a = b + 1;
//        }
//        return rutbe;
//    }

//    private static double Spearman(double[] x, double[] y)
//    {
//        var rx = Rutbe(x);
//        var ry = Rutbe(y);
//        double mx = rx.Average(), my = ry.Average();
//        double sxy = 0, sxx = 0, syy = 0;
//        for (int i = 0; i < rx.Length; i++)
//        {
//            sxy += (rx[i] - mx) * (ry[i] - my);
//            sxx += (rx[i] - mx) * (rx[i] - mx);
//            syy += (ry[i] - my) * (ry[i] - my);
//        }
//        return sxx == 0 || syy == 0 ? double.NaN : sxy / Math.Sqrt(sxx * syy);
//    }

//    private static double OrtNan(IEnumerable<double> degerler)
//    {
//        var l = degerler.Where(x => !double.IsNaN(x)).ToList();
//        return l.Count == 0 ? double.NaN : l.Average();
//    }

//    private static string OrtStd(IEnumerable<double> degerler)
//    {
//        var d = degerler.Where(x => !double.IsNaN(x)).ToList();
//        if (d.Count == 0) return "n/a";
//        double ort = d.Average();
//        double sd = d.Count > 1
//            ? Math.Sqrt(d.Sum(x => (x - ort) * (x - ort)) / (d.Count - 1))
//            : 0;
//        return $"{ort:F3}+/-{sd:F3}";
//    }
//}
using System.Globalization;
using System.Text;
using Core;

namespace Simulation;

public static class SiralamaDeney
{
    public const int SeedSayisi = 30;
    private const int K3 = 3;
    private const int K5 = 5;
    private const double TKritik = 2.045; // t dagilimi, 29 serbestlik derecesi, %95

    private static readonly string[] YontemAdlari =
    {
        "M0 Rastgele",
        "M1 Naive 1-C/N",
        "M2 Bayes 1-S",
        "M3 Bayes+gamma kesif",
        "M5 D skoru",
        "M6 P skoru (tam)"
    };

    private static readonly string[] ReferansAdlari =
    {
        "REFERANS A: saf aciliyet = 1 - thetaEtkin",
        "REFERANS B: sinav agirlikli = (1 - thetaEtkin) x W_exam"
    };

    private static double[] Skorlar(
        int m, List<RecommendationItem> items, AlgorithmParameters p, Random rng)
    {
        var s = new double[items.Count];
        for (int i = 0; i < s.Length; i++)
        {
            var it = items[i];
            s[i] = m switch
            {
                0 => rng.NextDouble(),
                1 => it.SolvedCount == 0 ? 0.0 : 1.0 - (double)it.CorrectCount / it.SolvedCount,
                2 => 1.0 - it.SmoothedAccuracy,
                3 => (1.0 - it.SmoothedAccuracy) * (1.0 + p.ExplorationCoef * (1.0 - it.Confidence)),
                4 => it.Deficiency,
                _ => it.Priority
            };
        }
        return s;
    }

    public static void Calistir(int baseSeed, string setAdi)
    {
        var p = new AlgorithmParameters();
        int Y = YontemAdlari.Length;
        int R = ReferansAdlari.Length;
        int PC = Profiles.All.Length;

        // [referans, yontem, profil, tohum, metrik(0=P@3, 1=NDCG@5, 2=Spearman)]
        var v = new double[R, Y, PC, SeedSayisi, 3];

        var inv = CultureInfo.InvariantCulture;
        string F(double d) => double.IsNaN(d) ? "" : d.ToString("F4", inv);

        var csv = new StringBuilder();
        csv.AppendLine("Set,Referans,Yontem,Profil,Seed,PrecisionAt3,NdcgAt5,Spearman");

        for (int s = 0; s < SeedSayisi; s++)
        {
            for (int pi = 0; pi < PC; pi++)
            {
                int seed = baseSeed + s * 10 + pi;
                var konular = SyntheticStudentGenerator.Generate(Profiles.All[pi], seed);
                var items = konular
                    .Select(k => RecommendationEngine.Evaluate(
                        new TopicProgress(k.Konu, k.N, k.C, k.Dt, k.ExamWeight), p))
                    .ToList();

                var refler = new double[R][];
                refler[0] = konular.Select(k => 1.0 - k.ThetaEtkin).ToArray();
                refler[1] = konular.Select(k => (1.0 - k.ThetaEtkin) * k.ExamWeight).ToArray();

                for (int m = 0; m < Y; m++)
                {
                    var rng = new Random(seed * 31 + 7);
                    var skor = Skorlar(m, items, p, rng);

                    for (int r = 0; r < R; r++)
                    {
                        double p3 = PAt3(skor, refler[r]);
                        double nd = Ndcg(skor, refler[r], K5);
                        double sp = Spearman(skor, refler[r]);
                        v[r, m, pi, s, 0] = p3;
                        v[r, m, pi, s, 1] = nd;
                        v[r, m, pi, s, 2] = sp;

                        csv.AppendLine(string.Join(",",
                            setAdi, r == 0 ? "A" : "B", YontemAdlari[m], Profiles.All[pi].Ad,
                            seed, F(p3), F(nd), F(sp)));
                    }
                }
            }
        }

        Console.WriteLine($"Set: {setAdi}, {SeedSayisi} tohum, tohum {baseSeed}..{baseSeed + SeedSayisi * 10 - 1}");
        Console.WriteLine("Her ogrenci 10 konu siralar. Genel tablo: once 5 profilin ortalamasi, sonra 30 tohum ortalamasi +/- std.");
        Console.WriteLine($"Beklenti: rastgele siralamada P@3 yaklasik {(double)K3 / 10:F2}, Spearman yaklasik 0.");

        for (int r = 0; r < R; r++)
        {
            Console.WriteLine();
            Console.WriteLine(ReferansAdlari[r]);
            Console.WriteLine($"{"Yontem",-24} {"Precision@3",-16} {"NDCG@5",-16} {"Spearman",-16}");

            for (int m = 0; m < Y; m++)
            {
                int rr = r, mm = m;
                string Hucre(int j) => OrtStd(
                    Enumerable.Range(0, SeedSayisi).Select(s =>
                        OrtNan(Enumerable.Range(0, PC).Select(pi => v[rr, mm, pi, s, j]))));

                Console.WriteLine($"{YontemAdlari[m],-24} {Hucre(0),-16} {Hucre(1),-16} {Hucre(2),-16}");
            }

            foreach (var (metrikAdi, j) in new[] { ("Precision@3", 0), ("Spearman", 2) })
            {
                Console.WriteLine();
                Console.WriteLine($"  Profil bazli {metrikAdi} (30 tohum ortalamasi)");
                Console.Write($"  {"Yontem",-24}");
                foreach (var spec in Profiles.All) Console.Write($"{spec.Ad,-20}");
                Console.WriteLine();

                for (int m = 0; m < Y; m++)
                {
                    Console.Write($"  {YontemAdlari[m],-24}");
                    for (int pi = 0; pi < PC; pi++)
                    {
                        int rr = r, mm = m, pp = pi, jj = j;
                        double ort = OrtNan(
                            Enumerable.Range(0, SeedSayisi).Select(s => v[rr, mm, pp, s, jj]));
                        Console.Write($"{ort,-20:F3}");
                    }
                    Console.WriteLine();
                }
            }
        }

        // ---- Eslestirilmis fark analizi ----
        Console.WriteLine();
        Console.WriteLine("ESLESTIRILMIS FARK ANALIZI (ayni tohumlar, 5 profil ortalamasi)");
        Console.WriteLine("Fark = yeni yontem - eski yontem. %95 GA = ort +/- 2.045 x sd / sqrt(30).");
        Console.WriteLine("GA sifiri icermiyorsa fark tohumlar arasinda tutarli; icerirse 'belirsiz'.");

        // Yontem indeksleri: 0=M0, 1=M1, 2=M2, 3=M3, 4=M5, 5=M6
        var ciftler = new (int Yeni, int Eski, string Anlam)[]
        {
            (2, 1, "M2-M1: Bayes duzeltmesi"),
            (3, 2, "M3-M2: gamma kesif bonusu"),
            (4, 2, "M5-M2: unutma + sikligi eklemek"),
            (5, 4, "M6-M5: sinav agirligi + kesif")
        };

        for (int r = 0; r < R; r++)
        {
            Console.WriteLine();
            Console.WriteLine(ReferansAdlari[r]);

            foreach (var (yeni, eski, anlam) in ciftler)
            {
                foreach (var (metrikAdi, j) in new[] { ("Precision@3", 0), ("Spearman", 2) })
                {
                    int rr = r, yy = yeni, ee = eski, jj = j;
                    var farklar = Enumerable.Range(0, SeedSayisi)
                        .Select(s =>
                            OrtNan(Enumerable.Range(0, PC).Select(pi => v[rr, yy, pi, s, jj])) -
                            OrtNan(Enumerable.Range(0, PC).Select(pi => v[rr, ee, pi, s, jj])))
                        .Where(x => !double.IsNaN(x))
                        .ToArray();

                    double ort = farklar.Average();
                    double sd = Math.Sqrt(farklar.Sum(x => (x - ort) * (x - ort)) / (farklar.Length - 1));
                    double yarim = TKritik * sd / Math.Sqrt(farklar.Length);
                    double alt = ort - yarim, ust = ort + yarim;
                    string sonuc = (alt > 0 || ust < 0) ? "tutarli" : "belirsiz";

                    Console.WriteLine(
                        $"  {anlam,-34} {metrikAdi,-12} fark={ort,7:F3}  GA=[{alt,7:F3}, {ust,7:F3}]  {sonuc}");
                }
            }
        }

        Directory.CreateDirectory("ciktilar");
        string yol = Path.Combine("ciktilar", $"siralama_{setAdi}.csv");
        File.WriteAllText(yol, csv.ToString(), Encoding.UTF8);
        Console.WriteLine();
        Console.WriteLine($"CSV yazildi: {yol}");
    }

    // ---- Siralama ve metrik yardimcilari ----

    // Skoru buyukten kucuge sirala; esitlikte konu sirasi korunur (kararli).
    private static int[] Sirala(double[] v)
        => Enumerable.Range(0, v.Length).OrderByDescending(i => v[i]).ToArray();

    private static double PAt3(double[] skor, double[] referans)
    {
        var tahmin = Sirala(skor).Take(K3).ToHashSet();
        var gercek = Sirala(referans).Take(K3).ToHashSet();
        return tahmin.Intersect(gercek).Count() / (double)K3;
    }

    private static double Ndcg(double[] skor, double[] referans, int k)
    {
        double Dcg(int[] sira)
        {
            double d = 0;
            for (int i = 0; i < k && i < sira.Length; i++)
                d += referans[sira[i]] / Math.Log2(i + 2);
            return d;
        }

        double ideal = Dcg(Sirala(referans));
        return ideal == 0 ? double.NaN : Dcg(Sirala(skor)) / ideal;
    }

    // Esit degerlere ortalama rutbe verilir.
    private static double[] Rutbe(double[] v)
    {
        int n = v.Length;
        var idx = Enumerable.Range(0, n).OrderBy(i => v[i]).ToArray();
        var rutbe = new double[n];
        int a = 0;
        while (a < n)
        {
            int b = a;
            while (b + 1 < n && v[idx[b + 1]] == v[idx[a]]) b++;
            double ort = (a + b) / 2.0 + 1;
            for (int j = a; j <= b; j++) rutbe[idx[j]] = ort;
            a = b + 1;
        }
        return rutbe;
    }

    private static double Spearman(double[] x, double[] y)
    {
        var rx = Rutbe(x);
        var ry = Rutbe(y);
        double mx = rx.Average(), my = ry.Average();
        double sxy = 0, sxx = 0, syy = 0;
        for (int i = 0; i < rx.Length; i++)
        {
            sxy += (rx[i] - mx) * (ry[i] - my);
            sxx += (rx[i] - mx) * (rx[i] - mx);
            syy += (ry[i] - my) * (ry[i] - my);
        }
        return sxx == 0 || syy == 0 ? double.NaN : sxy / Math.Sqrt(sxx * syy);
    }

    private static double OrtNan(IEnumerable<double> degerler)
    {
        var l = degerler.Where(x => !double.IsNaN(x)).ToList();
        return l.Count == 0 ? double.NaN : l.Average();
    }

    private static string OrtStd(IEnumerable<double> degerler)
    {
        var d = degerler.Where(x => !double.IsNaN(x)).ToList();
        if (d.Count == 0) return "n/a";
        double ort = d.Average();
        double sd = d.Count > 1
            ? Math.Sqrt(d.Sum(x => (x - ort) * (x - ort)) / (d.Count - 1))
            : 0;
        return $"{ort:F3}+/-{sd:F3}";
    }
}