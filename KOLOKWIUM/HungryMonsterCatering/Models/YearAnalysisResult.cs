namespace HungryMonsterCatering.Models;

public class YearAnalysisResult
{
    public int BestYear { get; }
    public int CompanyCount { get; }
    public IReadOnlyList<int> TiedYears { get; }
    public bool HasTie => TiedYears.Count > 1;

    public YearAnalysisResult(int bestYear, int companyCount, IReadOnlyList<int> tiedYears)
    {
        BestYear = bestYear;
        CompanyCount = companyCount;
        TiedYears = tiedYears;
    }
}
