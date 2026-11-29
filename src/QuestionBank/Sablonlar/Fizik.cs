using static QuestionBank.Yazim;

namespace QuestionBank.Sablonlar;

/// <summary>
/// TYT Fizik soru sablonlari. YKS'deki gibi g = 10 m/s² alinir. Sayilar cevap tamsayi
/// (ya da sonlu ondalik) cikacak sekilde secilir. Parametre adlari tools/soru_dogrula.py
/// ile aynidir.
/// </summary>
public static class Fizik
{
    private const int G = 10;
    private const string GNotu = "(g = 10 m/s²)";

    private static int R(Random r, int min, int max) => r.Next(min, max + 1);
    private static T Sec<T>(Random r, params T[] x) => x[r.Next(x.Length)];

    // ================= Dogrusal Hareket =================

    public static SoruTaslagi Hareket1(Random r)
    {
        int v = R(r, 5, 30), t = R(r, 2, 20);
        return new()
        {
            SablonId = "FIZ-HAREKET-1", Zorluk = 1,
            Bicim = Bicim.Ondalik,
            Metin = $"Sabit {v} m/s hızla hareket eden bir araç {t} saniyede kaç metre yol alır?",
            Dogru = (long)v * t,
            Tuzaklar = new Kesir[] { v + t, new Kesir((long)v * t, 2), 2L * v * t },
            Cozum = $"Sabit hızlı harekette yol = hız · zaman = {v} · {t} = {v * t} m.",
            Parametreler = P(("v", v), ("t", t)),
        };
    }

    public static SoruTaslagi Hareket2(Random r)
    {
        while (true)
        {
            int a = R(r, 1, 6), t = R(r, 2, 10);
            if (a * t * t % 2 != 0) continue;
            long cev = (long)a * t * t / 2;
            return new()
            {
                SablonId = "FIZ-HAREKET-2", Zorluk = 2,
                Bicim = Bicim.Ondalik,
                Metin = $"Durgun hâlden harekete geçen bir cisim {a} m/s² büyüklüğünde sabit ivmeyle hızlanıyor. Cisim {t} saniyede kaç metre yol alır?",
                Dogru = cev,
                Tuzaklar = new Kesir[] { (long)a * t * t, (long)a * t, new Kesir((long)a * t * t, 4) },
                Cozum = $"x = ½ · a · t² = ½ · {a} · {t}² = {cev} m.",
                Parametreler = P(("a", a), ("t", t)),
            };
        }
    }

    public static SoruTaslagi Hareket3(Random r)
    {
        int v0 = R(r, 2, 20), a = R(r, 1, 5), t = R(r, 2, 10);
        long cev = v0 + (long)a * t;
        return new()
        {
            SablonId = "FIZ-HAREKET-3", Zorluk = 2,
            Bicim = Bicim.Ondalik,
            Metin = $"{v0} m/s hızla giden bir araç {a} m/s² büyüklüğünde sabit ivmeyle hızlanıyor. {t} saniye sonra aracın hızı kaç m/s olur?",
            Dogru = cev,
            Tuzaklar = new Kesir[] { (long)a * t, v0 + a, (long)v0 * a * t, v0 + (long)a * t * t / 2 },
            Cozum = $"v = v₀ + a · t = {v0} + {a} · {t} = {cev} m/s.",
            Parametreler = P(("v0", v0), ("a", a), ("t", t)),
        };
    }

    public static SoruTaslagi Hareket4(Random r)
    {
        int t = R(r, 1, 8);
        long cev = 5L * t * t;
        return new()
        {
            SablonId = "FIZ-HAREKET-4", Zorluk = 2,
            Bicim = Bicim.Ondalik,
            Metin = $"Serbest bırakılan bir cisim {t} saniyede yere ulaşıyor. Cisim kaç metre yükseklikten bırakılmıştır? {GNotu}",
            Dogru = cev,
            Tuzaklar = new Kesir[] { 10L * t * t, 10L * t, 5L * t },
            Cozum = $"h = ½ · g · t² = ½ · 10 · {t}² = {cev} m.",
            Parametreler = P(("t", t)),
        };
    }

