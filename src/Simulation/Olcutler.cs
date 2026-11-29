using System.Globalization;

namespace Simulation;

/// <summary>F seans ve politika deneylerinin ortak siralama ve ozet olcutleri.</summary>
public static class Olcutler
{
    /// <summary>t dagilimi, 29 serbestlik derecesi, %95 (30 tohum).</summary>
    public const double TKritik29 = 2.045;

    /// <summary>Skora gore buyukten kucuge sira (esitlikte konu sirasi korunur).</summary>
    public static int[] Sirala(double[] v)
        => Enumerable.Range(0, v.Length).OrderByDescending(i => v[i]).ToArray();

    /// <summary>Her konunun sirasi (0 = en ustte).</summary>
    public static int[] Pozisyon(double[] skor)
    {
        var sira = Sirala(skor);
        var poz = new int[skor.Length];
        for (int r = 0; r < sira.Length; r++) poz[sira[r]] = r;
        return poz;
    }

    public static double PAt3(double[] skor, double[] referans)
    {
        var tahmin = Sirala(skor).Take(3).ToHashSet();
        var gercek = Sirala(referans).Take(3).ToHashSet();
        return tahmin.Intersect(gercek).Count() / 3.0;
    }

    /// <summary>Esit degerlere ortalama rutbe verilir.</summary>
    public static double[] Rutbe(double[] v)
    {
        int n = v.Length;
        var idx = Enumerable.Range(0, n).OrderBy(i => v[i]).ToArray();
        var rutbe = new double[n];
        int a = 0;
        while (a < n)
        {
            int b = a;
            while (b + 1 < n && v[idx[b + 1]] == v[idx[a]]) b++;
            double ort = (a + b) / 2.0 + 1;
            for (int j = a; j <= b; j++) rutbe[idx[j]] = ort;
            a = b + 1;
        }
        return rutbe;
    }

    public static double Spearman(double[] x, double[] y)
    {
        var rx = Rutbe(x);
        var ry = Rutbe(y);
        double mx = rx.Average(), my = ry.Average();
        double sxy = 0, sxx = 0, syy = 0;
        for (int i = 0; i < rx.Length; i++)
        {
            sxy += (rx[i] - mx) * (ry[i] - my);
            sxx += (rx[i] - mx) * (rx[i] - mx);
            syy += (ry[i] - my) * (ry[i] - my);
        }
        return sxx == 0 || syy == 0 ? double.NaN : sxy / Math.Sqrt(sxx * syy);
    }

    /// <summary>NaN degerleri atlayarak ortalama.</summary>
    public static double Ort(IEnumerable<double> degerler)
    {
        var l = degerler.Where(x => !double.IsNaN(x)).ToList();
        return l.Count == 0 ? double.NaN : l.Average();
    }

    /// <summary>NaN degerleri atlayarak orneklem standart sapmasi.</summary>
    public static double Std(IEnumerable<double> degerler)
    {
        var l = degerler.Where(x => !double.IsNaN(x)).ToList();
        if (l.Count < 2) return double.NaN;
        double o = l.Average();
        return Math.Sqrt(l.Sum(x => (x - o) * (x - o)) / (l.Count - 1));
    }

    /// <summary>
    /// Eslestirilmis fark (b - a), ayni tohumlar uzerinden. %95 guven araligi t dagilimiyla.
    /// Sonuc: GA sifiri icermiyorsa "tutarli", iceriyorsa "belirsiz".
    /// </summary>
    public static (double Fark, double Alt, double Ust, string Sonuc) EslesmisFark(
        IReadOnlyList<double> a, IReadOnlyList<double> b)
    {
        var d = new List<double>();
        for (int i = 0; i < a.Count; i++)
            if (!double.IsNaN(a[i]) && !double.IsNaN(b[i])) d.Add(b[i] - a[i]);
        if (d.Count < 2) return (double.NaN, double.NaN, double.NaN, "n/a");

        double ort = d.Average();
        double sd = Math.Sqrt(d.Sum(x => (x - ort) * (x - ort)) / (d.Count - 1));
        double yari = TKritik29 * sd / Math.Sqrt(d.Count);
        string sonuc = sd == 0 && ort == 0 ? "fark yok"
                     : (ort - yari > 0 || ort + yari < 0) ? "tutarli"
                     : "belirsiz";
        return (ort, ort - yari, ort + yari, sonuc);
    }

    /// <summary>CSV icin kultur bagimsiz bicim.</summary>
    public static string F4(double v)
        => double.IsNaN(v) ? "" : v.ToString("F4", CultureInfo.InvariantCulture);
}
