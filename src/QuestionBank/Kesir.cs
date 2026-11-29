using System.Globalization;

namespace QuestionBank;

/// <summary>Bir sayisal cevabin seceneklerde nasil yazilacagi.</summary>
public enum Bicim
{
    /// <summary>Tamsayi veya sadelestirilmis kesir: 12, 3/8.</summary>
    Kesir,

    /// <summary>Ondalik sayi, virgulle: 2,5. Yalnizca sonlu ondalik acilimli degerler.</summary>
    Ondalik
}

/// <summary>
/// Tam sayilarla kesin kesir. Tum cevaplar bu tiple hesaplanir; boylece kayan nokta
/// yuvarlama hatasi olmaz. Her zaman sadelestirilmis tutulur ve payda pozitiftir.
/// </summary>
public readonly record struct Kesir
{
    public long Pay { get; }
    public long Payda { get; }

    public Kesir(long pay, long payda = 1)
    {
        if (payda == 0) throw new DivideByZeroException("Payda sifir olamaz.");
        if (payda < 0) { pay = -pay; payda = -payda; }
        long g = Ebob(Math.Abs(pay), payda);
        if (g == 0) g = 1;
        Pay = pay / g;
        Payda = payda / g;
    }

    public static implicit operator Kesir(long n) => new(n);

    public static Kesir operator +(Kesir a, Kesir b) => new(a.Pay * b.Payda + b.Pay * a.Payda, a.Payda * b.Payda);
    public static Kesir operator -(Kesir a, Kesir b) => new(a.Pay * b.Payda - b.Pay * a.Payda, a.Payda * b.Payda);
    public static Kesir operator *(Kesir a, Kesir b) => new(a.Pay * b.Pay, a.Payda * b.Payda);
    public static Kesir operator /(Kesir a, Kesir b) => new(a.Pay * b.Payda, a.Payda * b.Pay);
    public static bool operator <(Kesir a, Kesir b) => a.Pay * b.Payda < b.Pay * a.Payda;
    public static bool operator >(Kesir a, Kesir b) => a.Pay * b.Payda > b.Pay * a.Payda;
    public static bool operator <=(Kesir a, Kesir b) => !(a > b);
    public static bool operator >=(Kesir a, Kesir b) => !(a < b);

    public bool TamMi => Payda == 1;
    public double Deger => (double)Pay / Payda;

    /// <summary>Paydada 2 ve 5 disinda asal carpan yoksa ondalik acilim sonludur.</summary>
    public bool SonluOndalikMi
    {
        get
        {
            long d = Payda;
            while (d % 2 == 0) d /= 2;
            while (d % 5 == 0) d /= 5;
            return d == 1;
        }
    }

    /// <summary>Secenek metni. Negatif sayilarda ASCII eksi isareti kullanilir.</summary>
    public string Yaz(Bicim bicim)
    {
        if (TamMi) return Pay.ToString(CultureInfo.InvariantCulture);
        if (bicim == Bicim.Kesir) return $"{Pay}/{Payda}";
        if (!SonluOndalikMi)
            throw new InvalidOperationException($"{Pay}/{Payda} sonlu ondalik sayi degil.");
        decimal d = (decimal)Pay / Payda;
        return d.ToString("0.############", CultureInfo.InvariantCulture).Replace('.', ',');
    }

    /// <summary>Bu bicimde yazilabilir mi (ondalik bicimde sonlu acilim gerekir).</summary>
    public bool YazilabilirMi(Bicim bicim) => bicim == Bicim.Kesir || TamMi || SonluOndalikMi;

    public override string ToString() => Yaz(Bicim.Kesir);

    private static long Ebob(long a, long b)
    {
        while (b != 0) (a, b) = (b, a % b);
        return a;
    }
}
