namespace Simulation;

/// <summary>Uretilen bir konunun tum bilgisi (gizli gercek degerler dahil).</summary>
public record SyntheticTopic(
    int Seed,
    string Profil,
    string Konu,
    double Theta,          // gizli gercek yeterlilik (P5'te son deger)
    double LambdaUretici,
    int Dt,                // son calismadan beri gun
    int N,
    int C,
    int S14,               // son 14 gundeki seans sayisi
    double ThetaEtkin,     // bugunku gercek yeterlilik = Theta * exp(-lambda*dt)
    bool GercekEksik,      // ground truth: ThetaEtkin < 0.50
    double ExamWeight);

public static class SyntheticStudentGenerator
{
    public const int TopicCount = 10;
    public const double TruthThreshold = 0.50;

    private static double Uniform(Random rng, double min, double max)
        => min + (max - min) * rng.NextDouble();

    /// <summary>
    /// Bir ogrenci icin 10 konu uretir. Ayni seed her zaman ayni sonucu verir.
    /// cevaplarUnutmaliUretilsin=false: gecmis cevaplar unutma baslamadan once uretilir,
    /// ground truth ise bugunku duruma (unutma dahil) gore konur.
    /// </summary>
    public static List<SyntheticTopic> Generate(
        ProfileSpec spec, int seed, bool cevaplarUnutmaliUretilsin = false)
    {
        var rng = new Random(seed);
        var liste = new List<SyntheticTopic>();

        for (int i = 1; i <= TopicCount; i++)
        {
            double thetaSon = spec.Dinamik ? spec.ThetaMax : Uniform(rng, spec.ThetaMin, spec.ThetaMax);
            double lambda = Uniform(rng, spec.LambdaMin, spec.LambdaMax);
            int dt = rng.Next(spec.DtMin, spec.DtMax + 1);
            int n = rng.Next(spec.NMin, spec.NMax + 1);
            int s14 = rng.Next(spec.S14Min, spec.S14Max + 1);
            // Tutarlilik: son calisma 14 gunden eskiyse son 14 gunde oturum olamaz,
            // 14 gun icindeyse en az bir oturum vardir. Yalnizca S14'u duzeltir,
            // rastgele sayi sirasi degismez (diger tum degerler ayni kalir).
            s14 = dt > 14 ? 0 : Math.Max(1, s14);
            double examWeight = rng.Next(2, 7) / 2.0;   // 1.0 ... 3.0

            double unutma = Math.Exp(-lambda * dt);
            double thetaEtkin = thetaSon * unutma;

            int c = 0;
            for (int q = 0; q < n; q++)
            {
                double th = thetaSon;
                if (spec.Dinamik)
                {
                    double ilerleme = n > 1 ? (double)q / (n - 1) : 1.0;
                    th = spec.ThetaMin + (spec.ThetaMax - spec.ThetaMin) * ilerleme;
                }
                double pDogru = cevaplarUnutmaliUretilsin ? th * unutma : th;
                if (rng.NextDouble() < pDogru) c++;
            }

            liste.Add(new SyntheticTopic(
                seed, spec.Ad, $"Konu{i:D2}", thetaSon, lambda, dt, n, c, s14,
                thetaEtkin, thetaEtkin < TruthThreshold, examWeight));
        }
        return liste;
    }
}