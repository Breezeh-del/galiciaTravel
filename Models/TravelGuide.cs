namespace TravelHubFactory.Models;

public sealed class TravelGuide
{
    public string Title { get; init; } = string.Empty;
    public string Subtitle { get; init; } = string.Empty;
    public string Introduction { get; init; } = string.Empty;
    public List<GuideBlock> Blocks { get; init; } = [];
}

public sealed class GuideBlock
{
    public string Type { get; init; } = string.Empty;
    public int? Level { get; init; }
    public string? Text { get; init; }
    public List<string>? Headers { get; init; }
    public List<List<string>>? Rows { get; init; }
}

public sealed class GuideSection
{
    public required string Title { get; init; }
    public List<GuideBlock> Blocks { get; init; } = [];
}

public sealed class TripDay
{
    public required string Country { get; set; }
    public required string Title { get; set; }
    public string Base { get; set; } = string.Empty;
    public string Transport { get; set; } = string.Empty;
    public List<DayGroup> Groups { get; init; } = [];
}

public sealed class DayGroup
{
    public required string Title { get; init; }
    public List<string> Items { get; init; } = [];
}

public sealed class TravelGuideViewModel
{
    public required TripSettings Settings { get; init; }
    public required TravelGuide Guide { get; init; }
    public required IReadOnlyList<GuideSection> Sections { get; init; }
    public required IReadOnlyList<TripDay> Days { get; init; }
    public GuideBlock? TripSummary { get; init; }
    public GuideBlock? BudgetSummary { get; init; }
    public GuideBlock? HotelCosts { get; init; }
    public GuideBlock? Flights { get; init; }
    public GuideBlock? Hotels { get; init; }
    public GuideBlock? PendingTransport { get; init; }
}

public sealed class TripSettings
{
    public string Id { get; init; } = "trip";
    public string ShortTitle { get; init; } = "Mi viaje";
    public string Title { get; init; } = "Mi guía de viaje";
    public string Subtitle { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string DateLabel { get; init; } = string.Empty;
    public string StartDate { get; init; } = string.Empty;
    public string EndDate { get; init; } = string.Empty;
    public List<string> RouteCodes { get; init; } = [];
    public TripBudget Budget { get; init; } = new();
    public TripLabels Labels { get; init; } = new();
    public List<TripCountry> Countries { get; init; } = [];
    public TripSectionMap Sections { get; init; } = new();
}

public sealed class TripLabels
{
    public string PrimaryBooking { get; init; } = "Vuelos";
    public string PrimaryBookingIcon { get; init; } = "✈";
    public string ReservationsSummary { get; init; } = "Vuelos y hoteles";
    public string Hotels { get; init; } = "Hoteles";
    public string Transfers { get; init; } = "Traslados";
}

public sealed class TripBudget
{
    public decimal Maximum { get; init; }
    public decimal Committed { get; init; }
    public string Currency { get; init; } = "EUR";
    public string CurrencySymbol { get; init; } = "€";
}

public sealed class TripCountry
{
    public string Name { get; init; } = string.Empty;
    public string Flag { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public string DateRange { get; init; } = string.Empty;
}

public sealed class TripSectionMap
{
    public string Budget { get; init; } = string.Empty;
    public string Flights { get; init; } = string.Empty;
    public string Hotels { get; init; } = string.Empty;
    public string Transport { get; init; } = string.Empty;
    public List<ItinerarySectionMap> Itinerary { get; init; } = [];
}

public sealed class ItinerarySectionMap
{
    public string Prefix { get; init; } = string.Empty;
    public string Country { get; init; } = string.Empty;
}
