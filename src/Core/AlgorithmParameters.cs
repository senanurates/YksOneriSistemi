namespace Core;

public record AlgorithmParameters
{
    public double Wa { get; init; } = 0.50;
    public double Wr { get; init; } = 0.30;
    public double Wf { get; init; } = 0.20;
    public double Lambda { get; init; } = 0.05;
    public int NMin { get; init; } = 5;
    public double KMin { get; init; } = 15;
    public double Alpha { get; init; } = 4;
    public double Mu { get; init; } = 0.50;
    public double DefThresh { get; init; } = 0.45;
    public double StatusThresh { get; init; } = 0.50;
    public double ExplorationCoef { get; init; } = 0.20;

    /// <summary>
    /// F bileseninin hesaplanma bicimi. Interval (varsayilan): F = min(1, dt / T_ideal).
    /// Sessions: F = 1 - min(1, S14 / SessionTarget), S14 = son 14 gundeki oturum sayisi.
    /// </summary>
    public FrequencyMode FrequencyMode { get; init; } = FrequencyMode.Interval;

    /// <summary>Sessions modunda 14 gunde hedeflenen oturum sayisi (rapor 5.3: 4).</summary>
    public double SessionTarget { get; init; } = 4;
}

/// <summary>F (calisma sikligi acigi) bileseninin kaynagi.</summary>
public enum FrequencyMode
{
    Interval,
    Sessions
}