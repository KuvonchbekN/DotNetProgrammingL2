using HungryMonsterCatering.Models;

namespace HungryMonsterCatering.Services;

public interface ICateringAnalysisService
{
    void AddRecord(int year, string clientName, int mealsCount);
    IReadOnlyList<CateringRecord> GetAllRecords();
    YearAnalysisResult? FindBestYear();
    void Clear();
}
