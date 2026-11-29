using static QuestionBank.Yazim;

namespace QuestionBank.Sablonlar;

/// <summary>
/// TYT ve AYT Matematik soru sablonlari. Her sablon cevabi kesin olarak hesaplar ve
/// tipik ogrenci hatalarindan celdirici onerir. Parametre adlari tools/soru_dogrula.py
/// ile aynidir; degistirilirse betik de guncellenmelidir.
/// </summary>
public static class Matematik
{
    private static int R(Random r, int min, int max) => r.Next(min, max + 1);
    private static T Sec<T>(Random r, params T[] x) => x[r.Next(x.Length)];
    private static long Us(long b, int n) { long s = 1; for (int i = 0; i < n; i++) s *= b; return s; }
    private static long Ebob(long a, long b) { while (b != 0) (a, b) = (b, a % b); return Math.Abs(a); }
    private static long Ekok(long a, long b) => a / Ebob(a, b) * b;
    private static long Fakt(int n) { long s = 1; for (int i = 2; i <= n; i++) s *= i; return s; }
    private static long Komb(int n, int k) => Fakt(n) / (Fakt(k) * Fakt(n - k));
    private static long Perm(int n, int k) => Fakt(n) / Fakt(n - k);

    // ================= TYT: Uslu Sayilar =================

    public static SoruTaslagi Uslu1(Random r)
    {
        int t = Sec(r, 2, 3, 5), a = R(r, 3, 9), b = R(r, 2, 8), c = R(r, 2, 9);
        if (a + b - c < 1) c = a + b - R(r, 1, 4);
        long cev = a + b - c;
        return new()
        {
            SablonId = "MAT-USLU-1", Zorluk = 1,
            Metin = $"{t}{Ust(a)} · {t}{Ust(b)} / {t}{Ust(c)} ifadesi {t} sayısının kaçıncı kuvvetidir?",
            Dogru = cev,
            Tuzaklar = new Kesir[] { (long)a * b - c, a + b + c, a + b, a - b + c },
            Cozum = $"Tabanlar aynı olduğundan çarpımda üsler toplanır, bölümde çıkarılır: {a} + {b} {Eksi} {c} = {cev}.",
            Parametreler = P(("t", t), ("a", a), ("b", b), ("c", c)),
        };
    }

    public static SoruTaslagi Uslu2(Random r)
    {
        int t = Sec(r, 2, 3, 5);
        int qMax = t == 2 ? 9 : t == 3 ? 6 : 4;
        int q = R(r, 2, qMax);
        int p = R(r, 1, q - 1);
        long sag = Us(t, q);
        return new()
        {
            SablonId = "MAT-USLU-2", Zorluk = 2,
            Metin = $"{t}{Ust("x+" + p)} = {sag} olduğuna göre x kaçtır?",
            Dogru = q - p,
            Tuzaklar = new Kesir[] { q + p, q, sag / t - p },
            Cozum = $"{sag} = {t}{Ust(q)} olduğundan x + {p} = {q}, buradan x = {q - p}.",
            Parametreler = P(("t", t), ("p", p), ("q", q)),
        };
    }

    public static SoruTaslagi Uslu3(Random r)
    {
        int t = Sec(r, 2, 3, 5, 7), m = R(r, 2, 5), n = R(r, 2, 4), k = R(r, 1, 6);
        long cev = (long)m * n + k;
        return new()
        {
            SablonId = "MAT-USLU-3", Zorluk = 2,
            Metin = $"({t}{Ust(m)}){Ust(n)} · {t}{Ust(k)} ifadesi {t} sayısının kaçıncı kuvvetidir?",
            Dogru = cev,
            Tuzaklar = new Kesir[] { m + n + k, Us(m, n) + k, (long)m * (n + k), (long)m * n * k },
            Cozum = $"Üssün üssünde üsler çarpılır: ({t}{Ust(m)}){Ust(n)} = {t}{Ust(m * n)}. Çarpımda üsler toplanır: {m * n} + {k} = {cev}.",
            Parametreler = P(("t", t), ("m", m), ("n", n), ("k", k)),
        };
    }