    public static SoruTaslagi Hareket5(Random r)
    {
        int t = R(r, 2, 8);
        long h = 5L * t * t;
        return new()
        {
            SablonId = "FIZ-HAREKET-5", Zorluk = 3,
            Bicim = Bicim.Ondalik,
            Metin = $"{h} m yükseklikten serbest bırakılan bir cisim kaç saniyede yere ulaşır? {GNotu}",
            Dogru = t,
            Tuzaklar = new Kesir[] { new Kesir(h, 10), new Kesir(h, 5), 2L * t, new Kesir(h, 20) },
            Cozum = $"h = 5t² olduğundan {h} = 5t², t² = {t * t}, t = {t} s.",
            Parametreler = P(("h", h)),
        };
    }

    // ================= Newton'un Hareket Yasalari =================

    public static SoruTaslagi Newton1(Random r)
    {
        int m = R(r, 2, 10), a = R(r, 1, 8);
        long f = (long)m * a;
        return new()
        {
            SablonId = "FIZ-NEWTON-1", Zorluk = 1,
            Bicim = Bicim.Ondalik,
            Metin = $"Sürtünmesiz yatay düzlemdeki {m} kg kütleli bir cisme yatay doğrultuda {f} N büyüklüğünde kuvvet uygulanıyor. Cismin ivmesi kaç m/s² olur?",
            Dogru = a,
            Tuzaklar = new Kesir[] { f * m, f - m, new Kesir(f, 2 * m) },
            Cozum = $"F = m · a eşitliğinden a = {f} / {m} = {a} m/s².",
            Parametreler = P(("m", m), ("f", f)),
        };
    }

    public static SoruTaslagi Newton2(Random r)
    {
        while (true)
        {
            int m = R(r, 2, 10), a = R(r, 1, 6);
            double k = Sec(r, 0.1, 0.2, 0.25, 0.5);
            double surt = k * m * G;
            if (Math.Abs(surt - Math.Round(surt)) > 1e-9) continue;
            long fs = (long)Math.Round(surt), f = (long)m * a + fs;
            return new()
            {
                SablonId = "FIZ-NEWTON-2", Zorluk = 2,
                Bicim = Bicim.Ondalik,
                Metin = $"Yatay düzlemde duran {m} kg kütleli bir cisme yatay doğrultuda {f} N büyüklüğünde kuvvet uygulanıyor. Cisim ile düzlem arasındaki sürtünme katsayısı {Ondalik(k)} olduğuna göre cismin ivmesi kaç m/s² olur? {GNotu}",
                Dogru = a,
                Tuzaklar = new Kesir[] { new Kesir(f, m), new Kesir(f + fs, m), new Kesir(fs, m), new Kesir(f - fs, 2 * m) },
                Cozum = $"Sürtünme kuvveti k · m · g = {Ondalik(k)} · {m} · 10 = {fs} N. Net kuvvet {f} {Eksi} {fs} = {f - fs} N, ivme {f - fs} / {m} = {a} m/s².",
                Parametreler = P(("m", m), ("f", f), ("k", k)),
            };
        }
    }

    public static SoruTaslagi Newton3(Random r)
    {
        int m1 = R(r, 1, 6), m2 = R(r, 1, 6), a = R(r, 1, 5);
        long f = (long)(m1 + m2) * a;
        return new()
        {
            SablonId = "FIZ-NEWTON-3", Zorluk = 3,
            Bicim = Bicim.Ondalik,
            Metin = $"Sürtünmesiz yatay düzlemde birbirine iple bağlı {m1} kg ve {m2} kg kütleli iki cisim vardır. {m1} kg kütleli cisme yatay doğrultuda {f} N büyüklüğünde kuvvet uygulanarak cisimler birlikte çekiliyor. İpteki gerilme kuvveti kaç N'dur?",
            Dogru = (long)m2 * a,
            Tuzaklar = new Kesir[] { f, (long)m1 * a, new Kesir(f, 2), f - (long)m2 * a + m2 },
            Cozum = $"Sistemin ivmesi a = {f} / ({m1} + {m2}) = {a} m/s². İp, {m2} kg kütleli cismi çeker: T = {m2} · {a} = {m2 * a} N.",
            Parametreler = P(("m1", m1), ("m2", m2), ("f", f)),
        };
    }

