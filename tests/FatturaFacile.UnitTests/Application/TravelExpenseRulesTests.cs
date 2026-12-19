// <copyright file="TravelExpenseRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Travel;
using FatturaFacile.Domain.Travel;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rules, validators, reference rates and mapping of travel expense part 1.</summary>
public sealed class TravelExpenseRulesTests
{
    private static readonly DateOnly Monday = new(2027, 6, 14);

    /// <summary>The mapping profile is valid and the trip view leaves the employee and the details to the presenter.</summary>
    [Fact]
    public void MappingProfile_IsValid_AndMapsTheEntities()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<TravelMappingProfile>(), NullLoggerFactory.Instance);
        configuration.AssertConfigurationIsValid();
        var mapper = configuration.CreateMapper();

        var rate = mapper.Map<TravelPerDiemRateDto>(new TravelPerDiemRate { Year = 2027, DailyAmount = 46.48m, Country = "DE" });
        var mileage = mapper.Map<TravelMileageRateDto>(new TravelMileageRate { Year = 2027, RatePerKm = 0.4m });
        var trip = mapper.Map<TravelTripDto>(new TravelTrip { Number = "TR-2027-0001", StartDate = Monday, EstimatedBudget = 10m });

        Assert.Equal("DE", rate.Country);
        Assert.Equal(8, rate.HalfDayMinHours);
        Assert.Equal(12, rate.FullDayMinHours);
        Assert.Equal(0.4m, mileage.RatePerKm);
        Assert.Equal("TR-2027-0001", trip.Number);
        Assert.Equal(TravelTripStatuses.Draft, trip.Status);
        Assert.Null(trip.Employee);
        Assert.Null(trip.Legs);
    }

    /// <summary>The presenter adds the employee name and, for the single trip, the empty detail lists.</summary>
    [Fact]
    public void Presenter_AddsTheEmployee_AndTheDetails()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<TravelMappingProfile>(), NullLoggerFactory.Instance);
        var presenter = new TravelTripPresenter(configuration.CreateMapper(), new KnownUserDirectory());
        var trip = new TravelTrip { UserId = Guid.NewGuid() };

        var unknown = presenter.Present(trip, new Dictionary<Guid, string>(), detail: false);
        var known = presenter.Present(trip, new Dictionary<Guid, string> { [trip.UserId] = "Ada" }, detail: true);

        Assert.Null(unknown.Employee);
        Assert.Null(unknown.Legs);
        Assert.Equal("Ada", known.Employee!.Name);
        Assert.Empty(known.Legs!);
        Assert.Empty(known.PerDiemDays!);
        Assert.Empty(known.MileageClaims!);
    }

    /// <summary>The names are read once per employee and an unknown employee has none.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Presenter_ReadsTheNames_OncePerEmployee()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<TravelMappingProfile>(), NullLoggerFactory.Instance);
        var known = Guid.NewGuid();
        var users = new KnownUserDirectory { Known = known };
        var presenter = new TravelTripPresenter(configuration.CreateMapper(), users);

        var names = await presenter.NamesAsync([known, known, Guid.NewGuid()], CancellationToken.None);

        Assert.Equal("Known", Assert.Single(names).Value);
        Assert.Equal(2, users.Lookups);
    }

    /// <summary>Money rounds to two decimals and rates to four, away from zero.</summary>
    [Fact]
    public void Rounding_IsAwayFromZero()
    {
        Assert.Equal(1.01m, TravelRules.Money(1.005m));
        Assert.Equal(0.1235m, TravelRules.Rate(0.12345m));
    }

    /// <summary>Country codes, times and jurisdictions are checked.</summary>
    [Fact]
    public void Formats_AreChecked()
    {
        Assert.True(TravelRules.IsCountryCode("de"));
        Assert.False(TravelRules.IsCountryCode("d1"));
        Assert.False(TravelRules.IsCountryCode("deu"));
        Assert.True(TravelRules.IsTime("08:30"));
        Assert.False(TravelRules.IsTime("8:30"));
        Assert.False(TravelRules.IsTime("25:00"));
        Assert.False(TravelRules.IsTime("08-30"));
        Assert.True(TravelRules.IsJurisdiction("CH"));
        Assert.False(TravelRules.IsJurisdiction("FR"));
        Assert.Equal("CHF", TravelJurisdictions.CurrencyOf("CH"));
        Assert.Equal("EUR", TravelJurisdictions.CurrencyOf("IT"));
    }

    /// <summary>The reference rates are the Italian art. 51 TUIR thresholds and the Swiss flat rates.</summary>
    [Fact]
    public void ReferenceRates_FollowTheJurisdiction()
    {
        var italy = TravelRateDefaults.PerDiem("IT", 2027);
        var swiss = TravelRateDefaults.PerDiem("CH", 2027);
        var italyMileage = TravelRateDefaults.Mileage("IT", 2027);
        var swissMileage = TravelRateDefaults.Mileage("CH", 2027);

        Assert.Equal([46.48m, 77.47m], italy.Select(x => x.DailyAmount));
        Assert.All(italy, x => Assert.Equal(x.DailyAmount, x.TaxFreeDailyAmount));
        Assert.All(italy, x => Assert.False(x.DeductEachMeal));
        Assert.Equal([75m, 75m], swiss.Select(x => x.DailyAmount));
        Assert.All(swiss, x => Assert.Null(x.TaxFreeDailyAmount));
        Assert.All(swiss, x => Assert.True(x.DeductEachMeal));
        Assert.All(swiss, x => Assert.Equal("CHF", x.Currency));
        Assert.Equal([0.4m, 0.2m], italyMileage.Select(x => x.RatePerKm));
        Assert.Equal([0.7m, 0.4m], swissMileage.Select(x => x.RatePerKm));
        Assert.Equal([TravelRateScopes.Domestic, TravelRateScopes.Abroad], italy.Select(x => x.Scope));
    }

    /// <summary>An empty per-diem rate is refused field by field.</summary>
    [Fact]
    public void PerDiemValidator_RefusesAnEmptyRate()
    {
        var result = new SavePerDiemRateCommandValidator().Validate(new SavePerDiemRateCommand());

        Assert.Equal(["currency", "daily_amount", "jurisdiction", "scope", "year"], Fields(result).Order(StringComparer.Ordinal));
    }

    /// <summary>The out-of-range values of a per-diem rate are refused.</summary>
    [Fact]
    public void PerDiemValidator_RefusesOutOfRangeValues()
    {
        var result = new SavePerDiemRateCommandValidator().Validate(new SavePerDiemRateCommand
        {
            Jurisdiction = "FR",
            Year = 1999,
            Scope = "moon",
            Country = "DEU",
            Currency = "USD",
            DailyAmount = -1m,
            TaxFreeDailyAmount = 1_000_000m,
            LodgingDeductionPercent = 101m,
            BreakfastDeductionPercent = -1m,
            MealDeductionPercent = 200m,
            HalfDayMinHours = 0,
            FullDayMinHours = 25,
            Notes = new string('n', 501),
        });

        var fields = Fields(result);
        foreach (var key in new[] { "jurisdiction", "year", "scope", "country", "currency", "daily_amount", "tax_free_daily_amount", "lodging_deduction_percent", "breakfast_deduction_percent", "meal_deduction_percent", "half_day_min_hours", "full_day_min_hours", "notes" })
        {
            Assert.Contains(key, fields);
        }
    }

    /// <summary>The full day cannot be shorter than the half day, and a year above the range is refused.</summary>
    [Fact]
    public void PerDiemValidator_ComparesTheDayLengths()
    {
        var shorter = new SavePerDiemRateCommandValidator().Validate(Valid() with { HalfDayMinHours = 10, FullDayMinHours = 6 });
        var equal = new SavePerDiemRateCommandValidator().Validate(Valid() with { HalfDayMinHours = 6, FullDayMinHours = 6, Year = 2100 });
        var late = new SavePerDiemRateCommandValidator().Validate(Valid() with { Year = 2101 });

        Assert.Contains("full_day_min_hours", Fields(shorter));
        Assert.True(equal.IsValid);
        Assert.Contains("year", Fields(late));
        Assert.True(new SavePerDiemRateCommandValidator().Validate(Valid()).IsValid);
    }

    /// <summary>An empty mileage rate is refused and a wrong one too.</summary>
    [Fact]
    public void MileageValidator_RefusesWrongRates()
    {
        var empty = Fields(new SaveMileageRateCommandValidator().Validate(new SaveMileageRateCommand()));
        var wrong = Fields(new SaveMileageRateCommandValidator().Validate(new SaveMileageRateCommand
        {
            Jurisdiction = "FR",
            Year = 3000,
            VehicleType = "boat",
            Currency = "USD",
            RatePerKm = 1000m,
            Notes = new string('n', 501),
        }));
        var low = Fields(new SaveMileageRateCommandValidator().Validate(new SaveMileageRateCommand { Jurisdiction = "IT", Year = 1900, VehicleType = "car", Currency = "EUR", RatePerKm = -0.1m }));

        foreach (var key in new[] { "jurisdiction", "year", "vehicle_type", "currency", "rate_per_km" })
        {
            Assert.Contains(key, empty);
            Assert.Contains(key, wrong);
        }

        Assert.Contains("notes", wrong);
        Assert.Contains("year", low);
        Assert.Contains("rate_per_km", low);
        Assert.True(new SaveMileageRateCommandValidator().Validate(new SaveMileageRateCommand { Jurisdiction = "IT", Year = 2027, VehicleType = "car", Currency = "EUR", RatePerKm = 0.4m }).IsValid);
    }

    /// <summary>The reference rate request needs a jurisdiction and a year in range.</summary>
    [Fact]
    public void SeedValidator_ChecksTheJurisdictionAndYear()
    {
        var empty = Fields(new SeedTravelRatesCommandValidator().Validate(new SeedTravelRatesCommand()));
        var wrong = Fields(new SeedTravelRatesCommandValidator().Validate(new SeedTravelRatesCommand { Jurisdiction = "FR", Year = 1 }));

        Assert.Equal(["jurisdiction", "year"], empty.Order(StringComparer.Ordinal));
        Assert.Equal(["jurisdiction", "year"], wrong.Order(StringComparer.Ordinal));
        Assert.True(new SeedTravelRatesCommandValidator().Validate(new SeedTravelRatesCommand { Jurisdiction = "CH", Year = 2027 }).IsValid);
    }

    /// <summary>An empty trip is refused field by field.</summary>
    [Fact]
    public void TripValidator_RefusesAnEmptyTrip()
    {
        var fields = Fields(new CreateTripCommandValidator().Validate(new CreateTripCommand()));

        Assert.Equal(["destination_city", "destination_country", "end_date", "purpose", "start_date"], fields.Order(StringComparer.Ordinal));
    }

    /// <summary>The wrong values of a trip are refused.</summary>
    [Fact]
    public void TripValidator_RefusesWrongValues()
    {
        var fields = Fields(new CreateTripCommandValidator().Validate(new CreateTripCommand
        {
            Purpose = new string('p', 501),
            DestinationCity = new string('c', 121),
            DestinationCountry = "D1",
            StartDate = Monday,
            EndDate = Monday.AddDays(-1),
            DepartureTime = "8:00",
            ReturnTime = "99:99",
            Currency = "USD",
            RateJurisdiction = "FR",
            EstimatedBudget = -1m,
            AdvanceAmount = 1_000_000_000_000m,
        }));

        foreach (var key in new[] { "purpose", "destination_city", "destination_country", "end_date", "departure_time", "return_time", "currency", "rate_jurisdiction", "estimated_budget", "advance_amount" })
        {
            Assert.Contains(key, fields);
        }
    }

    /// <summary>A one-day trip must return after it left; a longer one has no such rule.</summary>
    [Fact]
    public void TripValidator_ComparesTheTimesOfAOneDayTrip()
    {
        var same = new CreateTripCommandValidator().Validate(ValidTrip() with { DepartureTime = "09:00", ReturnTime = "09:00" });
        var earlier = new CreateTripCommandValidator().Validate(ValidTrip() with { DepartureTime = "09:00", ReturnTime = "08:59" });
        var later = new CreateTripCommandValidator().Validate(ValidTrip() with { DepartureTime = "09:00", ReturnTime = "17:30" });
        var overnight = new CreateTripCommandValidator().Validate(ValidTrip() with { EndDate = Monday.AddDays(1), DepartureTime = "09:00", ReturnTime = "08:00" });

        Assert.Contains("return_time", Fields(same));
        Assert.Contains("return_time", Fields(earlier));
        Assert.True(later.IsValid);
        Assert.True(overnight.IsValid);
        Assert.True(new CreateTripCommandValidator().Validate(ValidTrip()).IsValid);
    }

    /// <summary>Every error carries the code of its translation.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("travel_forbidden", TravelErrors.Forbidden().Code);
        Assert.Equal("travel_per_diem_rate_not_found", TravelErrors.PerDiemRateNotFound().Code);
        Assert.Equal("travel_mileage_rate_not_found", TravelErrors.MileageRateNotFound().Code);
        Assert.Equal("travel_trip_not_found", TravelErrors.TripNotFound().Code);
        Assert.Equal("travel_per_diem_rate_exists", TravelErrors.PerDiemRateExists().Code);
        Assert.Equal("travel_mileage_rate_exists", TravelErrors.MileageRateExists().Code);
        Assert.Equal("travel_trip_own_only", TravelErrors.OwnTripOnly().Code);
        Assert.Equal("travel_employee_not_member", TravelErrors.EmployeeNotMember().Code);
        Assert.Equal("travel_advance_exceeds_budget", TravelErrors.AdvanceExceedsBudget().Code);
    }

    private static SavePerDiemRateCommand Valid() => new()
    {
        Jurisdiction = "IT",
        Year = 2027,
        Scope = "domestic",
        Currency = "EUR",
        DailyAmount = 46.48m,
    };

    private static CreateTripCommand ValidTrip() => new()
    {
        Purpose = "Customer visit",
        DestinationCity = "Milan",
        DestinationCountry = "it",
        StartDate = Monday,
        EndDate = Monday,
    };

    private static IReadOnlyList<string> Fields(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(x => x.PropertyName).Distinct(StringComparer.Ordinal)];
}
