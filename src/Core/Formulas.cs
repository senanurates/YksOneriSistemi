namespace Core;

public static class Formulas
{
    public static double SmoothedAccuracy(int c, int n, AlgorithmParameters p)
        => (c + p.Alpha * p.Mu) / (n + p.Alpha);

    public static double Confidence(int n, AlgorithmParameters p)
        => 1.0 - Math.Exp(-n / p.KMin);

    public static double Recency(double dt, AlgorithmParameters p)
        => Math.Exp(-p.Lambda * dt);

    public static double FrequencyGap(double dt, double tIdeal)
        => Math.Min(1.0, dt / tIdeal);

    public static double FrequencyGapSessions(int sessionsLast14Days, double sessionTarget)
        => 1.0 - Math.Min(1.0, sessionsLast14Days / sessionTarget);

    public static double Deficiency(double s, double r, double f, AlgorithmParameters p)
        => p.Wa * (1 - s) + p.Wr * (1 - r) + p.Wf * f;

    public static double Priority(double d, double wExam, double gamma, AlgorithmParameters p)
        => d * wExam * (1 + p.ExplorationCoef * (1 - gamma));
}