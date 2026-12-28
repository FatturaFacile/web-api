// <copyright file="ResourceCapacityRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ResourceCapacity;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.UnitTests.ResourceCapacity;

/// <summary>Contract figures, locations and holiday calendars of the resource planning.</summary>
public sealed class ResourceCapacityRulesTests
{
    /// <summary>A full time week on a part time contract is scaled; an explicit part time week is kept.</summary>
    [Fact]
    public void ContractWeek_ScalesOnlyAFullTimeWeek()
    {
        Assert.Equal(20m, RpResourceRules.ContractWeek(40m, 50m));
        Assert.Equal(32m, RpResourceRules.ContractWeek(32m, 80m));
        Assert.Equal(40m, RpResourceRules.ContractWeek(40m, 100m));
        Assert.Equal(40m, RpResourceRules.ContractWeek(40m, 0m));
        Assert.Equal(40m, RpResourceRules.ContractWeek(40m, -5m));
    }

    /// <summary>The ratio is the percentage, and full time without one.</summary>
    [Fact]
    public void FteRatio_DefaultsToFullTime()
    {
        Assert.Equal(0.8m, RpResourceRules.FteRatio(80m));
        Assert.Equal(1m, RpResourceRules.FteRatio(0m));
    }

    /// <summary>The loaded cost wins, then the contract rate, then the employee rate.</summary>
    [Fact]
    public void HourlyCost_TakesTheFirstPositiveFigure()
    {
        Assert.Equal(50m, RpResourceRules.HourlyCost(50m, 40m, 30m));
        Assert.Equal(40m, RpResourceRules.HourlyCost(0m, 40m, 30m));
        Assert.Equal(30m, RpResourceRules.HourlyCost(0m, 0m, 30m));
    }

    /// <summary>The weekdays come from the terms; broken or empty terms mean Monday to Friday.</summary>
    [Fact]
    public void Weekdays_ReadTheTerms()
    {
        Assert.Equal<int>([1, 3, 5], RpResourceRules.Weekdays(/*lang=json,strict*/ """{"work_weekdays":[1,3,3,5,9,0,"x"]}"""));
        Assert.Equal<int>([1, 2, 3, 4, 5], RpResourceRules.Weekdays(/*lang=json,strict*/ """{"work_weekdays":[]}"""));
        Assert.Equal<int>([1, 2, 3, 4, 5], RpResourceRules.Weekdays(/*lang=json,strict*/ """{"work_weekdays":"mon"}"""));
        Assert.Equal<int>([1, 2, 3, 4, 5], RpResourceRules.Weekdays("{}"));
        Assert.Equal<int>([1, 2, 3, 4, 5], RpResourceRules.Weekdays("[1]"));
        Assert.Equal<int>([1, 2, 3, 4, 5], RpResourceRules.Weekdays("not json"));
        Assert.Equal<int>([1, 2, 3, 4, 5], RpResourceRules.Weekdays(null));
        Assert.Equal<int>([1, 2, 3, 4, 5], RpResourceRules.Weekdays("  "));
    }

    /// <summary>The location is the one of the metadata, else the country of the tenant.</summary>
    [Fact]
    public void Location_FallsBackToTheTenantCountry()
    {
        Assert.Equal(new RpWorkLocation("IT", "MI", "Milano"), RpResourceRules.Location(/*lang=json,strict*/ """{"work_location":{"country":"it","region":"mi","municipality":"Milano"}}""", "CH"));
        Assert.Equal(new RpWorkLocation("DE", null, null), RpResourceRules.Location(/*lang=json,strict*/ """{"work_location":{"country":"de"}}""", "CH"));
        Assert.Equal(new RpWorkLocation("CH", "TI", null), RpResourceRules.Location(/*lang=json,strict*/ """{"work_location":{"region":"ZH"}}""", "ch"));
        Assert.Equal(new RpWorkLocation("CH", "TI", null), RpResourceRules.Location(null, "CH"));
        Assert.Equal(new RpWorkLocation("IT", null, null), RpResourceRules.Location(/*lang=json,strict*/ """{"work_location":"x"}""", "it"));
        Assert.Equal(new RpWorkLocation("IT", null, null), RpResourceRules.Location("broken", "IT"));
        Assert.Throws<ArgumentNullException>(() => RpResourceRules.Location(null, null!));
    }

    /// <summary>The Swiss calendar depends on the canton, and Ticino is the default.</summary>
    [Fact]
    public void Calendar_ResolvesSwissCantons()
    {
        var ticino = RpHolidayCalendar.Resolve(new RpWorkLocation("CH", null, null), 2026, []);
        var zurich = RpHolidayCalendar.Resolve(new RpWorkLocation("ch", "ZH", null), 2026, []);

        Assert.Contains(ticino, h => h.Date == new DateOnly(2026, 6, 29));
        Assert.DoesNotContain(zurich, h => h.Date == new DateOnly(2026, 6, 29));
        Assert.Contains(zurich, h => h.Date == new DateOnly(2026, 1, 2));
        Assert.Equal(ticino.OrderBy(h => h.Date).ToList(), ticino);
    }

