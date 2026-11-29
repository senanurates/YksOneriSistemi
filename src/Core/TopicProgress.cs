namespace Core;

/// <summary>
/// Bir ogrencinin tek bir konudaki ilerleme verisi (algoritmanin girdisi).
/// DaysSinceLastStudy: son calismadan bu yana gecen gun sayisi (dt).
/// SessionsLast14Days: son 14 gundeki oturum sayisi (S14). Yalnizca
/// FrequencyMode.Sessions ile kullanilir, varsayilan modda gozardi edilir.
/// </summary>
public record TopicProgress(
    string Name,
    int SolvedCount,
    int CorrectCount,
    double DaysSinceLastStudy,
    double ExamWeight = 1.5,
    double IdealIntervalDays = 7.0,
    int? SessionsLast14Days = null);