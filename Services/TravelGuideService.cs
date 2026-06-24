using System.Text.Json;
using TravelHubFactory.Models;

namespace TravelHubFactory.Services;

public sealed class TravelGuideService
{
    private readonly Lazy<TravelGuideViewModel> _guide;

    public TravelGuideService(IWebHostEnvironment environment, IConfiguration configuration)
    {
        var tripId = configuration["TRIP_ID"] ?? "_template";
        var tripPath = Path.Combine(environment.ContentRootPath, "Trips", tripId);
        var guidePath = Path.Combine(tripPath, "travel-guide.json");
        var settingsPath = Path.Combine(tripPath, "trip-settings.json");
        _guide = new Lazy<TravelGuideViewModel>(() => Load(guidePath, settingsPath));
    }

    public TravelGuideViewModel GetGuide() => _guide.Value;

    private static TravelGuideViewModel Load(string guidePath, string settingsPath)
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var settings = JsonSerializer.Deserialize<TripSettings>(File.ReadAllText(settingsPath), options)
            ?? throw new InvalidOperationException("No se pudo cargar la configuración del viaje.");
        var json = File.ReadAllText(guidePath);
        var guide = JsonSerializer.Deserialize<TravelGuide>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? throw new InvalidOperationException("No se pudo cargar la guía de viaje.");

        var sections = BuildSections(guide.Blocks);
        return new TravelGuideViewModel
        {
            Settings = settings,
            Guide = guide,
            Sections = sections,
            Days = BuildDays(sections, settings),
            TripSummary = sections.FirstOrDefault()?.Blocks.FirstOrDefault(block => block.Type == "table"),
            BudgetSummary = FindTables(sections, settings.Sections.Budget).ElementAtOrDefault(0),
            HotelCosts = FindTables(sections, settings.Sections.Budget).ElementAtOrDefault(1),
            Flights = FindTables(sections, settings.Sections.Flights).FirstOrDefault(),
            Hotels = FindTables(sections, settings.Sections.Hotels).FirstOrDefault(),
            PendingTransport = FindTables(sections, settings.Sections.Transport).FirstOrDefault()
        };
    }

    private static List<GuideSection> BuildSections(IEnumerable<GuideBlock> blocks)
    {
        var sections = new List<GuideSection>();
        GuideSection current = new() { Title = "Resumen del viaje" };
        sections.Add(current);

        foreach (var block in blocks)
        {
            if (block is { Type: "heading", Level: 1 })
            {
                current = new GuideSection { Title = block.Text ?? "Sección" };
                sections.Add(current);
                continue;
            }

            current.Blocks.Add(block);
        }

        return sections;
    }

    private static List<TripDay> BuildDays(IEnumerable<GuideSection> sections, TripSettings settings)
    {
        var days = new List<TripDay>();
        foreach (var mapping in settings.Sections.Itinerary)
        {
            var section = sections.FirstOrDefault(section => section.Title.StartsWith(mapping.Prefix));
            if (section is null)
            {
                continue;
            }
            var country = mapping.Country;
            TripDay? day = null;
            DayGroup? group = null;

            foreach (var block in section.Blocks)
            {
                if (block is { Type: "heading", Level: 3 })
                {
                    var title = block.Text ?? string.Empty;
                    var date = title.Split(" - ", 2)[0];
                    day = days.LastOrDefault(existing => existing.Title.StartsWith(date, StringComparison.OrdinalIgnoreCase));
                    if (day is null)
                    {
                        day = new TripDay { Country = country, Title = title };
                        days.Add(day);
                    }
                    else
                    {
                        var addition = title.Split(" - ", 2).ElementAtOrDefault(1);
                        if (!string.IsNullOrWhiteSpace(addition) && !day.Title.Contains(addition, StringComparison.OrdinalIgnoreCase))
                        {
                            day.Title += $" · {addition}";
                        }
                        day.Country = country;
                    }
                    group = null;
                    continue;
                }

                if (day is null || string.IsNullOrWhiteSpace(block.Text))
                {
                    continue;
                }

                if (block.Type == "paragraph")
                {
                    if (block.Text.StartsWith("Base:"))
                    {
                        day.Base = block.Text[5..].Trim();
                    }
                    else if (block.Text.StartsWith("Transporte / logística:"))
                    {
                        day.Transport = block.Text[23..].Trim();
                    }
                    else if (block.Text.EndsWith(':'))
                    {
                        group = new DayGroup { Title = block.Text.TrimEnd(':') };
                        day.Groups.Add(group);
                    }
                }
                else if (block.Type == "listItem")
                {
                    group ??= new DayGroup { Title = "Plan" };
                    if (!day.Groups.Contains(group))
                    {
                        day.Groups.Add(group);
                    }
                    group.Items.Add(block.Text);
                }
            }
        }

        return days;
    }

    private static IEnumerable<GuideBlock> FindTables(IEnumerable<GuideSection> sections, string prefix) =>
        sections.FirstOrDefault(section => section.Title.StartsWith(prefix))?.Blocks.Where(block => block.Type == "table") ?? [];
}
