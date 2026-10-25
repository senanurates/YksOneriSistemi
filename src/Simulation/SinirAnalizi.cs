using Core;

namespace Simulation;

/// <summary>Deterministik sinir analizi (rastgelelik yok).</summary>
public static class SinirAnalizi
{
    private static readonly AlgorithmParameters P = new();

    private static RecommendationItem Ev(int n, int c, double dt = 1)
        => RecommendationEngine.Evaluate(new TopicProgress("Konu", n, c, dt), P);

    private static double LogFakt(int x)
    {
        double s = 0;
        for (int i = 2; i <= x; i++) s += Math.Log(i);
        return s;
    }

    private static double BinomPmf(int n, int k, double th)
        => Math.Exp(LogFakt(n) - LogFakt(k) - LogFakt(n - k)
                    + k * Math.Log(th) + (n - k) * Math.Log(1 - th));

    public static void Calistir()
    {
        int[] nler = { 1, 3, 4, 5, 10, 15, 30 };

        Console.WriteLine("TABLO 1: Ornek sayisina gore davranis (dt = 1 gun)");
        Console.WriteLine($"{"N",3} {"gamma",7} {"S_max",7} {"S_min",7}  {"hepsi dogru",-22} {"hepsi yanlis",-22} {"En buyuk C (Eksik)",-20}");
        foreach (int n in nler)
        {
            var dogru = Ev(n, n);
            var yanlis = Ev(n, 0);
            string kritik = "karar yok (N<NMin)";
            if (n >= P.NMin)
            {
                int cmax = -1;
                for (int c = 0; c <= n; c++)
                    if (Ev(n, c).Status == TopicStatus.Eksik) cmax = c;
                kritik = cmax < 0 ? "yok" : $"C={cmax} (C/N={(double)cmax / n:F3})";
            }
            Console.WriteLine(
                $"{n,3} {dogru.Confidence,7:F3} {dogru.SmoothedAccuracy,7:F3} {yanlis.SmoothedAccuracy,7:F3}  " +
                $"{dogru.Status,-22} {yanlis.Status,-22} {kritik,-20}");
        }

        Console.WriteLine();
        Console.WriteLine("TABLO 2: Gercek yeterlilik theta iken algoritmanin 'Eksik' deme olasiligi (binom, dt = 1)");
        Console.WriteLine("theta < 0.5 icin 'Eksik' dogru karardir; theta > 0.5 icin yanlis alarmdir.");
        double[] thetalar = { 0.4, 0.5, 0.6, 0.7 };
        Console.Write($"{"N",3}");
        foreach (var th in thetalar)
        {
            string baslik = "theta=" + th.ToString("F1");
            Console.Write($" {baslik,-12}");
        }
        Console.WriteLine();
        foreach (int n in new[] { 5, 10, 15, 30, 50 })
        {
            Console.Write($"{n,3}");
            foreach (var th in thetalar)
            {
                double pe = 0;
                for (int c = 0; c <= n; c++)
                    if (Ev(n, c).Status == TopicStatus.Eksik) pe += BinomPmf(n, c, th);
                Console.Write($" {pe,-12:F3}");
            }
            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine("TABLO 3: N = 4 ve N = 5 gecisi (dt = 1 gun)");
        foreach (int n in new[] { 4, 5 })
            for (int c = 0; c <= n; c++)
            {
                var r = Ev(n, c);
                Console.WriteLine(
                    $"N={n} C={c} S={r.SmoothedAccuracy:F3} gamma={r.Confidence:F3} " +
                    $"D={r.Deficiency:F3} | {r.Status} / {r.Action}");
            }

        Console.WriteLine();
        Console.WriteLine($"TABLO 4: D = {P.DefThresh:F2} esigi (Pekistir -> Tekrar gecisi), Yeterli konularda");
        foreach (var (n, c) in new[] { (45, 40), (70, 46) })
        {
            int gecis = -1;
            for (int dt = 1; dt <= 60; dt++)
                if (Ev(n, c, dt).Deficiency >= P.DefThresh) { gecis = dt; break; }

            if (gecis < 0)
            {
                Console.WriteLine($"N={n} C={c}: 60 gun icinde esik asilmiyor");
                continue;
            }
            var once = Ev(n, c, gecis - 1);
            var sonra = Ev(n, c, gecis);
            Console.WriteLine(
                $"N={n} C={c}: dt={gecis - 1} -> D={once.Deficiency:F4} ({once.Action}); " +
                $"dt={gecis} -> D={sonra.Deficiency:F4} ({sonra.Action})");
        }
    }
}