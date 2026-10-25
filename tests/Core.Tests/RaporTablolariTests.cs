using Core;

namespace Core.Tests;

public class RaporTablolariTests
{
    private static readonly AlgorithmParameters P = new();

    private static RecommendationItem Ev(int n, int c, double dt = 1)
        => RecommendationEngine.Evaluate(new TopicProgress("Konu", n, c, dt), P);

    // Rapor 5.1 tablosu: hepsi dogru (S_max) ve hepsi yanlis (S_min). Tolerans +-0.001.
    [Theory]
    [InlineData(1, 0.600, 0.400)]
    [InlineData(3, 0.714, 0.286)]
    [InlineData(5, 0.778, 0.222)]
    [InlineData(10, 0.857, 0.143)]
    [InlineData(15, 0.895, 0.105)]
    [InlineData(30, 0.941, 0.059)]
    public void SmaxSmin_Tablosu(int n, double smax, double smin)
    {
        double a = Formulas.SmoothedAccuracy(n, n, P);
        double b = Formulas.SmoothedAccuracy(0, n, P);
        Assert.True(Math.Abs(a - smax) <= 0.001, $"N={n} S_max: beklenen {smax}, hesaplanan {a:F5}");
        Assert.True(Math.Abs(b - smin) <= 0.001, $"N={n} S_min: beklenen {smin}, hesaplanan {b:F5}");
    }

    // Rapor 5.2 tablosu: farkli lambda ve gecen sure icin bilgi tazeligi R.
    [Theory]
    [InlineData(0.03, 7, 0.811)]
    [InlineData(0.03, 14, 0.657)]
    [InlineData(0.03, 30, 0.407)]
    [InlineData(0.05, 7, 0.705)]
    [InlineData(0.05, 14, 0.497)]
    [InlineData(0.05, 30, 0.223)]
    [InlineData(0.08, 7, 0.571)]
    [InlineData(0.08, 14, 0.326)]
    [InlineData(0.08, 30, 0.091)]
    public void UnutmaTablosu(double lambda, double dt, double beklenen)
    {
        var p = P with { Lambda = lambda };
        double r = Formulas.Recency(dt, p);
        Assert.True(Math.Abs(r - beklenen) <= 0.001,
            $"lambda={lambda}, dt={dt}: beklenen {beklenen}, hesaplanan {r:F5}");
    }

    // S tam 0.5 oldugunda (C = N/2) "Eksik" denmez: kosul S < 0.5 (kesin kucuktur).
    [Fact]
    public void Sinir_N10_C4Eksik_C5Yeterli()
    {
        Assert.Equal(TopicStatus.Eksik, Ev(10, 4).Status);
        Assert.Equal(TopicStatus.Yeterli, Ev(10, 5).Status);
    }

    // N >= 5 icin Durum "Eksik" ancak ve ancak 2C < N (Alpha=4, Mu=0.5 icin).
    [Fact]
    public void EksikKurali_TumKombinasyonlar()
    {
        for (int n = 5; n <= 40; n++)
            for (int c = 0; c <= n; c++)
                Assert.True((Ev(n, c).Status == TopicStatus.Eksik) == (2 * c < n),
                    $"N={n}, C={c}: Durum kurala uymuyor");
    }

    // N < NMin icin hicbir C degerinde Eksik/Yeterli karari verilmez (K1).
    [Fact]
    public void K1_NMinAltindaKararVerilmez()
    {
        for (int n = 0; n < P.NMin; n++)
            for (int c = 0; c <= n; c++)
            {
                var x = Ev(n, c);
                Assert.Equal(TopicStatus.SeviyeTespitGerekli, x.Status);
                Assert.Equal(StudyAction.SeviyeTespitIlaveSoru, x.Action);
            }
    }
}