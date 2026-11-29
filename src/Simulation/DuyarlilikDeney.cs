using System.Globalization;
using System.Text;
using Core;

namespace Simulation;

/// <summary>
/// Tek parametreli (OAT) duyarlilik analizi: her seferinde bir ayar degisir,
/// digerleri varsayilanda kalir. Tohumlar diger deneylerle aynidir.
/// </summary>
public static class DuyarlilikDeney
{
    public const int SeedSayisi = 30;

    private record Senaryo(string Grup, string Etiket, AlgorithmParameters P,
                           double GercekEsik, double TIdeal, bool Varsayilan);

    private record Ogrenci(int Seed, int ProfilIdx, List<SyntheticTopic> Konular,
                           double[] RefA, double[] RefB);

    private class Sonuc
    {
        public readonly List<Sayac> A1 = new();   // Protokol 1: yalniz karar verilenler
        public readonly List<Sayac> A2 = new();   // Protokol 2: karar yok = mudahale yok
        public readonly List<double> P3A = new();
        public readonly List<double> SpA = new();
        public readonly List<double> P3B = new();
        public readonly List<double> SpB = new();
        public readonly List<double> RhoD = new();
        public readonly List<double> RhoP = new();
        public readonly List<double> Top3 = new();
    }

    // N_min duyarliligi icin ek profil (raporda yok). Type alani yer tutucudur, uretimde kullanilmaz.
    private static readonly ProfileSpec EkProfil = new(
        ProfileType.P4_DusukOrneklem, "EK Karma Orneklem",
        0.40, 0.95,   // theta
        3, 30,        // N
        0, 6,         // S14 (kullanilmiyor)
        1, 14,        // dt
        0.02, 0.06);  // lambda_uretici

    private static List<Senaryo> SenaryoListesi()
    {
        var d = new AlgorithmParameters();
        var l = new List<Senaryo>();

        void Ekle(string grup, string etiket, AlgorithmParameters p,
                  double esik = 0.50, double tIdeal = 7.0, bool varsayilan = false)
            => l.Add(new Senaryo(grup, etiket, p, esik, tIdeal, varsayilan));

        foreach (double lam in new[] { 0.00, 0.03, 0.05, 0.08, 0.12 })
            Ekle("1. Unutma hizi (lambda)", $"lambda = {lam:F2}",
                 d with { Lambda = lam }, varsayilan: lam == 0.05);

        var agirliklar = new (double Wa, double Wr, double Wf)[]
        {
            (0.50, 0.30, 0.20), (0.60, 0.20, 0.20), (0.40, 0.40, 0.20), (0.40, 0.30, 0.30),
            (0.34, 0.33, 0.33), (0.70, 0.20, 0.10), (0.30, 0.50, 0.20)
        };
        foreach (var (wa, wr, wf) in agirliklar)
            Ekle("2. D skoru agirliklari", $"wa={wa:F2} wr={wr:F2} wf={wf:F2}",
                 d with { Wa = wa, Wr = wr, Wf = wf }, varsayilan: wa == 0.50 && wr == 0.30);

        foreach (double t in new[] { 0.45, 0.50, 0.55 })
            Ekle("3. Durum esigi (StatusThresh)", $"StatusThresh = {t:F2}",
                 d with { StatusThresh = t }, varsayilan: t == 0.50);

        foreach (double t in new[] { 0.40, 0.45, 0.50, 0.55 })
            Ekle("4. Tekrar esigi (DefThresh)", $"DefThresh = {t:F2}",
                 d with { DefThresh = t }, varsayilan: t == 0.45);

        foreach (double t in new[] { 0.45, 0.50, 0.55 })
            Ekle("5. Gercek eksik esigi (thetaEtkin)", $"gercek esik = {t:F2}",
                 d, esik: t, varsayilan: t == 0.50);

        foreach (double t in new[] { 2.0, 4.0, 7.0 })
            Ekle("6. Ideal tekrar araligi (T_ideal)", $"T_ideal = {t:F0} gun",
                 d, tIdeal: t, varsayilan: t == 7.0);

        return l;
    }

