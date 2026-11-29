using System.Text;

namespace QuestionBank;

/// <summary>Soru metinlerinde matematiksel yazim yardimcilari.</summary>
public static class Yazim
{
    private const string UstKarakterler = "⁰¹²³⁴⁵⁶⁷⁸⁹";
    private const string AltKarakterler = "₀₁₂₃₄₅₆₇₈₉";

    /// <summary>Metindeki eksi isareti (U+2212).</summary>
    public const string Eksi = "−";

    /// <summary>Ust simge: Ust("x+1") = ˣ⁺¹.</summary>
    public static string Ust(string s)
    {
        var sb = new StringBuilder();
        foreach (char c in s)
            sb.Append(c switch
            {
                >= '0' and <= '9' => UstKarakterler[c - '0'],
                '+' => '⁺',
                '-' or '−' => '⁻',
                'x' => 'ˣ',
                'n' => 'ⁿ',
                '(' => '⁽',
                ')' => '⁾',
                _ => throw new ArgumentException($"Ust simgede desteklenmeyen karakter: {c}")
            });
        return sb.ToString();
    }

    public static string Ust(long n) => Ust(n.ToString());

    /// <summary>Alt simge: Alt(2) = ₂.</summary>
    public static string Alt(long n)
    {
        var sb = new StringBuilder();
        foreach (char c in n.ToString())
            sb.Append(c == '-' ? '₋' : AltKarakterler[c - '0']);
        return sb.ToString();
    }

    /// <summary>Metin icin sayi: negatifse U+2212 eksi.</summary>
    public static string Sayi(long n) => n < 0 ? Eksi + (-n) : n.ToString();

    /// <summary>Ondalik sabit (0,25 gibi) metin icin.</summary>
    public static string Ondalik(double d)
        => d.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');

    /// <summary>
    /// Polinom: katsayilar en yuksek dereceden baslar. Polinom(2, -5, 0, 3) = 2x³ − 5x² + 3.
    /// </summary>
    public static string Polinom(params long[] katsayilar)
    {
        int derece = katsayilar.Length - 1;
        var sb = new StringBuilder();
        for (int i = 0; i < katsayilar.Length; i++)
        {
            long a = katsayilar[i];
            int us = derece - i;
            if (a == 0) continue;

            bool ilk = sb.Length == 0;
            if (ilk) sb.Append(a < 0 ? Eksi : "");
            else sb.Append(a < 0 ? $" {Eksi} " : " + ");

            long mutlak = Math.Abs(a);
            if (us == 0) sb.Append(mutlak);
            else
            {
                if (mutlak != 1) sb.Append(mutlak);
                sb.Append('x');
                if (us > 1) sb.Append(Ust(us));
            }
        }
        return sb.Length == 0 ? "0" : sb.ToString();
    }

    /// <summary>Birinci derece ifade: Dogrusal(3, -2) = 3x − 2, Dogrusal(1, 4) = x + 4.</summary>
    public static string Dogrusal(long a, long b) => Polinom(a, b);

    public static Dictionary<string, double> P(params (string Ad, double Deger)[] p)
        => p.ToDictionary(x => x.Ad, x => x.Deger);
}
