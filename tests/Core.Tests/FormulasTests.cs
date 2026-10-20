//using Core;

//namespace Core.Tests;

//public class FormulasTests
//{
//    private static readonly AlgorithmParameters P = new();
//    private const double TIdeal = 7.0;
//    private const double WExam = 1.5;

//    // Bir konu için S, gamma, D, P degerlerini hesaplar
//    private static (double S, double Gamma, double D, double Pri) Hesapla(int n, int c, double dt)
//    {
//        var s = Formulas.SmoothedAccuracy(c, n, P);
//        var g = Formulas.Confidence(n, P);
//        var r = Formulas.Recency(dt, P);
//        var f = Formulas.FrequencyGap(dt, TIdeal);
//        var d = Formulas.Deficiency(s, r, f, P);
//        var pri = Formulas.Priority(d, WExam, g, P);
//        return (s, g, d, pri);
//    }

//    [Fact]
//    public void Senaryo1_AzSoruTamDogru()
//    {
//        var x = Hesapla(n: 1, c: 1, dt: 5);
//        Assert.Equal(0.60, x.S, 2);
//        Assert.Equal(0.06, x.Gamma, 2);
//        Assert.Equal(0.41, x.D, 2);
//        Assert.Equal(0.73, x.Pri, 2);
//    }

//    [Fact]
//    public void Senaryo2_AzSoruTamYanlis()
//    {
//        var x = Hesapla(n: 2, c: 0, dt: 1);
//        Assert.Equal(0.33, x.S, 2);
//        Assert.Equal(0.12, x.Gamma, 2);
//        Assert.Equal(0.38, x.D, 2);
//        Assert.Equal(0.66, x.Pri, 2);
//    }

//    [Fact]
//    public void Senaryo3_YuksekBasariEski()
//    {
//        var x = Hesapla(n: 45, c: 40, dt: 38);
//        Assert.Equal(0.86, x.S, 2);
//        Assert.Equal(0.95, x.Gamma, 2);
//        Assert.Equal(0.53, x.D, 2);
//        Assert.Equal(0.80, x.Pri, 2);
//    }

//    [Fact]
//    public void Senaryo4_DusukBasariTaze()
//    {
//        var x = Hesapla(n: 50, c: 15, dt: 1);
//        Assert.Equal(0.31, x.S, 2);
//        Assert.Equal(0.96, x.Gamma, 2);
//        Assert.Equal(0.39, x.D, 2);
//        Assert.Equal(0.58, x.Pri, 2);
//    }

//    [Fact]
//    public void Senaryo5_DinamikGelisim()
//    {
//        var x = Hesapla(n: 70, c: 46, dt: 1);
//        Assert.Equal(0.65, x.S, 2);
//        Assert.Equal(0.99, x.Gamma, 2);
//        Assert.Equal(0.22, x.D, 2);
//        Assert.Equal(0.33, x.Pri, 2);
//    }

//    [Fact]
//    public void Sinir_N4ileN5Gecisi()
//    {
//        var n4 = Hesapla(n: 4, c: 1, dt: 1);
//        var n5 = Hesapla(n: 5, c: 1, dt: 1);
//        Assert.Equal(0.375, n4.S, 3);
//        Assert.Equal(0.333, n5.S, 3);
//        Assert.Equal(0.356, n4.D, 3);
//        Assert.Equal(0.377, n5.D, 3);
//    }

//    [Theory]
//    [InlineData(1, 0.065)]
//    [InlineData(5, 0.283)]
//    [InlineData(10, 0.487)]
//    [InlineData(30, 0.865)]
//    public void GammaTablosu(int n, double beklenen)
//        => Assert.Equal(beklenen, Formulas.Confidence(n, P), 3);

//    [Fact]
//    public void Sinir_HicSoruCozulmemis()
//    {
//        Assert.Equal(0.5, Formulas.SmoothedAccuracy(0, 0, P), 3); // oncul mu
//        Assert.Equal(0.0, Formulas.Confidence(0, P), 3);
//    }

//    [Fact]
//    public void Sinir_BugunCalisilmis()
//    {
//        Assert.Equal(1.0, Formulas.Recency(0, P), 3);
//        Assert.Equal(0.0, Formulas.FrequencyGap(0, TIdeal), 3);
//    }
//}
using Core;

namespace Core.Tests;