    private static List<RecommendationItem> Degerlendir(Ogrenci og, AlgorithmParameters p, double tIdeal)
        => og.Konular.Select(k => RecommendationEngine.Evaluate(
               new TopicProgress(k.Konu, k.N, k.C, k.Dt, k.ExamWeight, tIdeal), p)).ToList();

    public static void Calistir(int baseSeed, string setAdi)
    {
        int PC = Profiles.All.Length;
        var ogrenciler = new List<Ogrenci>();
        for (int s = 0; s < SeedSayisi; s++)
            for (int pi = 0; pi < PC; pi++)
            {
                int seed = baseSeed + s * 10 + pi;
                var konular = SyntheticStudentGenerator.Generate(Profiles.All[pi], seed);
                var refA = konular.Select(k => 1.0 - k.ThetaEtkin).ToArray();
                var refB = konular.Select(k => (1.0 - k.ThetaEtkin) * k.ExamWeight).ToArray();
                ogrenciler.Add(new Ogrenci(seed, pi, konular, refA, refB));
            }

        // Varsayilan ayarin skorlari: sira kararliligi icin referans
        var defP = new AlgorithmParameters();
        var defD = new double[ogrenciler.Count][];
        var defPr = new double[ogrenciler.Count][];
        for (int i = 0; i < ogrenciler.Count; i++)
        {
            var it = Degerlendir(ogrenciler[i], defP, 7.0);
            defD[i] = it.Select(x => x.Deficiency).ToArray();
            defPr[i] = it.Select(x => x.Priority).ToArray();
        }

        var sonuclar = new List<(Senaryo S, Sonuc R)>();
        foreach (var sc in SenaryoListesi())
        {
            var res = new Sonuc();
            for (int s = 0; s < SeedSayisi; s++)
            {
                var a1 = new Sayac();
                var a2 = new Sayac();
                var lp3a = new List<double>();
                var lspa = new List<double>();
                var lp3b = new List<double>();
                var lspb = new List<double>();
                var lrd = new List<double>();
                var lrp = new List<double>();
                var lt3 = new List<double>();

                for (int pi = 0; pi < PC; pi++)
                {
                    int idx = s * PC + pi;
                    var og = ogrenciler[idx];
                    var items = Degerlendir(og, sc.P, sc.TIdeal);
                    var dsk = items.Select(x => x.Deficiency).ToArray();
                    var psk = items.Select(x => x.Priority).ToArray();

                    for (int j = 0; j < items.Count; j++)
                    {
                        var it = items[j];
                        bool gercek = og.Konular[j].ThetaEtkin < sc.GercekEsik;
                        bool karar = it.Status != TopicStatus.SeviyeTespitGerekli;
                        bool mud = karar &&
                                   (it.Status == TopicStatus.Eksik || it.Deficiency >= sc.P.DefThresh);
                        var kr = new Karar(karar, mud);
                        a2.Ekle(gercek, kr);
                        if (karar) a1.Ekle(gercek, kr);
                    }

                    lp3a.Add(PAt3(psk, og.RefA));
                    lspa.Add(Spearman(psk, og.RefA));
                    lp3b.Add(PAt3(psk, og.RefB));
                    lspb.Add(Spearman(psk, og.RefB));
                    lrd.Add(Spearman(dsk, defD[idx]));
                    lrp.Add(Spearman(psk, defPr[idx]));
                    lt3.Add(Ilk3Ortusme(psk, defPr[idx]));
                }

                res.A1.Add(a1);
                res.A2.Add(a2);
                res.P3A.Add(Ort(lp3a));
                res.SpA.Add(Ort(lspa));
                res.P3B.Add(Ort(lp3b));
                res.SpB.Add(Ort(lspb));
                res.RhoD.Add(Ort(lrd));
                res.RhoP.Add(Ort(lrp));
                res.Top3.Add(Ort(lt3));
            }
            sonuclar.Add((sc, res));
        }

        Console.WriteLine($"Set: {setAdi}, {SeedSayisi} tohum, tohum {baseSeed}..{baseSeed + SeedSayisi * 10 - 1}");
        Console.WriteLine("Tek parametreli duyarlilik: her seferinde bir ayar degisir, digerleri varsayilanda kalir.");
        Console.WriteLine("Varsayilan satir (*) onceki metrik ve siralama deneylerindeki M6 sonuclariyla ayni cikmalidir.");

        foreach (var grup in sonuclar.GroupBy(x => x.S.Grup))
        {
            Console.WriteLine();
            Console.WriteLine("=== " + grup.Key + " ===");
            Console.WriteLine("SINIFLANDIRMA (M6 tam model; F1 = ortalama +/- std; Prot1/Prot2 = Protokol 1/2)");
            Console.WriteLine(
                $"{"Ayar",-34} {"Precision",9} {"Recall(Prot2)",13} {"Recall(Prot1)",13} {"F1(Prot2)",15} {"FPR(Prot2)",10} {"Kapsam",7}");
            foreach (var (sc, r) in grup)
            {
                Console.WriteLine(
                    $"{Etiket(sc),-34} {Ort(r.A2.Select(q => q.Precision)),9:F3} " +
                    $"{Ort(r.A2.Select(q => q.Recall)),13:F3} {Ort(r.A1.Select(q => q.Recall)),13:F3} " +
                    $"{OrtStd(r.A2.Select(q => q.F1)),15} {Ort(r.A2.Select(q => q.Fpr)),10:F3} " +
                    $"{Ort(r.A2.Select(q => q.Coverage)),7:F2}");
            }

            Console.WriteLine();
            Console.WriteLine("SIRALAMA (P skoru kalitesi; rho = varsayilan ayara gore sira korelasyonu)");
            Console.WriteLine(
                $"{"Ayar",-34} {"P@3(A)",7} {"Sp(A)",7} {"P@3(B)",7} {"Sp(B)",7} {"rho D",7} {"rho P",7} {"Top3",6}");
            foreach (var (sc, r) in grup)
            {
                Console.WriteLine(
                    $"{Etiket(sc),-34} {Ort(r.P3A),7:F3} {Ort(r.SpA),7:F3} {Ort(r.P3B),7:F3} " +
                    $"{Ort(r.SpB),7:F3} {Ort(r.RhoD),7:F3} {Ort(r.RhoP),7:F3} {Ort(r.Top3),6:F3}");
            }
        }

        BayesEtiketEtkisi(ogrenciler, setAdi);
        NMinEkProfil(baseSeed, setAdi);

        // CSV
        var inv = CultureInfo.InvariantCulture;
        string F(double v) => double.IsNaN(v) ? "" : v.ToString("F4", inv);
        var csv = new StringBuilder();
        csv.AppendLine("Grup,Etiket,Lambda,NMin,Wa,Wr,Wf,StatusThresh,DefThresh,GercekEsik,TIdeal," +
                       "Precision,RecallProt2,RecallProt1,F1Prot2,FprProt2,Kapsam,P3A,SpA,P3B,SpB,RhoD,RhoP,Top3");
        foreach (var (sc, r) in sonuclar)
        {
            var p = sc.P;
            csv.AppendLine(string.Join(",",
                "\"" + sc.Grup + "\"", "\"" + sc.Etiket + "\"",
                F(p.Lambda), p.NMin, F(p.Wa), F(p.Wr), F(p.Wf), F(p.StatusThresh), F(p.DefThresh),
                F(sc.GercekEsik), F(sc.TIdeal),
                F(Ort(r.A2.Select(q => q.Precision))), F(Ort(r.A2.Select(q => q.Recall))),
                F(Ort(r.A1.Select(q => q.Recall))), F(Ort(r.A2.Select(q => q.F1))),
                F(Ort(r.A2.Select(q => q.Fpr))), F(Ort(r.A2.Select(q => q.Coverage))),
                F(Ort(r.P3A)), F(Ort(r.SpA)), F(Ort(r.P3B)), F(Ort(r.SpB)),
                F(Ort(r.RhoD)), F(Ort(r.RhoP)), F(Ort(r.Top3))));
        }
        Directory.CreateDirectory("ciktilar");
        string yol = Path.Combine("ciktilar", $"duyarlilik_{setAdi}.csv");
        File.WriteAllText(yol, csv.ToString(), Encoding.UTF8);
        Console.WriteLine();
        Console.WriteLine($"CSV yazildi: {yol}");
    }

