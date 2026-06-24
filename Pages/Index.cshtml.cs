using TravelHubFactory.Models;
using TravelHubFactory.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TravelHubFactory.Pages;

public class IndexModel : PageModel
{
    private readonly TravelGuideService _guideService;

    public IndexModel(TravelGuideService guideService)
    {
        _guideService = guideService;
    }

    public TravelGuideViewModel Travel { get; private set; } = null!;

    public void OnGet()
    {
        Travel = _guideService.GetGuide();
    }
}