    public static SoruTaslagi Uslu4(Random r)
    {
        int adet = Sec(r, 2, 4, 8);
        int lg = adet == 2 ? 1 : adet == 4 ? 2 : 3;
        int q = R(r, lg + 2, 11);
        long sag = Us(2, q);
        string toplam = string.Join(" + ", Enumerable.Repeat("2ˣ", adet));
        return new()
        {
            SablonId = "MAT-USLU-4", Zorluk = 3,
            Metin = $"{toplam} = {sag} olduğuna göre x kaçtır?",
            Dogru = q - lg,
            Tuzaklar = new Kesir[] { q, q - adet, q + lg, q - lg + adet },
            Cozum = $"Sol taraf {adet} · 2ˣ = 2{Ust(lg)} · 2ˣ = 2{Ust("x+" + lg)}. {sag} = 2{Ust(q)} olduğundan x + {lg} = {q}, x = {q - lg}.",
            Parametreler = P(("adet", adet), ("q", q)),
        };
    }

    // ================= TYT: EBOB ve EKOK =================

    private static (int g, int m, int n) EbobParam(Random r)
    {
        while (true)
        {
            int g = R(r, 2, 12), m = R(r, 2, 9), n = R(r, 2, 9);
            if (m == n || Ebob(m, n) != 1 || g * m > 150 || g * n > 150) continue;
            return (g, m, n);
        }
    }

    public static SoruTaslagi Ebob1(Random r)
    {
        var (g, m, n) = EbobParam(r);
        int a = g * m, b = g * n;
        return new()
        {
            SablonId = "MAT-EBOB-1", Zorluk = 1,
            Metin = $"{a} ile {b} sayılarının en büyük ortak böleni (EBOB) kaçtır?",
            Dogru = g,
            Tuzaklar = new Kesir[] { (long)g * m * n, 2L * g, (long)m * n, Math.Abs(a - b) },
            Cozum = $"{a} = {g} · {m} ve {b} = {g} · {n}. {m} ile {n} aralarında asal olduğundan EBOB = {g}.",
            Parametreler = P(("a", a), ("b", b)),
        };
    }

    public static SoruTaslagi Ebob2(Random r)
    {
        var (g, m, n) = EbobParam(r);
        int a = g * m, b = g * n;
        long ekok = (long)g * m * n;
        return new()
        {
            SablonId = "MAT-EBOB-2", Zorluk = 1,
            Metin = $"{a} ile {b} sayılarının en küçük ortak katı (EKOK) kaçtır?",
            Dogru = ekok,
            Tuzaklar = new Kesir[] { (long)a * b, g, ekok / 2, (long)a + b },
            Cozum = $"EBOB({a}, {b}) = {g} ve EKOK = {a} · {b} / {g} = {ekok}.",
            Parametreler = P(("a", a), ("b", b)),
        };
    }

    public static SoruTaslagi Ebob3(Random r)
    {
        var (g, m, n) = EbobParam(r);
        int a = g * m, b = g * n;
        return new()
        {
            SablonId = "MAT-EBOB-3", Zorluk = 2,
            Metin = $"Kenar uzunlukları {a} cm ve {b} cm olan dikdörtgen biçimindeki bir karton, hiç parça artmayacak şekilde eş karelere bölünecektir. En az kaç kare elde edilir?",
            Dogru = (long)m * n,
            Tuzaklar = new Kesir[] { m + n, g, (long)a * b / g, 2L * (m + n) },
            Cozum = $"Karenin kenarı en büyük olmalı: EBOB({a}, {b}) = {g} cm. Kare sayısı ({a} / {g}) · ({b} / {g}) = {m} · {n} = {m * n}.",
            Parametreler = P(("a", a), ("b", b)),
        };
    }

    public static SoruTaslagi Ebob4(Random r)
    {
        while (true)
        {
            int a = R(r, 3, 12), b = R(r, 3, 12);
            if (a == b) continue;
            long l = Ekok(a, b);
            if (l > 90) continue;
            int kalan = R(r, 1, Math.Min(a, b) - 1);
            long cev = l * ((100 - kalan + l - 1) / l) + kalan;
            if (cev > 999) continue;
            return new()
            {
                SablonId = "MAT-EBOB-4", Zorluk = 3,
                Metin = $"{a} ile de {b} ile de bölündüğünde {kalan} kalanını veren en küçük üç basamaklı doğal sayı kaçtır?",
                Dogru = cev,
                Tuzaklar = new Kesir[] { cev + l, cev - kalan, l + kalan, cev + kalan },
                Cozum = $"Sayı, EKOK({a}, {b}) = {l} sayısının bir katının {kalan} fazlasıdır. {l}k + {kalan} ≥ 100 koşulunu sağlayan en küçük değer {cev}.",
                Parametreler = P(("a", a), ("b", b), ("kalan", kalan)),
            };
        }
    }

