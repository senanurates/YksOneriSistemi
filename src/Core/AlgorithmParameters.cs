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
}