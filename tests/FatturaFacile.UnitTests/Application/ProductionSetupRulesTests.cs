// <copyright file="ProductionSetupRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.ProductionMasterData.Machines;
using FatturaFacile.Application.ProductionMasterData.WorkingCalendars;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Manufacturing;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The calendar resolution, telemetry keys and MES profile rules.</summary>
public sealed class ProductionSetupRulesTests
{
    [Fact]
    public void Advance_CrossesMidnight_AndSpreadsBreaks()
    {
        var resolver = Resolver(new ManufacturingCalendarShift { DayOfWeek = 1, ShiftCode = "N", StartTime = new(22, 0), EndTime = new(6, 0), BreakMinutes = 240 });

        // 240 net minutes over 480 clock minutes: 120 worked minutes take four hours.
        var done = resolver.Advance(new DateTime(2026, 3, 2, 21, 0, 0, DateTimeKind.Utc), 120m);

        Assert.Equal(new DateTime(2026, 3, 3, 1, 0, 0, DateTimeKind.Utc), done);
        Assert.Equal(240, resolver.Resolve(new(2026, 3, 2)).AvailableMinutes);
        Assert.Equal("holiday", resolver.Resolve(new(2026, 8, 1)).DayType);
    }

    [Fact]
    public void Advance_WithoutShifts_Fails() =>
        Assert.Throws<FieldRuleViolationException>(() => Resolver().Advance(new DateTime(2026, 3, 2, 0, 0, 0, DateTimeKind.Utc), 1m));

    [Fact]
    public void Resolve_MovesASkippedLocalTimeForward()
    {
        var calendar = new ManufacturingWorkingCalendar { Code = "Z", Timezone = "Europe/Zurich" };
        var shift = new ManufacturingCalendarShift { DayOfWeek = 7, ShiftCode = "S", StartTime = new(2, 30), EndTime = new(5, 0) };

        var day = new WorkingCalendarResolver(calendar, [shift], []).Resolve(new(2026, 3, 29));

        Assert.Equal(3, day.Shifts[0].StartAt.Hour);
    }

    [Fact]
    public void ItalianHolidays_IncludeThePatronSaint() =>
        Assert.True(ItalianHolidayCalendar.ForProvince("rm", 2026).ContainsKey(new DateOnly(2026, 6, 29)));

    [Fact]
    public void TelemetryKey_MatchesOnlyItsHash()
    {
        var hash = TelemetryKey.Hash("secret");

        Assert.True(TelemetryKey.Matches("secret", hash));
        Assert.False(TelemetryKey.Matches("other", hash));
        Assert.False(TelemetryKey.Matches("secret", hash: null));
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{"debounce_ms":0,"stale_after_s":5,"counter":{"rollover_modulus":null,"max_delta_per_sample":1},"oee_policy":{"version":1,"setup":"PlannedExcluded","gap":"CountAsDowntime"}}""", true)]
    [InlineData(/*lang=json,strict*/ """{"tag_roles":{"a":"Alarm"},"counter":{"rollover_modulus":2}}""", true)]
    [InlineData("[]", false)]
    [InlineData(/*lang=json,strict*/ """{"tag_roles":{"a":"Other"}}""", false)]
    [InlineData(/*lang=json,strict*/ """{"debounce_ms":-1}""", false)]
    [InlineData(/*lang=json,strict*/ """{"counter":{"other":1}}""", false)]
    [InlineData(/*lang=json,strict*/ """{"oee_policy":{"setup":1}}""", false)]
    public void MesProfile_AcceptsOnlyKnownValues(string json, bool valid)
    {
        using var document = JsonDocument.Parse(json);

        Assert.Equal(valid, MesProfileRules.IsValid(document.RootElement));
    }

    [Fact]
    public void MappingProfile_IsValid() =>
        new MapperConfiguration(cfg => cfg.AddProfile<ProductionMasterDataMappingProfile>(), NullLoggerFactory.Instance).AssertConfigurationIsValid();

    private static WorkingCalendarResolver Resolver(params ManufacturingCalendarShift[] shifts) =>
        new(new ManufacturingWorkingCalendar { Code = "C", Timezone = "UTC" }, shifts, []);
}