    // ================= TYT: Birinci Dereceden Denklemler =================

    public static SoruTaslagi Denk1(Random r)
    {
        int a = R(r, 2, 9), x = R(r, 1, 15), b = R(r, 1, 20);
        long c = (long)a * x + b;
        return new()
        {
            SablonId = "MAT-DENK-1", Zorluk = 1,
            Metin = $"{a}x + {b} = {c} olduğuna göre x kaçtır?",
            Dogru = x,
            Tuzaklar = new Kesir[] { new Kesir(c + b, a), new Kesir(c, a), c - b, x + b },
            Cozum = $"{a}x = {c} {Eksi} {b} = {c - b}, buradan x = {x}.",
            Parametreler = P(("a", a), ("b", b), ("c", c)),
        };
    }

    public static SoruTaslagi Denk2(Random r)
    {
        while (true)
        {
            int a = R(r, 2, 6), b = R(r, 1, 5), k = R(r, 1, 10), d = R(r, 1, 5), x = R(r, 1, 12);
            if (d == a) continue;
            long e = (long)a * (x - b) + k - (long)d * x;
            if (e == 0) continue;
            string sag = e > 0 ? $"{d}x + {e}" : $"{d}x {Eksi} {-e}";
            if (d == 1) sag = sag.Substring(1);
            return new()
            {
                SablonId = "MAT-DENK-2", Zorluk = 2,
                Metin = $"{a}(x {Eksi} {b}) + {k} = {sag} denklemini sağlayan x değeri kaçtır?",
                Dogru = x,
                Tuzaklar = new Kesir[]
                {
                    new Kesir(e + b - k, a - d),            // parantez acilirken b ile carpilmamis
                    new Kesir(e + (long)a * b + k, a - d),  // k'nin isareti hatali
                    x + 1, x + 2,
                },
                Cozum = $"Parantez açılır: {a}x {Eksi} {a * b} + {k} = {sag}. x'li terimler bir tarafa: {a - d}x = {e + a * b - k}, x = {x}.",
                Parametreler = P(("a", a), ("b", b), ("k", k), ("d", d), ("e", e)),
                NegatifOlabilir = true,
            };
        }
    }

    public static SoruTaslagi Denk3(Random r)
    {
        while (true)
        {
            int a = R(r, 2, 6), b = R(r, 2, 6);
            if (a == b) continue;
            long l = Ekok(a, b);
            long x = l * R(r, 1, 4);
            long c = x / a + x / b;
            return new()
            {
                SablonId = "MAT-DENK-3", Zorluk = 2,
                Metin = $"x/{a} + x/{b} = {c} olduğuna göre x kaçtır?",
                Dogru = x,
                Tuzaklar = new Kesir[] { c * (a + b), new Kesir(c * (a + b), 2), c * l, new Kesir(c, a + b) * l },
                Cozum = $"Paydalar EKOK({a}, {b}) = {l} ile eşitlenir: x · ({l / a} + {l / b}) / {l} = {c}, buradan x = {x}.",
                Parametreler = P(("a", a), ("b", b), ("c", c)),
            };
        }
    }

    public static SoruTaslagi Denk4(Random r)
    {
        int y = R(r, 3, 15), k = R(r, 2, 4), n = R(r, 2, 10);
        long tt = (long)(k + 1) * y + 2L * n;
        return new()
        {
            SablonId = "MAT-DENK-4", Zorluk = 3,
            Metin = $"Ali'nin yaşı, kardeşinin yaşının {k} katıdır. {n} yıl sonra ikisinin yaşları toplamı {tt} olacaktır. Ali'nin bugünkü yaşı kaçtır?",
            Dogru = (long)k * y,
            Tuzaklar = new Kesir[] { y, (long)k * y + n, new Kesir((tt - n) * k, k + 1), new Kesir(tt * k, k + 1) },
            Cozum = $"Kardeşin yaşı y olsun. {n} yıl sonra toplam ({k}y + {n}) + (y + {n}) = {tt}, {k + 1}y = {tt - 2 * n}, y = {y}. Ali {k} · {y} = {k * y} yaşındadır.",
            Parametreler = P(("k", k), ("n", n), ("toplam", tt)),
        };
    }

    // ================= TYT: Yuzde ve Kar-Zarar =================

