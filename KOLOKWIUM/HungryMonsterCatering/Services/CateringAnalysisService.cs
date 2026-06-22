using HungryMonsterCatering.Models;

namespace HungryMonsterCatering.Services;

public class CateringAnalysisService : ICateringAnalysisService
{
    private readonly List<CateringRecord> _records = new();

    public void AddRecord(int year, string clientName, int mealsCount)
    {
        CateringRecord record = new CateringRecord(year, clientName, mealsCount);
        _records.Add(record);
    }

    public IReadOnlyList<CateringRecord> GetAllRecords()
    {
        return _records.AsReadOnly();
    }

    public YearAnalysisResult? FindBestYear()
    {
        if (_records.Count == 0)
        {
            return null;
        }

        List<(int Year, int CompanyCount)> countsByYear = _records
            .GroupBy(record => record.Year)
            .Select(yearGroup => (
                Year: yearGroup.Key,
                CompanyCount: yearGroup
                    .Where(record => record.MealsCount > 0)
                    .Select(record => record.ClientName.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count()))
            .ToList();

        int highestCount = countsByYear.Max(item => item.CompanyCount);

        List<int> tiedYears = countsByYear
            .Where(item => item.CompanyCount == highestCount)
            .Select(item => item.Year)
            .OrderBy(year => year)
            .ToList();

        return new YearAnalysisResult(tiedYears[0], highestCount, tiedYears);
    }

    public void Clear()
    {
        _records.Clear();
    }
}
