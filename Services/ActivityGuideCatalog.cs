using System.Globalization;
using System.Text;
using System.Text.Json;
using TravelHubFactory.Models;

namespace TravelHubFactory.Services;

public sealed class ActivityGuideCatalog
{
    private readonly IReadOnlyList<ActivityGuideRule> _rules;

    public ActivityGuideCatalog(IWebHostEnvironment environment, IConfiguration configuration)
    {
        var tripId = configuration["TRIP_ID"] ?? "_template";
        var path = Path.Combine(environment.ContentRootPath, "Trips", tripId, "activity-guides.json");
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        _rules = File.Exists(path)
            ? JsonSerializer.Deserialize<List<ActivityGuideRule>>(File.ReadAllText(path), options) ?? []
            : [];
    }

    public ActivityGuide? Find(string activity)
    {
        var normalized = Normalize(activity);
        var rule = _rules.FirstOrDefault(item => item.Terms.Any(term => normalized.Contains(Normalize(term))));
        return rule is null ? null : new ActivityGuide(rule.Overview, rule.Highlights);
    }

    private static string Normalize(string value)
    {
        var decomposed = value.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);
        foreach (var character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(character);
            }
        }
        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    private sealed class ActivityGuideRule
    {
        public List<string> Terms { get; init; } = [];
        public string Overview { get; init; } = string.Empty;
        public List<string> Highlights { get; init; } = [];
    }
}