    public static SoruTaslagi Yuzde1(Random r)
    {
        int a = 20 * R(r, 2, 40), p = Sec(r, 5, 10, 15, 20, 25, 30, 35, 40, 45, 60, 75);
        long cev = (long)a * p / 100;
        return new()
        {
            SablonId = "MAT-YUZDE-1", Zorluk = 1,
            Metin = $"{a} sayısının %{p} kadarı kaçtır?",
            Dogru = cev,
            Tuzaklar = new Kesir[] { a - cev, a + cev, (long)a * p / 10, cev + p },
            Cozum = $"{a} · {p} / 100 = {cev}.",
            Parametreler = P(("a", a), ("p", p)),
        };
    }

    public static SoruTaslagi Yuzde2(Random r)
    {
        int m = 20 * R(r, 5, 100), p = 5 * R(r, 1, 12);
        long kar = (long)m * p / 100, s = m + kar;
        return new()
        {
            SablonId = "MAT-YUZDE-2", Zorluk = 2,
            Metin = $"Maliyeti {m} TL olan bir ürün %{p} kârla satılıyor. Ürünün satış fiyatı kaç TL'dir?",
            Dogru = s,
            Tuzaklar = new Kesir[] { kar, m - kar, m + p, s + kar },
            Cozum = $"Kâr {m} · {p} / 100 = {kar} TL, satış fiyatı {m} + {kar} = {s} TL.",
            Parametreler = P(("m", m), ("p", p)),
        };
    }

    public static SoruTaslagi Yuzde3(Random r)
    {
        int p = 10 * R(r, 1, 5), q = 10 * R(r, 1, 5);
        long cev = (long)(100 + p) * (100 - q) / 100;
        return new()
        {
            SablonId = "MAT-YUZDE-3", Zorluk = 2,
            Metin = $"Bir ürünün fiyatına önce %{p} zam, ardından yeni fiyat üzerinden %{q} indirim yapılıyor. Ürünün son fiyatı, ilk fiyatının yüzde kaçıdır?",
            Dogru = cev,
            Tuzaklar = new Kesir[] { 100 + p - q, 100, (long)(100 - p) * (100 + q) / 100, 100 - q },
            Cozum = $"İlk fiyat 100 olsun. Zamla {100 + p}, indirimle {100 + p} · {100 - q} / 100 = {cev}. Son fiyat / ilk fiyat = {cev} / 100, yani yüzde {cev}.",
            Parametreler = P(("p", p), ("q", q)),
        };
    }

    public static SoruTaslagi Yuzde4(Random r)
    {
        int m = 20 * R(r, 5, 100), p = 5 * R(r, 2, 10);
        long s = (long)m * (100 + p) / 100;
        return new()
        {
            SablonId = "MAT-YUZDE-4", Zorluk = 3,
            Metin = $"Bir ürün %{p} kârla {s} TL'ye satılmıştır. Bu ürünün maliyeti kaç TL'dir?",
            Dogru = m,
            Bicim = Bicim.Ondalik,
            Tuzaklar = new Kesir[] { new Kesir(s * (100 - p), 100), s - p, new Kesir(s * p, 100), m - new Kesir(s * p, 100) / 2 },
            Cozum = $"Maliyet M ise M · {100 + p} / 100 = {s}. Buradan M = {s} · 100 / {100 + p} = {m} TL. (Satış fiyatından %{p} düşmek yanlıştır, kâr maliyet üzerinden hesaplanır.)",
            Parametreler = P(("s", s), ("p", p)),
        };
    }

    // ================= TYT: Permutasyon, Kombinasyon, Olasilik =================

    public static SoruTaslagi Olas1(Random r)
    {
        int n = R(r, 5, 10), k = R(r, 2, Math.Min(4, n - 2));
        return new()
        {
            SablonId = "MAT-OLAS-1", Zorluk = 1,
            Metin = $"{n} kişilik bir gruptan {k} kişilik bir ekip kaç farklı şekilde seçilebilir?",
            Dogru = Komb(n, k),
            Tuzaklar = new Kesir[] { Perm(n, k), (long)n * k, Komb(n, k - 1), Komb(n, k + 1) },
            Cozum = $"Seçimde sıra önemli değildir: C({n}, {k}) = {n}! / ({k}! · {n - k}!) = {Komb(n, k)}.",
            Parametreler = P(("n", n), ("k", k)),
        };
    }

