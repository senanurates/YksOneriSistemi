namespace QuestionBank;

/// <summary>
/// Bir sablonun urettigi ham soru: metin, kesin dogru cevap ve sablonun onerdigi
/// celdiriciler (tipik ogrenci hatalari). Secenekler SecenekUretici ile tamamlanir.
/// </summary>
public sealed class SoruTaslagi
{
    public required string SablonId { get; init; }
    public required string Metin { get; init; }
    public required Kesir Dogru { get; init; }
    public required string Cozum { get; init; }
    public required int Zorluk { get; init; }
    public required Dictionary<string, double> Parametreler { get; init; }

    /// <summary>Tipik hatalardan gelen celdiriciler, oncelik sirasiyla.</summary>
    public IReadOnlyList<Kesir> Tuzaklar { get; init; } = Array.Empty<Kesir>();

    public Bicim Bicim { get; init; } = Bicim.Kesir;

    /// <summary>Secenekler negatif ya da sifir olabilir mi (or. turev degeri).</summary>
    public bool NegatifOlabilir { get; init; }

    /// <summary>Seceneklerin ust siniri (or. olasilik icin 1).</summary>
    public Kesir? UstSinir { get; init; }
}

/// <summary>Bir sablon: rastgele parametrelerle bir soru taslagi uretir.</summary>
public delegate SoruTaslagi Sablon(Random rng);

/// <summary>Bir konunun tanimi ve sablonlari.</summary>
public sealed record KonuTanimi(
    int Id,
    int DersId,
    string Kod,
    string Ad,
    Sablon[] Sablonlar);
