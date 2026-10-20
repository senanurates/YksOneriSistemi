namespace Core;

/// <summary>Bilissel yeterlilik tesbisi (rapor 5.4: Status).</summary>
public enum TopicStatus
{
    SeviyeTespitGerekli,
    Eksik,
    Yeterli
}

/// <summary>Onerilen pedagojik eylem (rapor 5.5: Action).</summary>
public enum StudyAction
{
    SeviyeTespitIlaveSoru,   // K1 kurali
    AcilKonuTekrari,         // K2 kurali
    Tekrar,                  // K3 kurali
    DuzenliDenemeIlePekistir // K4 kurali
}

/// <summary>Bir konu icin algoritmanin urettigi tum sonuclar.</summary>
public record RecommendationItem(
    string Name,
    int SolvedCount,
    int CorrectCount,
    double SmoothedAccuracy,  // S_i
    double Confidence,        // gamma_i
    double Recency,           // R_i
    double FrequencyGap,      // F_i
    double Deficiency,        // D_i
    double Priority,          // P_i
    TopicStatus Status,
    StudyAction Action);