    public static SoruTaslagi Olas2(Random r)
    {
        int n = R(r, 4, 8), g = R(r, 2, 3);
        if (g == 3 && n < 5) n = 5;
        long cev = Fakt(g) * Fakt(n - g + 1);
        string kac = g == 2 ? "iki" : "üç";
        return new()
        {
            SablonId = "MAT-OLAS-2", Zorluk = 2,
            Metin = $"{n} farklı kitap, belirli {kac} kitap yan yana olmak koşuluyla bir rafa kaç farklı şekilde dizilebilir?",
            Dogru = cev,
            Tuzaklar = new Kesir[] { Fakt(n), Fakt(n - g + 1), Fakt(g) * Fakt(n - g), Fakt(n) - cev },
            Cozum = $"Yan yana olacak {kac} kitap tek kitap gibi düşünülür: {n - g + 1} nesne {n - g + 1}! şekilde dizilir, bu kitaplar kendi aralarında {g}! şekilde yer değiştirir. {g}! · {n - g + 1}! = {cev}.",
            Parametreler = P(("n", n), ("g", g)),
        };
    }

    public static SoruTaslagi Olas3(Random r)
    {
        int a = R(r, 1, 9), b = R(r, 1, 9);
        return new()
        {
            SablonId = "MAT-OLAS-3", Zorluk = 1,
            Metin = $"Bir torbada {a} kırmızı ve {b} mavi bilye vardır. Torbadan rastgele çekilen bir bilyenin kırmızı olma olasılığı kaçtır?",
            Dogru = new Kesir(a, a + b),
            Tuzaklar = new Kesir[] { new Kesir(b, a + b), new Kesir(a, b), new Kesir(1, a + b), new Kesir(a, a + b + 1) },
            UstSinir = 1,
            Cozum = $"Kırmızı bilye sayısı / toplam bilye sayısı = {a} / {a + b} = {new Kesir(a, a + b)}.",
            Parametreler = P(("a", a), ("b", b)),
        };
    }

    public static SoruTaslagi Olas4(Random r)
    {
        int a = R(r, 2, 8), b = R(r, 1, 8);
        int t = a + b;
        var cev = new Kesir((long)a * (a - 1), (long)t * (t - 1));
        return new()
        {
            SablonId = "MAT-OLAS-4", Zorluk = 3,
            Metin = $"Bir torbada {a} kırmızı ve {b} mavi bilye vardır. Torbadan geri konulmadan art arda iki bilye çekiliyor. İki bilyenin de kırmızı olma olasılığı kaçtır?",
            Dogru = cev,
            Tuzaklar = new Kesir[] { new Kesir((long)a * a, (long)t * t), new Kesir((long)a * (a - 1), (long)t * t), new Kesir(a, t), new Kesir(a - 1, t - 1) },
            UstSinir = 1,
            Cozum = $"İlk çekişte {a}/{t}, ikinci çekişte (bilye geri konmadığı için) {a - 1}/{t - 1}. Olasılık {a}/{t} · {a - 1}/{t - 1} = {cev}.",
            Parametreler = P(("a", a), ("b", b)),
        };
    }

    public static SoruTaslagi Olas5(Random r)
    {
        int s = R(r, 3, 11);
        int adet = 6 - Math.Abs(s - 7);
        var cev = new Kesir(adet, 36);
        return new()
        {
            SablonId = "MAT-OLAS-5", Zorluk = 2,
            Metin = $"İki zar birlikte atılıyor. Üst yüzlere gelen sayıların toplamının {s} olma olasılığı kaçtır?",
            Dogru = cev,
            Tuzaklar = new Kesir[] { new Kesir(1, 11), new Kesir(adet, 12), new Kesir(adet + 1, 36), new Kesir(1, 6) },
            UstSinir = 1,
            Cozum = $"Toplam 36 eşit olasılıklı sonuç vardır. Toplamı {s} olan sıralı ikililer {adet} tanedir. Olasılık {adet}/36 = {cev}.",
            Parametreler = P(("s", s)),
        };
    }

    // ================= AYT: Logaritma =================

    public static SoruTaslagi Log1(Random r)
    {
        int b = R(r, 2, 7);
        int kMax = b switch { 2 => 10, 3 => 7, 4 => 5, 5 => 4, _ => 4 };
        int k = R(r, 2, kMax);
        long x = Us(b, k);
        return new()
        {
            SablonId = "MAT-LOG-1", Zorluk = 1,
            Metin = $"log{Alt(b)} {x} ifadesinin değeri kaçtır?",
            Dogru = k,
            Tuzaklar = new Kesir[] { k + 1, k - 1, (long)b * k, new Kesir(x, b) },
            Cozum = $"{x} = {b}{Ust(k)} olduğundan log{Alt(b)} {x} = {k}.",
            Parametreler = P(("b", b), ("k", k)),
        };
    }