    public static SoruTaslagi Newton4(Random r)
    {
        int m = R(r, 2, 10), a = R(r, 1, 6), f2 = R(r, 2, 30);
        long f1 = f2 + (long)m * a;
        return new()
        {
            SablonId = "FIZ-NEWTON-4", Zorluk = 2,
            Bicim = Bicim.Ondalik,
            Metin = $"Sürtünmesiz yatay düzlemdeki {m} kg kütleli bir cisme aynı doğrultuda, zıt yönlü {f1} N ve {f2} N büyüklüğünde iki kuvvet etki ediyor. Cismin ivmesi kaç m/s² olur?",
            Dogru = a,
            Tuzaklar = new Kesir[] { new Kesir(f1 + f2, m), new Kesir(f1, m), new Kesir(f2, m), (long)a * 2 },
            Cozum = $"Zıt yönlü kuvvetlerin bileşkesi {f1} {Eksi} {f2} = {f1 - f2} N. a = {f1 - f2} / {m} = {a} m/s².",
            Parametreler = P(("m", m), ("f1", f1), ("f2", f2)),
        };
    }

    // ================= Is, Guc ve Enerji =================

    public static SoruTaslagi Enerji1(Random r)
    {
        int f = 5 * R(r, 1, 10), d = R(r, 2, 20);
        return new()
        {
            SablonId = "FIZ-ENERJI-1", Zorluk = 1,
            Bicim = Bicim.Ondalik,
            Metin = $"Bir cisme hareket doğrultusunda {f} N büyüklüğünde sabit bir kuvvet uygulanarak cisim {d} m yer değiştiriyor. Kuvvetin yaptığı iş kaç J'dür?",
            Dogru = (long)f * d,
            Tuzaklar = new Kesir[] { f + d, new Kesir((long)f * d, 2), 2L * f * d },
            Cozum = $"W = F · d = {f} · {d} = {f * d} J.",
            Parametreler = P(("f", f), ("d", d)),
        };
    }

    public static SoruTaslagi Enerji2(Random r)
    {
        while (true)
        {
            int m = R(r, 2, 10), v = R(r, 2, 12);
            if (m * v * v % 2 != 0) continue;
            long cev = (long)m * v * v / 2;
            return new()
            {
                SablonId = "FIZ-ENERJI-2", Zorluk = 1,
                Bicim = Bicim.Ondalik,
                Metin = $"{m} kg kütleli bir cisim {v} m/s hızla hareket etmektedir. Cismin kinetik enerjisi kaç J'dür?",
                Dogru = cev,
                Tuzaklar = new Kesir[] { (long)m * v * v, new Kesir((long)m * v, 2), (long)m * v },
                Cozum = $"Eₖ = ½ · m · v² = ½ · {m} · {v}² = {cev} J.",
                Parametreler = P(("m", m), ("v", v)),
            };
        }
    }

    public static SoruTaslagi Enerji3(Random r)
    {
        int v = 10 * R(r, 1, 6);
        long h = (long)v * v / 20;
        return new()
        {
            SablonId = "FIZ-ENERJI-3", Zorluk = 2,
            Bicim = Bicim.Ondalik,
            Metin = $"{h} m yükseklikten serbest bırakılan bir cismin yere çarpma hızı kaç m/s'dir? (g = 10 m/s², hava direnci önemsiz)",
            Dogru = v,
            Tuzaklar = new Kesir[] { 2L * h, 10L * h, new Kesir(v, 2), 2L * v },
            Cozum = $"Enerji korunumu: m · g · h = ½ · m · v². v² = 2 · 10 · {h} = {v * v}, v = {v} m/s.",
            Parametreler = P(("h", h)),
        };
    }