public class FormulasTests
{
    private static readonly AlgorithmParameters P = new();
    private const double TIdeal = 7.0;
    private const double WExam = 1.5;

    // Bir konu icin S, gamma, D, P degerlerini hesaplar
    private static (double S, double Gamma, double D, double Pri) Hesapla(int n, int c, double dt)
    {
        var s = Formulas.SmoothedAccuracy(c, n, P);
        var g = Formulas.Confidence(n, P);
        var r = Formulas.Recency(dt, P);
        var f = Formulas.FrequencyGap(dt, TIdeal);
        var d = Formulas.Deficiency(s, r, f, P);
        var pri = Formulas.Priority(d, WExam, g, P);
        return (s, g, d, pri);
    }

    [Fact]
    public void Senaryo1_AzSoruTamDogru()
    {
        var x = Hesapla(n: 1, c: 1, dt: 5);
        Assert.Equal(0.60, x.S, 2);
        Assert.Equal(0.06, x.Gamma, 2);
        Assert.Equal(0.41, x.D, 2);
        Assert.Equal(0.73, x.Pri, 2);
    }

    [Fact]
    public void Senaryo2_AzSoruTamYanlis()
    {
        var x = Hesapla(n: 2, c: 0, dt: 1);
        Assert.Equal(0.33, x.S, 2);
        Assert.Equal(0.12, x.Gamma, 2);
        Assert.Equal(0.38, x.D, 2);
        Assert.Equal(0.66, x.Pri, 2);
    }

    [Fact]
    public void Senaryo3_YuksekBasariEski()
    {
        var x = Hesapla(n: 45, c: 40, dt: 38);
        Assert.Equal(0.86, x.S, 2);
        Assert.Equal(0.95, x.Gamma, 2);
        Assert.Equal(0.53, x.D, 2);
        Assert.Equal(0.80, x.Pri, 2);
    }

    [Fact]
    public void Senaryo4_DusukBasariTaze()
    {
        var x = Hesapla(n: 50, c: 15, dt: 1);
        Assert.Equal(0.31, x.S, 2);
        Assert.Equal(0.96, x.Gamma, 2);
        Assert.Equal(0.39, x.D, 2);
        Assert.Equal(0.58, x.Pri, 2);
    }

    [Fact]
    public void Senaryo5_DinamikGelisim()
    {
        var x = Hesapla(n: 70, c: 46, dt: 1);
        Assert.Equal(0.65, x.S, 2);
        Assert.Equal(0.99, x.Gamma, 2);
        Assert.Equal(0.22, x.D, 2);
        Assert.Equal(0.33, x.Pri, 2);
    }

    [Fact]
    public void Sinir_N4ileN5Gecisi()
    {
        var n4 = Hesapla(n: 4, c: 1, dt: 1);
        var n5 = Hesapla(n: 5, c: 1, dt: 1);
        Assert.Equal(0.375, n4.S, 3);
        Assert.Equal(0.333, n5.S, 3);
        Assert.Equal(0.356, n4.D, 3);
        Assert.Equal(0.377, n5.D, 3);
    }

    // Rapor 5.1 tablosundaki 3 basamakli degerler yuvarlanmis oldugu icin
    // +-0.001 toleransla karsilastirilir.
    [Theory]
    [InlineData(1, 0.065)]
    [InlineData(3, 0.181)]
    [InlineData(5, 0.283)]
    [InlineData(10, 0.487)]
    [InlineData(15, 0.632)]
    [InlineData(30, 0.865)]
    public void GammaTablosu(int n, double beklenen)
    {
        var gercek = Formulas.Confidence(n, P);
        Assert.True(Math.Abs(gercek - beklenen) <= 0.001,
            $"N={n}: beklenen {beklenen}, hesaplanan {gercek:F5}");
    }

    [Fact]
    public void Sinir_HicSoruCozulmemis()
    {
        Assert.Equal(0.5, Formulas.SmoothedAccuracy(0, 0, P), 3); // oncul mu
        Assert.Equal(0.0, Formulas.Confidence(0, P), 3);
    }

    [Fact]
    public void Sinir_BugunCalisilmis()
    {
        Assert.Equal(1.0, Formulas.Recency(0, P), 3);
        Assert.Equal(0.0, Formulas.FrequencyGap(0, TIdeal), 3);
    }
}