    public static SoruTaslagi Log2(Random r)
    {
        while (true)
        {
            int b = Sec(r, 6, 10, 12, 15, 20);
            int k = R(r, 2, 3);
            long tum = Us(b, k);
            var bolenler = Enumerable.Range(2, (int)Math.Min(tum, 5000) - 2)
                .Where(d => tum % d == 0 && d * (long)d < tum && !KuvvetMi(d, b)).ToList();
            if (bolenler.Count == 0) continue;
            long x = bolenler[r.Next(bolenler.Count)], y = tum / x;
            if (KuvvetMi(y, b)) continue;
            return new()
            {
                SablonId = "MAT-LOG-2", Zorluk = 2,
                Metin = $"log{Alt(b)} {x} + log{Alt(b)} {y} ifadesinin değeri kaçtır?",
                Dogru = k,
                Tuzaklar = new Kesir[] { k + 1, k - 1, 2 * k, k + 2 },
                Cozum = $"Toplam, çarpımın logaritmasıdır: log{Alt(b)} ({x} · {y}) = log{Alt(b)} {tum} = log{Alt(b)} {b}{Ust(k)} = {k}.",
                Parametreler = P(("b", b), ("x", x), ("y", y)),
            };
        }
    }

    private static bool KuvvetMi(long x, long b)
    {
        while (x > 1 && x % b == 0) x /= b;
        return x == 1;
    }

    public static SoruTaslagi Log3(Random r)
    {
        int b = R(r, 2, 6), k = R(r, 2, b <= 3 ? 6 : 4);
        long cev = Us(b, k);
        return new()
        {
            SablonId = "MAT-LOG-3", Zorluk = 1,
            Metin = $"log{Alt(b)} x = {k} olduğuna göre x kaçtır?",
            Dogru = cev,
            Tuzaklar = new Kesir[] { (long)b * k, Us(k, b), Us(b, k - 1), Us(b, k + 1) },
            Cozum = $"Logaritmanın tanımından x = {b}{Ust(k)} = {cev}.",
            Parametreler = P(("b", b), ("k", k)),
        };
    }

    public static SoruTaslagi Log4(Random r)
    {
        while (true)
        {
            int p = Sec(r, 2, 3, 5), q = Sec(r, 2, 3, 5);
            if (p == q) continue;
            int m = R(r, 2, 4), n = R(r, 2, 4);
            long qm = Us(q, m), pn = Us(p, n);
            if (qm > 625 || pn > 625) continue;
            return new()
            {
                SablonId = "MAT-LOG-4", Zorluk = 3,
                Metin = $"log{Alt(p)} {qm} · log{Alt(q)} {pn} çarpımının değeri kaçtır?",
                Dogru = (long)m * n,
                Tuzaklar = new Kesir[] { m + n, new Kesir(m, n), (long)m * n * p, (long)m * n + 1 },
                Cozum = $"log{Alt(p)} {qm} = {m} · log{Alt(p)} {q} ve log{Alt(q)} {pn} = {n} · log{Alt(q)} {p}. log{Alt(p)} {q} · log{Alt(q)} {p} = 1 olduğundan sonuç {m} · {n} = {m * n}.",
                Parametreler = P(("p", p), ("q", q), ("m", m), ("n", n)),
            };
        }
    }

    // ================= AYT: Turev =================

    public static SoruTaslagi Turev1(Random r)
    {
        int a = R(r, 2, 9), n = R(r, 2, 5), x0 = R(r, 1, 3);
        if (n == 5 && x0 == 3) x0 = 2;
        long cev = (long)a * n * Us(x0, n - 1);
        return new()
        {
            SablonId = "MAT-TUREV-1", Zorluk = 1,
            Metin = $"f(x) = {a}x{Ust(n)} olduğuna göre f′({x0}) kaçtır?",
            Dogru = cev,
            Tuzaklar = new Kesir[] { a * Us(x0, n), (long)a * n * Us(x0, n), (long)a * (n - 1) * Us(x0, n - 1), (long)a * n },
            Cozum = $"f′(x) = {a * n}x{(n - 1 > 1 ? Ust(n - 1) : "")}. f′({x0}) = {a * n} · {x0}{(n - 1 > 1 ? Ust(n - 1) : "")} = {cev}.",
            Parametreler = P(("a", a), ("n", n), ("x0", x0)),
        };
    }