    public static SoruTaslagi Enerji4(Random r)
    {
        while (true)
        {
            int f = 10 * R(r, 1, 10), d = R(r, 2, 30), t = R(r, 2, 10);
            if ((long)f * d % t != 0) continue;
            long cev = (long)f * d / t;
            return new()
            {
                SablonId = "FIZ-ENERJI-4", Zorluk = 2,
                Bicim = Bicim.Ondalik,
                Metin = $"{f} N büyüklüğündeki sabit bir kuvvet, bir cismi {t} saniyede kuvvet doğrultusunda {d} m hareket ettiriyor. Kuvvetin ortalama gücü kaç watt'tır?",
                Dogru = cev,
                Tuzaklar = new Kesir[] { (long)f * d, (long)f * d * t, new Kesir((long)f * t, d) },
                Cozum = $"İş W = {f} · {d} = {f * d} J. Güç P = W / t = {f * d} / {t} = {cev} W.",
                Parametreler = P(("f", f), ("d", d), ("t", t)),
            };
        }
    }

    public static SoruTaslagi Enerji5(Random r)
    {
        while (true)
        {
            int m = 10 * R(r, 1, 10), h = R(r, 2, 20), t = R(r, 2, 20);
            if ((long)m * G * h % t != 0) continue;
            long cev = (long)m * G * h / t;
            return new()
            {
                SablonId = "FIZ-ENERJI-5", Zorluk = 3,
                Bicim = Bicim.Ondalik,
                Metin = $"Bir motor, {m} kg kütleli bir yükü {t} saniyede sabit hızla {h} m yükseğe çıkarıyor. Motorun gücü kaç watt'tır? {GNotu}",
                Dogru = cev,
                Tuzaklar = new Kesir[] { new Kesir((long)m * h, t), (long)m * G * h, new Kesir((long)m * G * t, h) },
                Cozum = $"Yapılan iş potansiyel enerji artışıdır: m · g · h = {m} · 10 · {h} = {m * G * h} J. Güç {m * G * h} / {t} = {cev} W.",
                Parametreler = P(("m", m), ("h", h), ("t", t)),
            };
        }
    }

    // ================= Basinc =================

    public static SoruTaslagi Basinc1(Random r)
    {
        int a = R(r, 1, 5), p = 10 * R(r, 2, 50);
        long f = (long)p * a;
        return new()
        {
            SablonId = "FIZ-BASINC-1", Zorluk = 1,
            Bicim = Bicim.Ondalik,
            Metin = $"Ağırlığı {f} N olan bir cisim, {a} m² büyüklüğündeki yüzeyi üzerine yatay zemine konuluyor. Cismin zemine yaptığı basınç kaç pascaldır?",
            Dogru = p,
            Tuzaklar = new Kesir[] { f * a, f, f + a },
            Cozum = $"P = F / A = {f} / {a} = {p} Pa.",
            Parametreler = P(("f", f), ("a", a)),
        };
    }

    public static SoruTaslagi Basinc2(Random r)
    {
        int d = Sec(r, 800, 1000, 1200), h = R(r, 1, 10);
        long cev = (long)d * G * h;
        return new()
        {
            SablonId = "FIZ-BASINC-2", Zorluk = 1,
            Bicim = Bicim.Ondalik,
            Metin = $"Özkütlesi {d} kg/m³ olan bir sıvının serbest yüzeyinden {h} m derinlikteki bir noktada sıvı basıncı kaç pascaldır? {GNotu}",
            Dogru = cev,
            Tuzaklar = new Kesir[] { (long)d * h, (long)d * G, (long)d * G * h / 10 + d },
            Cozum = $"P = d · g · h = {d} · 10 · {h} = {cev} Pa.",
            Parametreler = P(("d", d), ("h", h)),
        };
    }

    public static SoruTaslagi Basinc3(Random r)
    {
        int d = Sec(r, 800, 1000, 1200, 1500, 2000), h = R(r, 1, 5);
        long p = (long)d * G * h;
        return new()
        {
            SablonId = "FIZ-BASINC-3", Zorluk = 2,
            Bicim = Bicim.Ondalik,
            Metin = $"Bir sıvının serbest yüzeyinden {h} m derinlikteki bir noktada sıvı basıncı {p} Pa olarak ölçülüyor. Sıvının özkütlesi kaç kg/m³'tür? {GNotu}",
            Dogru = d,
            Tuzaklar = new Kesir[] { new Kesir(p, h), new Kesir(p, G), new Kesir(p * h, G) },
            Cozum = $"P = d · g · h eşitliğinden d = {p} / (10 · {h}) = {d} kg/m³.",
            Parametreler = P(("p", p), ("h", h)),
        };
    }