    /// <summary>The Italian calendar adds the patron saint of the province and of the municipality.</summary>
    [Fact]
    public void Calendar_ResolvesItalianPatrons()
    {
        var milan = RpHolidayCalendar.Resolve(new RpWorkLocation("IT", "MI", "Monza"), 2026, []);
        var plain = RpHolidayCalendar.Resolve(new RpWorkLocation("IT", null, "Luino"), 2026, []);

        Assert.Contains(milan, h => h.Date == new DateOnly(2026, 12, 7));
        Assert.Contains(milan, h => h.Date == new DateOnly(2026, 6, 24));
        Assert.DoesNotContain(plain, h => h.Date == new DateOnly(2026, 12, 7));
        Assert.Contains(plain, h => h.Date == new DateOnly(2026, 4, 25));
        Assert.Equal(12, plain.Count);
    }

    /// <summary>A country without a calendar only has the recorded holidays.</summary>
    [Fact]
    public void Calendar_OtherCountriesUseOnlyLocalHolidays()
    {
        Assert.Empty(RpHolidayCalendar.Resolve(new RpWorkLocation("DE", null, null), 2026, []));
        var local = Local("DE", null, null, 10, 3, "Einheit");

        var days = RpHolidayCalendar.Resolve(new RpWorkLocation("DE", null, null), 2026, [local]);

        Assert.Equal(new RpHolidayDto(new DateOnly(2026, 10, 3), "Einheit", 1m), Assert.Single(days));
        Assert.Throws<ArgumentNullException>(() => RpHolidayCalendar.Resolve(null!, 2026, []));
        Assert.Throws<ArgumentNullException>(() => RpHolidayCalendar.Resolve(new RpWorkLocation("DE", null, null), 2026, null!));
    }

    /// <summary>Recorded holidays follow the year, the region, the municipality and the calendar; a tenant row wins over a generic one.</summary>
    [Fact]
    public void Calendar_AppliesRecordedHolidays()
    {
        var location = new RpWorkLocation("CH", "TI", "Lugano");
        var rows = new List<RpLocalHoliday>
        {
            Local("CH", "TI", "lugano", 3, 9, "Municipal"),
            Local("CH", "ZH", null, 3, 10, "Other canton"),
            Local("CH", null, "Bellinzona", 3, 11, "Other town"),
            Local("CH", null, null, 3, 12, "Other year", h => h.Year = 2025),
            Local("CH", null, null, 3, 13, "This year", h => h.Year = 2026),
            Local("CH", null, null, 2, 30, "Impossible"),
            Local("CH", null, null, 13, 1, "No month"),
            Local("IT", null, null, 3, 14, "Other country"),
            Local("CH", null, null, 3, 15, "Generic"),
            Local("CH", null, null, 3, 15, "Tenant", h =>
            {
                h.DayFraction = 0.5m;
                h.AssignTenant(Guid.NewGuid());
            }),
        };

        var days = RpHolidayCalendar.Resolve(location, 2026, rows);

        Assert.Contains(days, h => string.Equals(h.Name, "Municipal", StringComparison.Ordinal));
        Assert.Contains(days, h => string.Equals(h.Name, "This year", StringComparison.Ordinal));
        Assert.Equal(0.5m, Assert.Single(days, h => h.Date == new DateOnly(2026, 3, 15)).DayFraction);
        foreach (var absent in new[] { "Other canton", "Other town", "Other year", "Impossible", "No month", "Other country", "Generic" })
        {
            Assert.DoesNotContain(days, h => string.Equals(h.Name, absent, StringComparison.Ordinal));
        }
    }

    /// <summary>The patron saint of a municipality is found without regard to case.</summary>
    [Fact]
    public void PatronSaints_AreFoundByMunicipality()
    {
        Assert.Equal(new RpHolidayDto(new DateOnly(2027, 12, 7), "Sant'Ambrogio", 1m), RpPatronSaints.Find(" MILANO ", 2027));
        Assert.Null(RpPatronSaints.Find("Luino", 2027));
        Assert.Null(RpPatronSaints.Find(null, 2027));
    }

    /// <summary>A filter is read as an identifier or ignored; an invalid one is reported.</summary>
    [Fact]
    public void Filters_ReadIdentifiers()
    {
        var id = Guid.NewGuid();
        var failures = new List<FluentValidation.Results.ValidationFailure>();

        RpFilters.Uuid(failures, "employee_id", id.ToString());
        RpFilters.Uuid(failures, "employee_id", null);
        RpFilters.Uuid(failures, "employee_id", string.Empty);
        RpFilters.Uuid(failures, "employee_id", "nonsense");

        Assert.Equal(id, RpFilters.Id(id.ToString()));
        Assert.Null(RpFilters.Id("nonsense"));
        Assert.Null(RpFilters.Id(null));
        Assert.Equal("employee_id", Assert.Single(failures).PropertyName);
        Assert.Throws<ArgumentNullException>(() => RpFilters.Uuid(null!, "x", null));
    }

    private static RpLocalHoliday Local(string country, string? region, string? municipality, int month, int day, string name, Action<RpLocalHoliday>? adjust = null)
    {
        var holiday = new RpLocalHoliday
        {
            Country = country,
            RegionCode = region,
            Municipality = municipality,
            Month = month,
            Day = day,
            Name = name,
        };
        adjust?.Invoke(holiday);
        return holiday;
    }
}