    // ---- Bayes duzeltmesinin etiket etkisi ----
    private static void BayesEtiketEtkisi(List<Ogrenci> ogrenciler, string setAdi)
    {
        var inv = CultureInfo.InvariantCulture;
        string F(double v) => double.IsNaN(v) ? "" : v.ToString("F4", inv);
        var csv = new StringBuilder();
        csv.AppendLine("Esik,Yontem,Precision,Recall,F1,FPR,FarkliKonu,ToplamKonu");
        var p = new AlgorithmParameters();
        int PC = Profiles.All.Length;

        Console.WriteLine();
        Console.WriteLine("=== BAYES DUZELTMESININ ETIKET ETKISI ===");
        Console.WriteLine("M1: C/N < t, M2: (C+2)/(N+4) < t. 5 profil, gercek esik 0,50, her konu icin karar verilir.");
        Console.WriteLine(
            $"{"t",-6} {"Yontem",-8} {"Precision",9} {"Recall",8} {"F1",8} {"FPR",8} {"M1/M2 farkli konu",20}");

        foreach (double t in new[] { 0.45, 0.50, 0.55 })
        {
            var m1 = new List<Sayac>();
            var m2 = new List<Sayac>();
            int farkli = 0, toplam = 0;

            for (int s = 0; s < SeedSayisi; s++)
            {
                var c1 = new Sayac();
                var c2 = new Sayac();
                for (int pi = 0; pi < PC; pi++)
                    foreach (var k in ogrenciler[s * PC + pi].Konular)
                    {
                        if (k.N <= 0) continue;
                        bool gercek = k.ThetaEtkin < 0.50;
                        bool e1 = (double)k.C / k.N < t;
                        bool e2 = Formulas.SmoothedAccuracy(k.C, k.N, p) < t;
                        c1.Ekle(gercek, new Karar(true, e1));
                        c2.Ekle(gercek, new Karar(true, e2));
                        toplam++;
                        if (e1 != e2) farkli++;
                    }
                m1.Add(c1);
                m2.Add(c2);
            }

            Console.WriteLine(
                $"{t,-6:F2} {"M1",-8} {Ort(m1.Select(q => q.Precision)),9:F3} {Ort(m1.Select(q => q.Recall)),8:F3} " +
                $"{Ort(m1.Select(q => q.F1)),8:F3} {Ort(m1.Select(q => q.Fpr)),8:F3} {farkli + "/" + toplam,20}");
            Console.WriteLine(
                $"{"",-6} {"M2",-8} {Ort(m2.Select(q => q.Precision)),9:F3} {Ort(m2.Select(q => q.Recall)),8:F3} " +
                $"{Ort(m2.Select(q => q.F1)),8:F3} {Ort(m2.Select(q => q.Fpr)),8:F3}");

            foreach (var (ad, l) in new[] { ("M1", m1), ("M2", m2) })
                csv.AppendLine(string.Join(",", F(t), ad,
                    F(Ort(l.Select(q => q.Precision))), F(Ort(l.Select(q => q.Recall))),
                    F(Ort(l.Select(q => q.F1))), F(Ort(l.Select(q => q.Fpr))), farkli, toplam));
        }

        Directory.CreateDirectory("ciktilar");
        string yol = Path.Combine("ciktilar", $"duyarlilik_bayes_{setAdi}.csv");
        File.WriteAllText(yol, csv.ToString(), Encoding.UTF8);
        Console.WriteLine($"CSV yazildi: {yol}");
    }

