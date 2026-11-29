namespace QuestionBank;

/// <summary>
/// Bes secenegi olusturur. Secenekler kucukten buyuge siralanir (OSYM sayisal sorularindaki
/// gibi). Harf p icin dogru cevabin altinda p, ustunde 4 - p celdirici gerekir. Once sablonun
/// tuzaklari, eksik kalirsa dogru cevaba yakin degerler kullanilir.
/// Dogru cevabin harfi, mumkun olan konumlar arasindan havuzda o ana kadar en az kullanilan
/// harf olarak secilir (esitlikte rastgele). Kucuk cevaplarda (or. 2) alta 4 pozitif celdirici
/// konamadigi icin D ve E her soruda mumkun degildir; bu secim harflerin havuz genelinde
/// dengeli dagilmasini saglar.
/// </summary>
public static class SecenekUretici
{
    public static (string[] Secenekler, int DogruIndeks) Olustur(
        SoruTaslagi t, Random rng, int[]? harfSayaci = null)
    {
        string dogruMetin = t.Dogru.Yaz(t.Bicim);
        var kullanilan = new HashSet<string> { dogruMetin };

        bool Uygun(Kesir k)
        {
            if (!k.YazilabilirMi(t.Bicim)) return false;
            // Ondalik celdiriciler en fazla iki basamakli olsun (995,625 gibi degerler cevabi ele verir).
            if (t.Bicim == Bicim.Ondalik && !k.TamMi && 100 % k.Payda != 0) return false;
            if (!t.NegatifOlabilir && k <= 0) return false;
            if (t.UstSinir is Kesir ust && k > ust) return false;
            return !kullanilan.Contains(k.Yaz(t.Bicim));
        }

        // Sablon tuzaklari: dogru cevabin altinda ve ustunde kalanlar ayri tutulur.
        var alt = new List<Kesir>();
        var ust = new List<Kesir>();
        var gorulen = new HashSet<string>();
        foreach (var k in t.Tuzaklar)
        {
            if (!Uygun(k) || !gorulen.Add(k.Yaz(t.Bicim))) continue;
            (k < t.Dogru ? alt : ust).Add(k);
        }

        // Yakin deger adaylari (yedek): dogru +/- adim, 2 kati, yarisi.
        Kesir adim = Adim(t.Dogru);
        var altYedek = new List<Kesir>();
        var ustYedek = new List<Kesir>();
        for (int i = 1; i <= 12; i++)
        {
            altYedek.Add(t.Dogru - adim * i);
            ustYedek.Add(t.Dogru + adim * i);
        }
        ustYedek.Add(t.Dogru * 2);
        if (!t.Dogru.TamMi || (t.Dogru / 2).TamMi) altYedek.Add(t.Dogru / 2);

        // Kesirli cevaplarda payi ve paydayi kaydirilmis yakin kesirler (3/8 -> 3/7, 4/9, 2/7 ...).
        if (!t.Dogru.TamMi)
        {
            for (int i = -3; i <= 3; i++)
                for (int j = -3; j <= 3; j++)
                {
                    long pay = t.Dogru.Pay + i, payda = t.Dogru.Payda + j;
                    if ((i == 0 && j == 0) || payda <= 0) continue;
                    var k = new Kesir(pay, payda);
                    (k < t.Dogru ? altYedek : ustYedek).Add(k);
                }
            // En yakin olanlar once denensin.
            altYedek = altYedek.Where(k => k < t.Dogru).OrderByDescending(k => k.Deger).ToList();
            ustYedek = ustYedek.Where(k => k > t.Dogru).OrderBy(k => k.Deger).ToList();
        }

        // Mumkun konumlar bulunur, aralarindan en az kullanilan harf secilir.
        var adaylar = new List<(int P, string[] Metinler)>();
        for (int p = 0; p < 5; p++)
        {
            var secilenAlt = Sec(alt, altYedek, p, Uygun, t.Bicim, k => k < t.Dogru);
            if (secilenAlt is null) continue;
            var gecici = new HashSet<string>(secilenAlt.Select(k => k.Yaz(t.Bicim)));
            var secilenUst = Sec(ust, ustYedek, 4 - p,
                k => Uygun(k) && !gecici.Contains(k.Yaz(t.Bicim)), t.Bicim, k => k > t.Dogru);
            if (secilenUst is null) continue;

            var hepsi = secilenAlt.Concat(new[] { t.Dogru }).Concat(secilenUst)
                                  .OrderBy(k => k.Deger).ToList();
            var metinler = hepsi.Select(k => k.Yaz(t.Bicim)).ToArray();
            if (metinler.Distinct().Count() != 5)
                throw new InvalidOperationException($"{t.SablonId}: secenekler tekil degil.");
            adaylar.Add((Array.IndexOf(metinler, dogruMetin), metinler));
        }

        if (adaylar.Count == 0)
            throw new InvalidOperationException(
                $"{t.SablonId}: 4 celdirici uretilemedi (dogru = {dogruMetin}).");

        int enAz = adaylar.Min(a => harfSayaci?[a.P] ?? 0);
        var enIyiler = adaylar.Where(a => (harfSayaci?[a.P] ?? 0) == enAz).ToList();
        var secilen = enIyiler[rng.Next(enIyiler.Count)];
        if (harfSayaci is not null) harfSayaci[secilen.P]++;
        return (secilen.Metinler, secilen.P);
    }

    private static List<Kesir>? Sec(
        List<Kesir> tuzak, List<Kesir> yedek, int adet,
        Func<Kesir, bool> uygun, Bicim bicim, Func<Kesir, bool> tarafta)
    {
        var sonuc = new List<Kesir>();
        var metin = new HashSet<string>();
        foreach (var k in tuzak.Concat(yedek))
        {
            if (sonuc.Count == adet) break;
            if (!tarafta(k) || !uygun(k) || !metin.Add(k.Yaz(bicim))) continue;
            sonuc.Add(k);
        }
        return sonuc.Count == adet ? sonuc : null;
    }

    /// <summary>
    /// Yedek celdiriciler icin adim. Tamsayilarda degerin yaklasik sekizde biri, "yuvarlak"
    /// bir sayiya cekilerek (1, 2, 5, 10, 20, 50 ...): 36 -> 5, 300 -> 50, 1575 -> 200.
    /// Boylece secenekler dogru cevabin etrafinda ardisik sayilar olarak kumelenmez.
    /// Kesirlerde paydanin tersi (3/8 -> 1/8).
    /// </summary>
    private static Kesir Adim(Kesir d)
    {
        if (!d.TamMi) return new Kesir(1, d.Payda);
        double hedef = Math.Abs(d.Pay) / 8.0;
        if (hedef < 1.5) return 1;
        long enIyi = 1;
        for (long taban = 1; taban <= 1_000_000_000; taban *= 10)
            foreach (long c in new[] { 1, 2, 5 })
                if (Math.Abs(c * taban - hedef) < Math.Abs(enIyi - hedef)) enIyi = c * taban;
        return enIyi;
    }
}
