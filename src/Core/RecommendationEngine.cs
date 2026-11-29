namespace Core;

public static class RecommendationEngine
{
    /// <summary>Tek bir konu icin tum skorlari, durumu ve eylemi hesaplar.</summary>
    public static RecommendationItem Evaluate(TopicProgress t, AlgorithmParameters p)
    {
        if (t.SolvedCount < 0 || t.CorrectCount < 0 || t.CorrectCount > t.SolvedCount)
            throw new ArgumentException(
                $"Gecersiz soru sayilari (N={t.SolvedCount}, C={t.CorrectCount}).");
        if (t.DaysSinceLastStudy < 0)
            throw new ArgumentException("DaysSinceLastStudy negatif olamaz.");
        if (t.IdealIntervalDays <= 0)
            throw new ArgumentException("IdealIntervalDays sifirdan buyuk olmali.");
        if (t.ExamWeight <= 0)
            throw new ArgumentException("ExamWeight sifirdan buyuk olmali.");
        if (p.FrequencyMode == FrequencyMode.Sessions &&
            (t.SessionsLast14Days is null || t.SessionsLast14Days < 0))
            throw new ArgumentException("Sessions modunda SessionsLast14Days zorunludur ve negatif olamaz.");

        int n = t.SolvedCount;
        double s = Formulas.SmoothedAccuracy(t.CorrectCount, n, p);
        double gamma = Formulas.Confidence(n, p);
        double r = Formulas.Recency(t.DaysSinceLastStudy, p);
        double f = p.FrequencyMode == FrequencyMode.Sessions
            ? Formulas.FrequencyGapSessions(t.SessionsLast14Days!.Value, p.SessionTarget)
            : Formulas.FrequencyGap(t.DaysSinceLastStudy, t.IdealIntervalDays);
        double d = Formulas.Deficiency(s, r, f, p);
        double pri = Formulas.Priority(d, t.ExamWeight, gamma, p);

        // 1. Durum (Status): bilissel yeterlilik tesbisi
        TopicStatus status =
            n < p.NMin ? TopicStatus.SeviyeTespitGerekli
            : s < p.StatusThresh ? TopicStatus.Eksik
            : TopicStatus.Yeterli;

        // 2. Eylem (Action): pedagojik mudahale
        StudyAction action =
            n < p.NMin ? StudyAction.SeviyeTespitIlaveSoru               // K1
            : status == TopicStatus.Eksik ? StudyAction.AcilKonuTekrari  // K2
            : d >= p.DefThresh ? StudyAction.Tekrar                      // K3
            : StudyAction.DuzenliDenemeIlePekistir;                      // K4

        return new RecommendationItem(
            t.Name, n, t.CorrectCount, s, gamma, r, f, d, pri, status, action);
    }

    /// <summary>Tum konulari degerlendirir, onceligi (P_i) buyukten kucuge siralar.</summary>
    public static List<RecommendationItem> Recommend(
        IEnumerable<TopicProgress> topics, AlgorithmParameters p)
        => topics.Select(t => Evaluate(t, p))
                 .OrderByDescending(x => x.Priority)
                 .ToList();
}