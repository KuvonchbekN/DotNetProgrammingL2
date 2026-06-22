using System.ComponentModel.DataAnnotations;
using HungryMonsterCatering.Models;
using HungryMonsterCatering.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HungryMonsterCatering.Pages;

public class IndexModel : PageModel
{
    private readonly ICateringAnalysisService _cateringService;

    [BindProperty]
    [Range(2015, 9999, ErrorMessage = "Year cannot be earlier than 2015.")]
    public int Year { get; set; } = DateTime.Now.Year;

    [BindProperty]
    public string? ClientName { get; set; }

    [BindProperty]
    [Range(0, int.MaxValue, ErrorMessage = "Meals count cannot be negative.")]
    public int MealsCount { get; set; }

    public IReadOnlyList<CateringRecord> Records { get; private set; } = Array.Empty<CateringRecord>();
    public YearAnalysisResult? AnalysisResult { get; private set; }
    public string? Message { get; private set; }
    public string MessageType { get; private set; } = "info";

    public IndexModel(ICateringAnalysisService cateringService)
    {
        _cateringService = cateringService;
    }

    public void OnGet()
    {
        LoadRecords();
    }

    public IActionResult OnPostAdd()
    {
        if (!ModelState.IsValid)
        {
            LoadRecords();
            return Page();
        }

        _cateringService.AddRecord(Year, ClientName ?? "", MealsCount);
        ModelState.Clear();
        ClientName = null;
        MealsCount = 0;
        Message = "Record added successfully.";
        MessageType = "success";
        LoadRecords();
        return Page();
    }

    public IActionResult OnPostAnalyze()
    {
        ModelState.Clear();
        AnalysisResult = _cateringService.FindBestYear();

        if (AnalysisResult is null)
        {
            Message = "Please enter data before analysis.";
            MessageType = "error";
        }

        LoadRecords();
        return Page();
    }

    public IActionResult OnPostClear()
    {
        ModelState.Clear();
        _cateringService.Clear();
        Message = "All in-memory data has been cleared.";
        MessageType = "success";
        LoadRecords();
        return Page();
    }

    public IActionResult OnPostLoadSample()
    {
        ModelState.Clear();
        _cateringService.Clear();
        _cateringService.AddRecord(2020, "Google", 10);
        _cateringService.AddRecord(2020, " Google ", 5);
        _cateringService.AddRecord(2020, "Deloitte", 7);
        _cateringService.AddRecord(2021, "Google", 0);
        _cateringService.AddRecord(2021, "Microsoft", 3);

        Message = "Sample data loaded. Analyze it to see the result.";
        MessageType = "success";
        LoadRecords();
        return Page();
    }

    private void LoadRecords()
    {
        Records = _cateringService.GetAllRecords();
    }
}