    public static SoruTaslagi Turev2(Random r)
    {
        int a = R(r, 1, 4), b = R(r, -5, 5), c = R(r, -6, 6), d = R(r, -9, 9), x0 = R(r, -2, 3);
        long cev = 3L * a * x0 * x0 + 2L * b * x0 + c;
        long f = (long)a * x0 * x0 * x0 + (long)b * x0 * x0 + (long)c * x0 + d;
        return new()
        {
            SablonId = "MAT-TUREV-2", Zorluk = 2,
            Metin = $"f(x) = {Polinom(a, b, c, d)} olduğuna göre f′({Sayi(x0)}) kaçtır?",
            Dogru = cev,
            NegatifOlabilir = true,
            Tuzaklar = new Kesir[] { f, 3L * a * x0 * x0 + (long)b * x0 + c, 3L * a * x0 * x0 + 2L * b * x0, cev + d },
            Cozum = $"f′(x) = {Polinom(3 * a, 2 * b, c)}. x = {Sayi(x0)} yazılırsa f′({Sayi(x0)}) = {Sayi(cev)}.",
            Parametreler = P(("a", a), ("b", b), ("c", c), ("d", d), ("x0", x0)),
        };
    }

    public static SoruTaslagi Turev3(Random r)
    {
        int a = Sec(r, -3, -2, -1, 1, 2, 3, 4), b = R(r, -6, 6), c = R(r, -8, 8), x0 = R(r, -3, 3);
        long cev = 2L * a * x0 + b;
        return new()
        {
            SablonId = "MAT-TUREV-3", Zorluk = 2,
            Metin = $"y = {Polinom(a, b, c)} eğrisine x = {Sayi(x0)} apsisli noktasından çizilen teğetin eğimi kaçtır?",
            Dogru = cev,
            NegatifOlabilir = true,
            Tuzaklar = new Kesir[] { (long)a * x0 * x0 + (long)b * x0 + c, (long)a * x0 + b, 2L * a * x0, cev + c },
            Cozum = $"Teğetin eğimi türevin o noktadaki değeridir: y′ = {Polinom(2 * a, b)}, x = {Sayi(x0)} için {Sayi(cev)}.",
            Parametreler = P(("a", a), ("b", b), ("c", c), ("x0", x0)),
        };
    }

    public static SoruTaslagi Turev4(Random r)
    {
        while (true)
        {
            int a = R(r, 1, 4), b = R(r, -5, 5), c = R(r, 1, 4), d = R(r, -5, 5), x0 = R(r, 0, 3);
            if (b == 0 || d == 0) continue;
            long cev = (long)a * (c * x0 + d) + (long)c * (a * x0 + b);
            long f = (long)(a * x0 + b) * (c * x0 + d);
            return new()
            {
                SablonId = "MAT-TUREV-4", Zorluk = 3,
                Metin = $"f(x) = ({Dogrusal(a, b)})({Dogrusal(c, d)}) olduğuna göre f′({x0}) kaçtır?",
                Dogru = cev,
                NegatifOlabilir = true,
                Tuzaklar = new Kesir[] { (long)a * c, f, 2L * a * c * x0, (long)a * (c * x0 + d) },
                Cozum = $"Çarpım kuralı: f′(x) = {(a == 1 ? "" : a.ToString())}({Dogrusal(c, d)}) + {(c == 1 ? "" : c.ToString())}({Dogrusal(a, b)}). x = {x0} için {Sayi(cev)}.",
                Parametreler = P(("a", a), ("b", b), ("c", c), ("d", d), ("x0", x0)),
            };
        }
    }

    public static SoruTaslagi Turev5(Random r)
    {
        while (true)
        {
            int b = 2 * R(r, -5, 5), c = R(r, -10, 15);
            if (b == 0) continue;
            long cev = c - (long)b * b / 4;
            return new()
            {
                SablonId = "MAT-TUREV-5", Zorluk = 3,
                Metin = $"f(x) = {Polinom(1, b, c)} fonksiyonunun alabileceği en küçük değer kaçtır?",
                Dogru = cev,
                NegatifOlabilir = true,
                Tuzaklar = new Kesir[] { c, -b / 2, c + (long)b * b / 4, cev - b / 2 },
                Cozum = $"f′(x) = 2x {(b > 0 ? "+" : Eksi)} {Math.Abs(b)} = 0 ise x = {Sayi(-b / 2)}. En küçük değer f({Sayi(-b / 2)}) = {Sayi(cev)}.",
                Parametreler = P(("b", b), ("c", c)),
            };
        }
    }

