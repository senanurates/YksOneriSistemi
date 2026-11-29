using System.Text.Encodings.Web;
using System.Text.Json;
using QuestionBank.Sablonlar;

namespace QuestionBank;

/// <summary>
/// Soru havuzunu sablonlardan uretir. Ayni tohum her zaman ayni havuzu verir.
/// Her konuda sablonlar sirayla kullanilir (zorluk dagilimi dengeli olur), ayni metin
/// iki kez uretilmez.
/// </summary>
public static class QuestionBankGenerator
{
    public const int VarsayilanTohum = 2026;
    public const int KonuBasinaSoru = 25;
    public const string Surum = "1.0";

    /// <summary>
    /// Sinav agirligi (W_exam) ve ideal tekrar araligi. Agirliklar simdilik modelin
    /// varsayilan degeridir (1,5); konu bazinda danismanla belirlenecektir.
    /// </summary>
    public const double VarsayilanSinavAgirligi = 1.5;
    public const double VarsayilanTekrarAraligi = 7.0;

    public static readonly Subject[] Dersler =
    {
        new(1, "TYT", "TYT Matematik"),
        new(2, "AYT", "AYT Matematik"),
        new(3, "TYT", "TYT Fizik"),
    };

    public static readonly KonuTanimi[] Konular =
    {
        new(1, 1, "MAT-USLU", "Üslü Sayılar",
            new Sablon[] { Matematik.Uslu1, Matematik.Uslu2, Matematik.Uslu3, Matematik.Uslu4 }),
        new(2, 1, "MAT-EBOB", "EBOB ve EKOK",
            new Sablon[] { Matematik.Ebob1, Matematik.Ebob2, Matematik.Ebob3, Matematik.Ebob4 }),
        new(3, 1, "MAT-DENK", "Birinci Dereceden Denklemler",
            new Sablon[] { Matematik.Denk1, Matematik.Denk2, Matematik.Denk3, Matematik.Denk4 }),
        new(4, 1, "MAT-YUZDE", "Yüzde ve Kâr-Zarar Problemleri",
            new Sablon[] { Matematik.Yuzde1, Matematik.Yuzde2, Matematik.Yuzde3, Matematik.Yuzde4 }),
        new(5, 1, "MAT-OLAS", "Permütasyon, Kombinasyon ve Olasılık",
            new Sablon[] { Matematik.Olas1, Matematik.Olas2, Matematik.Olas3, Matematik.Olas4, Matematik.Olas5 }),
        new(6, 2, "MAT-LOG", "Logaritma",
            new Sablon[] { Matematik.Log1, Matematik.Log2, Matematik.Log3, Matematik.Log4 }),
        new(7, 2, "MAT-TUREV", "Türev",
            new Sablon[] { Matematik.Turev1, Matematik.Turev2, Matematik.Turev3, Matematik.Turev4, Matematik.Turev5 }),
        new(8, 2, "MAT-INT", "İntegral",
            new Sablon[] { Matematik.Int1, Matematik.Int2, Matematik.Int3, Matematik.Int4 }),
        new(9, 3, "FIZ-HAREKET", "Doğrusal Hareket",
            new Sablon[] { Fizik.Hareket1, Fizik.Hareket2, Fizik.Hareket3, Fizik.Hareket4, Fizik.Hareket5 }),
        new(10, 3, "FIZ-NEWTON", "Newton'un Hareket Yasaları",
            new Sablon[] { Fizik.Newton1, Fizik.Newton2, Fizik.Newton3, Fizik.Newton4 }),
        new(11, 3, "FIZ-ENERJI", "İş, Güç ve Enerji",
            new Sablon[] { Fizik.Enerji1, Fizik.Enerji2, Fizik.Enerji3, Fizik.Enerji4, Fizik.Enerji5 }),
        new(12, 3, "FIZ-BASINC", "Basınç",
            new Sablon[] { Fizik.Basinc1, Fizik.Basinc2, Fizik.Basinc3, Fizik.Basinc4 }),
        new(13, 3, "FIZ-ELEKTRIK", "Elektrik Akımı ve Devreler",
            new Sablon[] { Fizik.Elektrik1, Fizik.Elektrik2, Fizik.Elektrik3, Fizik.Elektrik4, Fizik.Elektrik5 }),
        new(14, 3, "FIZ-ISI", "Isı ve Sıcaklık",
            new Sablon[] { Fizik.Isi1, Fizik.Isi2, Fizik.Isi3, Fizik.Isi4, Fizik.Isi5 }),
    };

    public static QuestionBankData Generate(int seed = VarsayilanTohum, int perTopic = KonuBasinaSoru)
    {
        var rng = new Random(seed);
        var topics = new List<Topic>();
        var questions = new List<Question>();
        int id = 1;
        string[] harfler = { "A", "B", "C", "D", "E" };
        var harfSayaci = new int[5];

        foreach (var k in Konular)
        {
            topics.Add(new Topic(k.Id, k.DersId, k.Kod, k.Ad, VarsayilanSinavAgirligi, VarsayilanTekrarAraligi));

            var metinler = new HashSet<string>();
            int uretilen = 0, deneme = 0;
            while (uretilen < perTopic)
            {
                if (++deneme > perTopic * 200)
                    throw new InvalidOperationException($"{k.Kod}: {perTopic} farkli soru uretilemedi.");

                var sablon = k.Sablonlar[uretilen % k.Sablonlar.Length];
                var t = sablon(rng);
                if (!metinler.Add(t.Metin)) continue;

                var (sec, dogru) = SecenekUretici.Olustur(t, rng, harfSayaci);
                questions.Add(new Question(
                    id++, k.Id, t.Metin,
                    sec[0], sec[1], sec[2], sec[3], sec[4],
                    harfler[dogru], t.Zorluk, t.Cozum, t.SablonId, t.Parametreler));
                uretilen++;
            }
        }

        return new QuestionBankData(
            Surum, seed,
            "Sorular sablonlardan uretilmis ozgun sorulardir; dogru cevaplar kodla hesaplanir " +
            "ve tools/soru_dogrula.py ile bagimsiz olarak yeniden dogrulanir. ExamWeight degerleri " +
            "simdilik varsayilandir (1,5).",
            Dersler.ToList(), topics, questions);
    }

    public static readonly JsonSerializerOptions JsonAyar = new()
    {
        WriteIndented = true,
        NewLine = "\n",
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static string ToJson(QuestionBankData data) => JsonSerializer.Serialize(data, JsonAyar);

    public static QuestionBankData FromJson(string json)
        => JsonSerializer.Deserialize<QuestionBankData>(json, JsonAyar)
           ?? throw new InvalidDataException("Soru havuzu JSON'u okunamadi.");
}
