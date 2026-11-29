namespace Simulation;

public enum ProfileType
{
    P1_Duzenli,
    P2_KronikBasarisiz,
    P3_UnutmaRiski,
    P4_DusukOrneklem,
    P5_DinamikGelisim
}

/// <summary>Rapor 7.1 profil tablosundaki bir satir.</summary>
public record ProfileSpec(
    ProfileType Type,
    string Ad,
    double ThetaMin, double ThetaMax,   // P5'te: baslangic ve bitis yeterliligi
    int NMin, int NMax,                 // cozulen soru sayisi
    int S14Min, int S14Max,             // son 14 gundeki seans sayisi
    int DtMin, int DtMax,               // son calismadan beri gecen gun
    double LambdaMin, double LambdaMax, // uretici unutma hizi
    bool Dinamik = false);

public static class Profiles
{
    public static readonly ProfileSpec[] All =
    {
        new(ProfileType.P1_Duzenli,          "P1 Duzenli",          0.65, 0.85, 40, 80, 4, 8,  1,  5, 0.03, 0.05),
        new(ProfileType.P2_KronikBasarisiz,  "P2 KronikBasarisiz",  0.20, 0.40, 35, 70, 2, 5,  1,  7, 0.04, 0.06),
        new(ProfileType.P3_UnutmaRiski,      "P3 UnutmaRiski",      0.75, 0.90, 30, 60, 0, 0, 30, 45, 0.04, 0.07),
        new(ProfileType.P4_DusukOrneklem,    "P4 DusukOrneklem",    0.10, 0.90,  1,  3, 0, 1,  1, 20, 0.02, 0.08),
        new(ProfileType.P5_DinamikGelisim,   "P5 DinamikGelisim",   0.40, 0.75, 50, 90, 5, 9,  1,  3, 0.05, 0.05, Dinamik: true),
    };

    /// <summary>
    /// Raporda olmayan ek karma orneklem profili (N 3-30, dt 1-14). N_min duyarliligi ve
    /// politika uyumu deneylerinde kullanilir. Type alani yer tutucudur, uretimde kullanilmaz.
    /// </summary>
    public static readonly ProfileSpec EkKarma = new(
        ProfileType.P4_DusukOrneklem, "EK Karma Orneklem",
        0.40, 0.95,   // theta
        3, 30,        // N
        0, 6,         // S14
        1, 14,        // dt
        0.02, 0.06);  // lambda_uretici
}