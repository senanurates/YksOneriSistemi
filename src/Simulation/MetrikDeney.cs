using System.Globalization;
using System.Text;
using Core;

namespace Simulation;

/// <summary>Bir yontemin bir konu icin karari.</summary>
public record Karar(bool KararVerildi, bool Mudahale);

/// <summary>Karisiklik matrisi sayaci ve turetilmis metrikler.</summary>
public class Sayac
{
    public int TP, FP, FN, TN, KararSayisi, Toplam;

    public void Ekle(bool gercekEksik, Karar k)
    {
        Toplam++;
        if (k.KararVerildi) KararSayisi++;
        if (k.Mudahale && gercekEksik) TP++;
        else if (k.Mudahale) FP++;
        else if (gercekEksik) FN++;
        else TN++;
    }

    private static double Bol(int a, int b) => b == 0 ? double.NaN : (double)a / b;

    public double Precision => Bol(TP, TP + FP);
    public double Recall => Bol(TP, TP + FN);
    public double F1 => Bol(2 * TP, 2 * TP + FP + FN);
    public double Fpr => Bol(FP, FP + TN);
    public double Coverage => Bol(KararSayisi, Toplam);
}

public static class MetrikDeney
{
    public const int SeedSayisi = 30;

    private record Yontem(string Ad, Func<TopicProgress, AlgorithmParameters, Karar> Kural);

    private static readonly Yontem[] Yontemler =
    {
        new("M1 Naive C/N<0.5", (t, p) =>
            t.SolvedCount == 0
                ? new Karar(false, false)
                : new Karar(true, (double)t.CorrectCount / t.SolvedCount < p.StatusThresh)),

        new("M2 Yalniz Bayes S<0.5", (t, p) =>
            new Karar(true, Formulas.SmoothedAccuracy(t.CorrectCount, t.SolvedCount, p) < p.StatusThresh)),

        new("M4 Bayes+K1 (Eksik)", (t, p) =>
        {
            var r = RecommendationEngine.Evaluate(t, p);
            return new Karar(r.Status != TopicStatus.SeviyeTespitGerekli, r.Status == TopicStatus.Eksik);
        }),

        new("M6 Tam (Eksik|D>=0.45)", (t, p) =>
        {
            var r = RecommendationEngine.Evaluate(t, p);
            bool karar = r.Status != TopicStatus.SeviyeTespitGerekli;
            return new Karar(karar,
                karar && (r.Status == TopicStatus.Eksik || r.Deficiency >= p.DefThresh));
        }),
    };

    public static void Calistir(int baseSeed, string setAdi)
    {
        var p = new AlgorithmParameters();
        int y = Yontemler.Length;
        int pc = Profiles.All.Length;

        var havuz = new Sayac[y, pc];
        for (int m = 0; m < y; m++)
            for (int pi = 0; pi < pc; pi++)
                havuz[m, pi] = new Sayac();

        var protokol1 = new List<Sayac>[y];
        var protokol2 = new List<Sayac>[y];
        for (int m = 0; m < y; m++) { protokol1[m] = new(); protokol2[m] = new(); }

        var csv = new StringBuilder();
        csv.AppendLine("Set,SeedBaslangic,Yontem,Protokol,Precision,Recall,F1,FPR,Coverage,TP,FP,FN,TN");

        for (int s = 0; s < SeedSayisi; s++)
        {
            var a1 = new Sayac[y];
            var a2 = new Sayac[y];
            for (int m = 0; m < y; m++) { a1[m] = new Sayac(); a2[m] = new Sayac(); }

            for (int pi = 0; pi < pc; pi++)
            {
                int seed = baseSeed + s * 10 + pi;
                foreach (var k in SyntheticStudentGenerator.Generate(Profiles.All[pi], seed))
                {
                    var t = new TopicProgress(k.Konu, k.N, k.C, k.Dt, k.ExamWeight);
                    for (int m = 0; m < y; m++)
                    {
                        var karar = Yontemler[m].Kural(t, p);
                        a2[m].Ekle(k.GercekEksik, karar);                       // Protokol 2: hepsi
                        if (karar.KararVerildi) a1[m].Ekle(k.GercekEksik, karar); // Protokol 1: sadece karar verilenler
                        havuz[m, pi].Ekle(k.GercekEksik, karar);
                    }
                }
            }

            for (int m = 0; m < y; m++)
            {
                protokol1[m].Add(a1[m]);
                protokol2[m].Add(a2[m]);
                CsvSatir(csv, setAdi, baseSeed + s * 10, Yontemler[m].Ad, 1, a1[m], a2[m].Coverage);
                CsvSatir(csv, setAdi, baseSeed + s * 10, Yontemler[m].Ad, 2, a2[m], a2[m].Coverage);
            }
        }

        Console.WriteLine($"Set: {setAdi}, {SeedSayisi} tohum, tohum {baseSeed}..{baseSeed + SeedSayisi * 10 - 1}");
        Console.WriteLine("Her tohum: 5 profil x 10 konu = 50 konu. Deger = ortalama +/- standart sapma (tohumlar arasi).");

        for (int prot = 1; prot <= 2; prot++)
        {
            Console.WriteLine();
            Console.WriteLine(prot == 1
                ? "PROTOKOL 1: yalniz karar verilen konular"
                : "PROTOKOL 2: karar verilmeyen konu = 'mudahale yok'");
            Console.WriteLine(
                $"{"Yontem",-26} {"Precision",-14} {"Recall",-14} {"F1",-14} {"FPR",-14} {"Coverage",-14}");
            for (int m = 0; m < y; m++)
            {
                var liste = prot == 1 ? protokol1[m] : protokol2[m];
                Console.WriteLine(
                    $"{Yontemler[m].Ad,-26} " +
                    $"{OrtStd(liste.Select(c => c.Precision)),-14} " +
                    $"{OrtStd(liste.Select(c => c.Recall)),-14} " +
                    $"{OrtStd(liste.Select(c => c.F1)),-14} " +
                    $"{OrtStd(liste.Select(c => c.Fpr)),-14} " +
                    $"{OrtStd(protokol2[m].Select(c => c.Coverage)),-14}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("PROFIL BAZLI (30 tohum havuzlanmis, Protokol 2, her profilde 300 konu)");
        for (int m = 0; m < y; m++)
        {
            for (int pi = 0; pi < pc; pi++)
            {
                var c = havuz[m, pi];
                Console.WriteLine(
                    $"{Yontemler[m].Ad,-26} {Profiles.All[pi].Ad,-20} " +
                    $"TP={c.TP,3} FP={c.FP,3} FN={c.FN,3} TN={c.TN,3} coverage={c.Coverage:F2}");
            }
            Console.WriteLine();
        }

        Directory.CreateDirectory("ciktilar");
        string yol = Path.Combine("ciktilar", $"metrik_{setAdi}.csv");
        File.WriteAllText(yol, csv.ToString(), Encoding.UTF8);
        Console.WriteLine($"CSV yazildi: {yol}");
    }

    private static void CsvSatir(StringBuilder csv, string set, int seed, string yontem,
                                 int protokol, Sayac c, double coverage)
    {
        string F(double d) => double.IsNaN(d) ? "" : d.ToString("F4", CultureInfo.InvariantCulture);
        csv.AppendLine(string.Join(",",
            set, seed, yontem, protokol,
            F(c.Precision), F(c.Recall), F(c.F1), F(c.Fpr), F(coverage),
            c.TP, c.FP, c.FN, c.TN));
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