    // ---- N_min duyarliligi: ek karma orneklem profili ----
    private static void NMinEkProfil(int baseSeed, string setAdi)
    {
        var inv = CultureInfo.InvariantCulture;
        string F(double v) => double.IsNaN(v) ? "" : v.ToString("F4", inv);
        var csv = new StringBuilder();
        csv.AppendLine("NMin,TP,FP,FN,TN,Precision,Recall,F1,FPR,Kapsam,GercekEksik,ToplamKonu");
        int ekBase = baseSeed + 300; // ana deneylerdeki tohumlarla cakismaz
        Console.WriteLine();
        Console.WriteLine("=== N_min DUYARLILIGI (EK karma orneklem profili, raporda yok) ===");
        Console.WriteLine("Ana 5 profilde hicbir konunun N degeri 4-29 araliginda olmadigindan N_min = 5, 8, 10");
        Console.WriteLine("ayirt edilemez. Bu yuzden N 3-30 arasinda degisen ek profil kullanilmistir.");
        Console.WriteLine($"{SeedSayisi} tohum x 10 konu = {SeedSayisi * 10} konu, sayilar havuzlanmistir (Protokol 2).");

        int gercekEksik = 0;
        for (int s = 0; s < SeedSayisi; s++)
            foreach (var k in SyntheticStudentGenerator.Generate(EkProfil, ekBase + s))
                if (k.ThetaEtkin < 0.50) gercekEksik++;
        Console.WriteLine($"Gercek eksik konu: {gercekEksik}/{SeedSayisi * 10}");

        Console.WriteLine(
            $"{"N_min",5} {"TP",5} {"FP",5} {"FN",5} {"TN",5} {"Precision",10} {"Recall",8} {"F1",8} {"FPR",8} {"Kapsam",8}");

        foreach (int nmin in new[] { 3, 5, 8, 10 })
        {
            var p = new AlgorithmParameters() with { NMin = nmin };
            var c = new Sayac();
            for (int s = 0; s < SeedSayisi; s++)
                foreach (var k in SyntheticStudentGenerator.Generate(EkProfil, ekBase + s))
                {
                    var r = RecommendationEngine.Evaluate(
                        new TopicProgress(k.Konu, k.N, k.C, k.Dt, k.ExamWeight), p);
                    bool gercek = k.ThetaEtkin < 0.50;
                    bool karar = r.Status != TopicStatus.SeviyeTespitGerekli;
                    bool mud = karar && (r.Status == TopicStatus.Eksik || r.Deficiency >= p.DefThresh);
                    c.Ekle(gercek, new Karar(karar, mud));
                }

            Console.WriteLine(
                $"{nmin,5} {c.TP,5} {c.FP,5} {c.FN,5} {c.TN,5} {c.Precision,10:F3} {c.Recall,8:F3} " +
                $"{c.F1,8:F3} {c.Fpr,8:F3} {c.Coverage,8:F2}");

            csv.AppendLine(string.Join(",", nmin, c.TP, c.FP, c.FN, c.TN,
                F(c.Precision), F(c.Recall), F(c.F1), F(c.Fpr), F(c.Coverage),
                gercekEksik, SeedSayisi * 10));
        }

        Directory.CreateDirectory("ciktilar");
        string yol = Path.Combine("ciktilar", $"duyarlilik_nmin_{setAdi}.csv");
        File.WriteAllText(yol, csv.ToString(), Encoding.UTF8);
        Console.WriteLine($"CSV yazildi: {yol}");
    }

    // ---- Yardimcilar ----
    private static string Etiket(Senaryo sc) => (sc.Varsayilan ? "* " : "  ") + sc.Etiket;

    private static int[] Sirala(double[] v)
        => Enumerable.Range(0, v.Length).OrderByDescending(i => v[i]).ToArray();

    private static double PAt3(double[] skor, double[] referans)
    {
        var tahmin = Sirala(skor).Take(3).ToHashSet();
        var gercek = Sirala(referans).Take(3).ToHashSet();
        return tahmin.Intersect(gercek).Count() / 3.0;
    }

    private static double Ilk3Ortusme(double[] a, double[] b)
        => Sirala(a).Take(3).Intersect(Sirala(b).Take(3)).Count() / 3.0;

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

    private static double Ort(IEnumerable<double> degerler)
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