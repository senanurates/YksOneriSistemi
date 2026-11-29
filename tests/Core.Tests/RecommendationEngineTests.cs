using Core;

namespace Core.Tests;

public class RecommendationEngineTests
{
    private static readonly AlgorithmParameters P = new();

    private static RecommendationItem Degerlendir(int n, int c, double dt)
        => RecommendationEngine.Evaluate(new TopicProgress("Konu", n, c, dt), P);

    // Rapor 5.6 tablosundaki 5 senaryonun Durum ve Eylem sonuclari
    [Theory]
    [InlineData(1, 1, 5, TopicStatus.SeviyeTespitGerekli, StudyAction.SeviyeTespitIlaveSoru)]
    [InlineData(2, 0, 1, TopicStatus.SeviyeTespitGerekli, StudyAction.SeviyeTespitIlaveSoru)]
    [InlineData(45, 40, 38, TopicStatus.Yeterli, StudyAction.Tekrar)]
    [InlineData(50, 15, 1, TopicStatus.Eksik, StudyAction.AcilKonuTekrari)]
    [InlineData(70, 46, 1, TopicStatus.Yeterli, StudyAction.DuzenliDenemeIlePekistir)]
    public void Senaryolar_DurumVeEylem(
        int n, int c, double dt, TopicStatus beklenenDurum, StudyAction beklenenEylem)
    {
        var x = Degerlendir(n, c, dt);
        Assert.Equal(beklenenDurum, x.Status);
        Assert.Equal(beklenenEylem, x.Action);
    }

    // N=4 -> N=5 gecisi (rapor 5.6): N=4 iken K1, N=5 iken Eksik
    [Fact]
    public void Sinir_N4_SeviyeTespitGerekli()
    {
        var x = Degerlendir(n: 4, c: 1, dt: 1);
        Assert.Equal(TopicStatus.SeviyeTespitGerekli, x.Status);
        Assert.Equal(StudyAction.SeviyeTespitIlaveSoru, x.Action);
    }

    [Fact]
    public void Sinir_N5_Eksik()
    {
        var x = Degerlendir(n: 5, c: 1, dt: 1);
        Assert.Equal(TopicStatus.Eksik, x.Status);
        Assert.Equal(StudyAction.AcilKonuTekrari, x.Action);
    }

    // DefThresh siniri: ayni konu (D yaklasik 0.53) esige gore farkli eylem alir
    [Fact]
    public void Sinir_DefThresh_Dusukken_Tekrar()
    {
        var x = RecommendationEngine.Evaluate(
            new TopicProgress("Konu", 45, 40, 38), P with { DefThresh = 0.45 });
        Assert.Equal(TopicStatus.Yeterli, x.Status);
        Assert.Equal(StudyAction.Tekrar, x.Action);
    }

    [Fact]
    public void Sinir_DefThresh_Yuksekken_Pekistir()
    {
        var x = RecommendationEngine.Evaluate(
            new TopicProgress("Konu", 45, 40, 38), P with { DefThresh = 0.60 });
        Assert.Equal(TopicStatus.Yeterli, x.Status);
        Assert.Equal(StudyAction.DuzenliDenemeIlePekistir, x.Action);
    }

    // Oncelik siralamasi (P_i buyukten kucuge): S3 0.80, S1 0.73, S2 0.66, S4 0.58, S5 0.33
    [Fact]
    public void Siralama_PriorityyeGore()
    {
        var konular = new[]
        {
            new TopicProgress("S1", 1, 1, 5),
            new TopicProgress("S2", 2, 0, 1),
            new TopicProgress("S3", 45, 40, 38),
            new TopicProgress("S4", 50, 15, 1),
            new TopicProgress("S5", 70, 46, 1),
        };

        var sirali = RecommendationEngine.Recommend(konular, P)
                                         .Select(x => x.Name)
                                         .ToArray();

        Assert.Equal(new[] { "S3", "S1", "S2", "S4", "S5" }, sirali);
    }

    // Varsayilan (aralik) modda S14 verilse de sonuc degismez
    [Fact]
    public void AralikModu_S14Gozardi()
    {
        var a = Degerlendir(n: 45, c: 40, dt: 38);
        var b = RecommendationEngine.Evaluate(
            new TopicProgress("Konu", 45, 40, 38, SessionsLast14Days: 4), P);
        Assert.Equal(a.Deficiency, b.Deficiency, 10);
        Assert.Equal(a.Action, b.Action);
    }

    // Seans modunda senaryo 3: S14 = 4 ise F = 0, D = 0,327 < 0,45 -> Pekistir;
    // S14 = 0 ise F = 1 ve sonuc aralik moduyla ayni (D = 0,53, Tekrar)
    [Fact]
    public void SeansModu_Senaryo3()
    {
        var ps = P with { FrequencyMode = FrequencyMode.Sessions };
        var dort = RecommendationEngine.Evaluate(
            new TopicProgress("Konu", 45, 40, 38, SessionsLast14Days: 4), ps);
        var sifir = RecommendationEngine.Evaluate(
            new TopicProgress("Konu", 45, 40, 38, SessionsLast14Days: 0), ps);

        Assert.Equal(0.327, dort.Deficiency, 3);
        Assert.Equal(StudyAction.DuzenliDenemeIlePekistir, dort.Action);
        Assert.Equal(Degerlendir(n: 45, c: 40, dt: 38).Deficiency, sifir.Deficiency, 10);
        Assert.Equal(StudyAction.Tekrar, sifir.Action);
    }

    // Seans modunda S14 zorunludur ve negatif olamaz
    [Fact]
    public void SeansModu_S14Eksik_HataFirlatir()
    {
        var ps = P with { FrequencyMode = FrequencyMode.Sessions };
        Assert.Throws<ArgumentException>(() => RecommendationEngine.Evaluate(
            new TopicProgress("Konu", 45, 40, 38), ps));
        Assert.Throws<ArgumentException>(() => RecommendationEngine.Evaluate(
            new TopicProgress("Konu", 45, 40, 38, SessionsLast14Days: -1), ps));
    }

    [Fact]
    public void GecersizGirdi_HataFirlatir()
    {
        Assert.Throws<ArgumentException>(() => Degerlendir(n: 3, c: 5, dt: 1));
        Assert.Throws<ArgumentException>(() => Degerlendir(n: 3, c: 1, dt: -1));
        Assert.Throws<ArgumentException>(() => Degerlendir(n: 3, c: -1, dt: 1));
        Assert.Throws<ArgumentException>(() => RecommendationEngine.Evaluate(
            new TopicProgress("Konu", 10, 5, 1, ExamWeight: 0), P));
        Assert.Throws<ArgumentException>(() => RecommendationEngine.Evaluate(
            new TopicProgress("Konu", 10, 5, 1, IdealIntervalDays: 0), P));
    }
}