    public static SoruTaslagi Basinc4(Random r)
    {
        int d1 = Sec(r, 1000, 1200, 1500), d2 = Sec(r, 600, 800), h1 = R(r, 1, 4), h2 = R(r, 1, 4);
        long cev = (long)G * (d1 * h1 + d2 * h2);
        return new()
        {
            SablonId = "FIZ-BASINC-4", Zorluk = 3,
            Bicim = Bicim.Ondalik,
            Metin = $"Bir kapta birbirine karışmayan iki sıvı vardır. Üstte özkütlesi {d2} kg/m³ olan {h2} m yüksekliğinde, altta özkütlesi {d1} kg/m³ olan {h1} m yüksekliğinde sıvı bulunmaktadır. Kabın tabanındaki sıvı basıncı kaç pascaldır? {GNotu}",
            Dogru = cev,
            Tuzaklar = new Kesir[] { (long)G * d1 * (h1 + h2), (long)G * d2 * (h1 + h2), (long)G * d1 * h1, (long)G * (d1 * h2 + d2 * h1) },
            Cozum = $"Basınçlar toplanır: 10 · ({d1} · {h1} + {d2} · {h2}) = {cev} Pa.",
            Parametreler = P(("d1", d1), ("h1", h1), ("d2", d2), ("h2", h2)),
        };
    }

    // ================= Elektrik Akimi ve Devreler =================

    private static readonly (int R1, int R2, int Req)[] ParalelCiftler =
    {
        (3, 6, 2), (4, 4, 2), (6, 12, 4), (10, 15, 6), (12, 24, 8), (20, 30, 12),
        (6, 6, 3), (8, 8, 4), (12, 6, 4), (2, 2, 1), (4, 12, 3), (10, 10, 5), (5, 20, 4), (12, 4, 3),
    };

    public static SoruTaslagi Elektrik1(Random r)
    {
        int res = R(r, 2, 20), i = R(r, 1, 10);
        long v = (long)i * res;
        return new()
        {
            SablonId = "FIZ-ELEKTRIK-1", Zorluk = 1,
            Bicim = Bicim.Ondalik,
            Metin = $"{res} Ω'luk bir direncin uçları arasındaki potansiyel farkı {v} V'tur. Dirençten geçen akım kaç amperdir?",
            Dogru = i,
            Tuzaklar = new Kesir[] { v * res, new Kesir(res, v), v - res },
            Cozum = $"Ohm yasası: I = V / R = {v} / {res} = {i} A.",
            Parametreler = P(("r", res), ("v", v)),
        };
    }

    public static SoruTaslagi Elektrik2(Random r)
    {
        int r1 = R(r, 1, 10), r2 = R(r, 1, 10), r3 = R(r, 1, 10), i = R(r, 1, 5);
        int top = r1 + r2 + r3;
        long v = (long)i * top;
        return new()
        {
            SablonId = "FIZ-ELEKTRIK-2", Zorluk = 2,
            Bicim = Bicim.Ondalik,
            Metin = $"{r1} Ω, {r2} Ω ve {r3} Ω'luk üç direnç seri bağlanarak {v} V'luk bir üretecin uçlarına bağlanıyor. Üretecin iç direnci önemsiz olduğuna göre devreden geçen akım kaç amperdir?",
            Dogru = i,
            Tuzaklar = new Kesir[] { new Kesir(v, r1), new Kesir(v, r3), v * top, new Kesir(v, 3) },
            Cozum = $"Seri bağlı dirençlerin eşdeğeri {r1} + {r2} + {r3} = {top} Ω. I = {v} / {top} = {i} A.",
            Parametreler = P(("r1", r1), ("r2", r2), ("r3", r3), ("v", v)),
        };
    }