    // ================= AYT: Integral =================

    public static SoruTaslagi Int1(Random r)
    {
        while (true)
        {
            int a = R(r, 1, 8), k = R(r, 1, 6);
            if (a * k * k % 2 != 0) continue;
            long cev = (long)a * k * k / 2;
            string f = a == 1 ? "x" : $"{a}x";
            return new()
            {
                SablonId = "MAT-INT-1", Zorluk = 1,
                Metin = $"∫₀{Ust(k)} {f} dx integralinin değeri kaçtır?",
                Dogru = cev,
                Tuzaklar = new Kesir[] { (long)a * k * k, (long)a * k, new Kesir((long)a * k, 2), a },
                Cozum = $"∫ {f} dx = {(a % 2 == 0 ? (a / 2 == 1 ? "" : (a / 2).ToString()) : $"({a}/2)")}x². Sınırlar yazılırsa {(a % 2 == 0 ? (a / 2).ToString() : $"({a}/2)")} · {k}² = {cev}.",
                Parametreler = P(("a", a), ("k", k)),
            };
        }
    }

    public static SoruTaslagi Int2(Random r)
    {
        int p = R(r, 0, 2), q = R(r, p + 1, 4), b = R(r, 1, 4);
        long cev = (Us(q, 3) - Us(p, 3)) + (long)b * (q * q - p * p);
        return new()
        {
            SablonId = "MAT-INT-2", Zorluk = 2,
            Metin = $"∫{Alt(p)}{Ust(q)} (3x² + {2 * b}x) dx integralinin değeri kaçtır?",
            Dogru = cev,
            Tuzaklar = new Kesir[]
            {
                Us(q, 3) - Us(p, 3),                                       // yalnizca ilk terim
                (3L * q * q + 2L * b * q) - (3L * p * p + 2L * b * p),     // ilkel yerine fonksiyonun kendisi
                3 * (Us(q, 3) - Us(p, 3)) + (long)b * (q * q - p * p),     // x^3 katsayisi hatali
                Us(q, 3) + (long)b * q * q,                                // alt sinir unutulmus
            },
            Cozum = $"İlkel fonksiyon F(x) = x³ + {b}x². F({q}) {Eksi} F({p}) = {Us(q, 3) + b * q * q} {Eksi} {Us(p, 3) + b * p * p} = {cev}.",
            Parametreler = P(("p", p), ("q", q), ("b", b)),
        };
    }

    public static SoruTaslagi Int3(Random r)
    {
        int a = Sec(r, 3, 6, 9), c = R(r, 1, 5), k = R(r, 1, 4);
        long cev = (long)a * k * k * k / 3 + (long)c * k;
        return new()
        {
            SablonId = "MAT-INT-3", Zorluk = 2,
            Metin = $"∫₀{Ust(k)} ({a}x² + {c}) dx integralinin değeri kaçtır?",
            Dogru = cev,
            Tuzaklar = new Kesir[] { (long)a * k * k * k + (long)c * k, (long)a * k * k * k / 3 + c, (long)a * k * k / 2 + (long)c * k, (long)a * k * k * k / 3 },
            Cozum = $"İlkel fonksiyon {(a == 3 ? "" : (a / 3).ToString())}x³ + {c}x. x = {k} için {(a == 3 ? "" : $"{a / 3} · ")}{k}³ + {c} · {k} = {cev}.",
            Parametreler = P(("a", a), ("c", c), ("k", k)),
        };
    }

    public static SoruTaslagi Int4(Random r)
    {
        int m = R(r, 1, 9);
        var cev = new Kesir(Us(m, 3), 6);
        string dogru = m == 1 ? "x" : $"{m}x";
        return new()
        {
            SablonId = "MAT-INT-4", Zorluk = 3,
            Metin = $"y = x² parabolü ile y = {dogru} doğrusu arasında kalan kapalı bölgenin alanı kaç birimkaredir?",
            Dogru = cev,
            Tuzaklar = new Kesir[] { new Kesir(Us(m, 3), 3), new Kesir(Us(m, 3), 2), new Kesir(Us(m, 2), 2), new Kesir(Us(m, 3), 12) },
            Cozum = $"Kesişim noktaları x = 0 ve x = {m}. Alan ∫₀{Ust(m)} ({dogru} {Eksi} x²) dx = {m}³/2 {Eksi} {m}³/3 = {m}³/6 = {cev}.",
            Parametreler = P(("m", m)),
        };
    }
}
