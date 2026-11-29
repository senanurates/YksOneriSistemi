using QuestionBank;

namespace Core.Tests;

/// <summary>
/// Soru havuzunun yapisal testleri. Cevaplarin matematiksel dogrulugu ayrica
/// tools/soru_dogrula.py ile bagimsiz olarak yeniden hesaplanir.
/// </summary>
public class QuestionBankTests
{
    private static readonly QuestionBankData Havuz = QuestionBankGenerator.Generate();
    private static readonly string[] Harfler = { "A", "B", "C", "D", "E" };

    private static string[] Secenekler(Question q)
        => new[] { q.OptionA, q.OptionB, q.OptionC, q.OptionD, q.OptionE };

    [Fact]
    public void Havuz_14Konu_HerKonuda25Soru()
    {
        Assert.Equal(14, Havuz.Topics.Count);
        Assert.Equal(350, Havuz.Questions.Count);
        foreach (var t in Havuz.Topics)
            Assert.Equal(25, Havuz.Questions.Count(q => q.TopicId == t.Id));
    }

    [Fact]
    public void HerSoru_BesTekilSecenek_GecerliDogruHarf_GecerliZorluk()
    {
        foreach (var q in Havuz.Questions)
        {
            var s = Secenekler(q);
            Assert.True(s.All(x => !string.IsNullOrWhiteSpace(x)), $"Soru {q.Id}: bos secenek");
            Assert.True(s.Distinct().Count() == 5, $"Soru {q.Id}: secenekler tekil degil");
            Assert.Contains(q.CorrectOption, Harfler);
            Assert.InRange(q.Difficulty, 1, 3);
            Assert.False(string.IsNullOrWhiteSpace(q.Explanation), $"Soru {q.Id}: cozum yok");
        }
    }

    [Fact]
    public void IdVeMetinler_Tekil_KonularTanimli()
    {
        Assert.Equal(Havuz.Questions.Count, Havuz.Questions.Select(q => q.Id).Distinct().Count());
        Assert.Equal(Havuz.Questions.Count, Havuz.Questions.Select(q => q.Text).Distinct().Count());
        var konuIdleri = Havuz.Topics.Select(t => t.Id).ToHashSet();
        var dersIdleri = Havuz.Subjects.Select(s => s.Id).ToHashSet();
        Assert.All(Havuz.Questions, q => Assert.Contains(q.TopicId, konuIdleri));
        Assert.All(Havuz.Topics, t => Assert.Contains(t.SubjectId, dersIdleri));
    }

    // Dogru cevap her harfte %15-%25 arasinda olmali (tekduze dagilim %20).
    [Fact]
    public void DogruHarfDagilimi_Dengeli()
    {
        int n = Havuz.Questions.Count;
        foreach (var h in Harfler)
        {
            double oran = (double)Havuz.Questions.Count(q => q.CorrectOption == h) / n;
            Assert.InRange(oran, 0.15, 0.25);
        }
    }

    [Fact]
    public void HerKonuda_EnAzIkiZorlukDuzeyi()
    {
        foreach (var t in Havuz.Topics)
            Assert.True(Havuz.Questions.Where(q => q.TopicId == t.Id).Select(q => q.Difficulty).Distinct().Count() >= 2,
                $"{t.Code}: tek zorluk duzeyi");
    }

    [Fact]
    public void AyniTohum_AyniHavuz_JsonGidisDonus()
    {
        string a = QuestionBankGenerator.ToJson(QuestionBankGenerator.Generate());
        string b = QuestionBankGenerator.ToJson(QuestionBankGenerator.Generate());
        Assert.Equal(a, b);

        var geri = QuestionBankGenerator.FromJson(a);
        Assert.Equal(Havuz.Questions.Count, geri.Questions.Count);
        Assert.Equal(Havuz.Questions[0].Text, geri.Questions[0].Text);
        Assert.Equal(Havuz.Questions[^1].CorrectOption, geri.Questions[^1].CorrectOption);
    }

    // Depodaki data/soru_havuzu.json, uretecin su anki ciktisiyla ayni olmali.
    // Sablon degistirilip dosya yeniden uretilmezse bu test basarisiz olur:
    //   dotnet run --project src/Simulation -- soruhavuzu
    [Fact]
    public void DepodakiJson_UreticiyleAyni()
    {
        var dizin = new DirectoryInfo(AppContext.BaseDirectory);
        while (dizin is not null && !File.Exists(Path.Combine(dizin.FullName, "YksOneriSistemi.slnx")))
            dizin = dizin.Parent;
        Assert.NotNull(dizin);

        string yol = Path.Combine(dizin!.FullName, "data", "soru_havuzu.json");
        Assert.True(File.Exists(yol), $"Dosya yok: {yol}");

        string depodaki = File.ReadAllText(yol).Replace("\r\n", "\n").TrimEnd();
        string uretilen = QuestionBankGenerator.ToJson(Havuz).TrimEnd();
        Assert.True(depodaki == uretilen,
            "data/soru_havuzu.json guncel degil. Yeniden uretin: dotnet run --project src/Simulation -- soruhavuzu");
    }

    // ---- Kesir ve secenek uretici ----

    [Theory]
    [InlineData(6, 8, "3/4", "0,75")]
    [InlineData(10, 4, "5/2", "2,5")]
    [InlineData(-9, 3, "-3", "-3")]
    public void Kesir_SadelesirVeYazilir(long pay, long payda, string kesir, string ondalik)
    {
        var k = new Kesir(pay, payda);
        Assert.Equal(kesir, k.Yaz(Bicim.Kesir));
        Assert.Equal(ondalik, k.Yaz(Bicim.Ondalik));
    }

    [Fact]
    public void Kesir_SonsuzOndalik_OndalikBicimdeYazilamaz()
    {
        var k = new Kesir(1, 3);
        Assert.False(k.YazilabilirMi(Bicim.Ondalik));
        Assert.Throws<InvalidOperationException>(() => k.Yaz(Bicim.Ondalik));
    }

    [Fact]
    public void SecenekUretici_SiraliVeDogruCevabiIcerir()
    {
        var t = new SoruTaslagi
        {
            SablonId = "TEST", Zorluk = 1, Metin = "Test", Cozum = "Test",
            Dogru = 12, Tuzaklar = new Kesir[] { 6, 24, 13 },
            Parametreler = new Dictionary<string, double>(),
        };
        for (int seed = 0; seed < 50; seed++)
        {
            var (sec, dogru) = SecenekUretici.Olustur(t, new Random(seed));
            Assert.Equal("12", sec[dogru]);
            var degerler = sec.Select(double.Parse).ToArray();
            Assert.Equal(degerler.OrderBy(x => x).ToArray(), degerler);
            Assert.All(degerler, d => Assert.True(d > 0));
        }
    }
}