    public static SoruTaslagi Elektrik3(Random r)
    {
        var (r1, r2, req) = ParalelCiftler[r.Next(ParalelCiftler.Length)];
        return new()
        {
            SablonId = "FIZ-ELEKTRIK-3", Zorluk = 2,
            Bicim = Bicim.Ondalik,
            Metin = $"{r1} Ω ve {r2} Ω'luk iki direnç paralel bağlanıyor. Eşdeğer direnç kaç ohm'dur?",
            Dogru = req,
            Tuzaklar = new Kesir[] { r1 + r2, new Kesir(r1 + r2, 2), (long)r1 * r2 },
            Cozum = $"Paralel bağlamada 1/R = 1/{r1} + 1/{r2}, R = {r1} · {r2} / ({r1} + {r2}) = {req} Ω.",
            Parametreler = P(("r1", r1), ("r2", r2)),
        };
    }

    public static SoruTaslagi Elektrik4(Random r)
    {
        int i = R(r, 1, 5), res = R(r, 2, 10), t = R(r, 2, 10);
        long cev = (long)i * i * res * t;
        return new()
        {
            SablonId = "FIZ-ELEKTRIK-4", Zorluk = 2,
            Bicim = Bicim.Ondalik,
            Metin = $"{res} Ω'luk bir dirençten {t} saniye boyunca {i} A akım geçiyor. Dirençte harcanan elektrik enerjisi kaç J'dür?",
            Dogru = cev,
            Tuzaklar = new Kesir[] { (long)i * res * t, (long)i * i * res, (long)i * res * res * t },
            Cozum = $"E = I² · R · t = {i}² · {res} · {t} = {cev} J.",
            Parametreler = P(("i", i), ("r", res), ("t", t)),
        };
    }

    public static SoruTaslagi Elektrik5(Random r)
    {
        var (r1, r2, req) = ParalelCiftler[r.Next(ParalelCiftler.Length)];
        int i = R(r, 1, 6);
        long v = (long)req * i;
        return new()
        {
            SablonId = "FIZ-ELEKTRIK-5", Zorluk = 3,
            Bicim = Bicim.Ondalik,
            Metin = $"{r1} Ω ve {r2} Ω'luk iki direnç paralel bağlanarak {v} V'luk bir üretecin uçlarına bağlanıyor. Üretecin iç direnci önemsiz olduğuna göre ana koldan geçen akım kaç amperdir?",
            Dogru = i,
            Tuzaklar = new Kesir[] { new Kesir(v, r1 + r2), new Kesir(v, r1), new Kesir(v, r2), 2L * i },
            Cozum = $"Eşdeğer direnç {r1} · {r2} / ({r1} + {r2}) = {req} Ω. Ana kol akımı {v} / {req} = {i} A.",
            Parametreler = P(("r1", r1), ("r2", r2), ("v", v)),
        };
    }

    // ================= Isi ve Sicaklik =================

    public static SoruTaslagi Isi1(Random r)
    {
        while (true)
        {
            double c = Sec(r, 0.1, 0.2, 0.25, 0.5);
            int m = 10 * R(r, 1, 50), dt = 5 * R(r, 1, 10);
            double q = c * m * dt;
            if (Math.Abs(q - Math.Round(q)) > 1e-9) continue;
            long cev = (long)Math.Round(q);
            return new()
            {
                SablonId = "FIZ-ISI-1", Zorluk = 1,
                Bicim = Bicim.Ondalik,
                Metin = $"Öz ısısı {Ondalik(c)} cal/g·°C olan {m} g kütleli bir maddenin sıcaklığını {dt} °C artırmak için kaç kalori ısı gerekir?",
                Dogru = cev,
                Tuzaklar = new Kesir[] { (long)m * dt, cev * 2, new Kesir(cev, 2), cev + m },
                Cozum = $"Q = m · c · ΔT = {m} · {Ondalik(c)} · {dt} = {cev} cal.",
                Parametreler = P(("m", m), ("c", c), ("dt", dt)),
            };
        }
    }

    public static SoruTaslagi Isi2(Random r)
    {
        int m = 10 * R(r, 1, 50), t1 = 5 * R(r, 1, 8), t2 = t1 + 5 * R(r, 1, 10);
        long cev = (long)m * (t2 - t1);
        return new()
        {
            SablonId = "FIZ-ISI-2", Zorluk = 1,
            Bicim = Bicim.Ondalik,
            Metin = $"{m} g suyun sıcaklığını {t1} °C'den {t2} °C'ye çıkarmak için kaç kalori ısı gerekir? (Suyun öz ısısı 1 cal/g·°C)",
            Dogru = cev,
            Tuzaklar = new Kesir[] { (long)m * t2, (long)m * t1, (long)m * (t1 + t2) },
            Cozum = $"Q = m · c · ΔT = {m} · 1 · ({t2} {Eksi} {t1}) = {cev} cal.",
            Parametreler = P(("m", m), ("t1", t1), ("t2", t2)),
        };
    }

    public static SoruTaslagi Isi3(Random r)
    {
        while (true)
        {
            int m1 = 50 * R(r, 1, 8), m2 = 50 * R(r, 1, 8), t1 = 5 * R(r, 1, 8), t2 = 5 * R(r, 10, 18);
            long pay = (long)m1 * t1 + (long)m2 * t2;
            if (pay % (m1 + m2) != 0 || m1 == m2) continue;
            long cev = pay / (m1 + m2);
            return new()
            {
                SablonId = "FIZ-ISI-3", Zorluk = 2,
                Bicim = Bicim.Ondalik,
                Metin = $"{t1} °C sıcaklıktaki {m1} g su ile {t2} °C sıcaklıktaki {m2} g su karıştırılıyor. Isı alışverişi yalnızca bu sular arasında olduğuna göre karışımın denge sıcaklığı kaç °C olur?",
                Dogru = cev,
                Tuzaklar = new Kesir[] { new Kesir(t1 + t2, 2), new Kesir((long)m1 * t2 + (long)m2 * t1, m1 + m2), t2 - t1 },
                Cozum = $"Alınan ısı = verilen ısı: {m1} · (T {Eksi} {t1}) = {m2} · ({t2} {Eksi} T). T = ({m1} · {t1} + {m2} · {t2}) / ({m1} + {m2}) = {cev} °C.",
                Parametreler = P(("m1", m1), ("t1", t1), ("m2", m2), ("t2", t2)),
            };
        }
    }

    public static SoruTaslagi Isi4(Random r)
    {
        int m = 10 * R(r, 1, 20), t = 5 * R(r, 1, 8);
        long cev = 80L * m + (long)m * t;
        return new()
        {
            SablonId = "FIZ-ISI-4", Zorluk = 3,
            Bicim = Bicim.Ondalik,
            Metin = $"0 °C sıcaklıktaki {m} g buzun tamamını eritip {t} °C sıcaklığında su elde etmek için kaç kalori ısı gerekir? (Buzun erime ısısı 80 cal/g, suyun öz ısısı 1 cal/g·°C)",
            Dogru = cev,
            Tuzaklar = new Kesir[] { 80L * m, (long)m * t, 80L * m - (long)m * t, 80L * m + t },
            Cozum = $"Erime için {m} · 80 = {80 * m} cal, ısınma için {m} · 1 · {t} = {m * t} cal. Toplam {cev} cal.",
            Parametreler = P(("m", m), ("t", t)),
        };
    }

    public static SoruTaslagi Isi5(Random r)
    {
        while (true)
        {
            double c = Sec(r, 0.1, 0.2, 0.25, 0.4, 0.5);
            int m = 10 * R(r, 1, 20), dt = 5 * R(r, 1, 8);
            double q = c * m * dt;
            if (Math.Abs(q - Math.Round(q)) > 1e-9) continue;
            long qq = (long)Math.Round(q);
            var cev = new Kesir(qq, (long)m * dt);
            return new()
            {
                SablonId = "FIZ-ISI-5", Zorluk = 2,
                Bicim = Bicim.Ondalik,
                Metin = $"{m} g kütleli bir maddeye {qq} kalori ısı verildiğinde maddenin sıcaklığı {dt} °C artıyor. Maddenin öz ısısı kaç cal/g·°C'dir?",
                Dogru = cev,
                Tuzaklar = new Kesir[] { new Kesir(qq, m), new Kesir(qq, dt), new Kesir((long)m * dt, qq) },
                Cozum = $"c = Q / (m · ΔT) = {qq} / ({m} · {dt}) = {cev.Yaz(Bicim.Ondalik)} cal/g·°C.",
                Parametreler = P(("m", m), ("q", qq), ("dt", dt)),
            };
        }
    }
}
