// <copyright file="TravelExpenseSettlementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Travel;
using FatturaFacile.Domain.Travel;
using FluentValidation.Results;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The per-diem arithmetic, validators, errors and presentation of travel expense part 3.</summary>
public sealed class TravelExpenseSettlementTests
{
    private static readonly DateOnly Monday = new(2027, 6, 14);

    /// <summary>A single day counts the hours between departure and return, never below zero.</summary>
    [Fact]
    public void HoursPerDay_OfASingleDay_CountsTheTimesOfTheTrip()
    {
        Assert.Equal(8.33m, TravelPerDiemCalculator.HoursPerDay(Monday, Monday, "07:00", "15:20").Single().Value);
        Assert.Equal(24m, TravelPerDiemCalculator.HoursPerDay(Monday, Monday, null, null).Single().Value);
        Assert.Equal(0m, TravelPerDiemCalculator.HoursPerDay(Monday, Monday, "18:00", "09:00").Single().Value);
        Assert.Equal(24m, TravelPerDiemCalculator.HoursPerDay(Monday, Monday, "bad", "7:00").Single().Value);
    }

    /// <summary>The first day counts from departure, the last day to return and the days between are whole.</summary>
    [Fact]
    public void HoursPerDay_OfSeveralDays_SplitsTheFirstAndTheLastDay()
    {
        var days = TravelPerDiemCalculator.HoursPerDay(Monday, Monday.AddDays(2), "20:00", "10:30");

        Assert.Equal([Monday, Monday.AddDays(1), Monday.AddDays(2)], days.Select(d => d.Key));
        Assert.Equal([4m, 24m, 10.5m], days.Select(d => d.Value));
        Assert.Equal([24m, 24m], TravelPerDiemCalculator.HoursPerDay(Monday, Monday.AddDays(1), null, null).Select(d => d.Value));
    }

    /// <summary>A day counts in full, in half or not at all by the thresholds of the rate.</summary>
    [Fact]
    public void DayFactor_FollowsTheThresholds()
    {
        var rate = Rate();

        Assert.Equal(1m, TravelPerDiemCalculator.DayFactor(rate, 12m));
        Assert.Equal(1m, TravelPerDiemCalculator.DayFactor(rate, 24m));
        Assert.Equal(0.5m, TravelPerDiemCalculator.DayFactor(rate, 11.99m));
        Assert.Equal(0.5m, TravelPerDiemCalculator.DayFactor(rate, 8m));
        Assert.Equal(0m, TravelPerDiemCalculator.DayFactor(rate, 7.99m));
    }

    /// <summary>The meals and the lodging provided are deducted, a meal once or each, up to the whole allowance.</summary>
    [Fact]
    public void DeductionPercent_AddsTheProvidedMealsAndLodging()
    {
        var once = Rate();
        var each = Rate();
        each.DeductEachMeal = true;

        Assert.Equal(0m, TravelPerDiemCalculator.DeductionPercent(once, TravelProvidedMeals.None));
        Assert.Equal(10m, TravelPerDiemCalculator.DeductionPercent(once, new(Breakfast: true, Lunch: false, Dinner: false, Lodging: false)));
        Assert.Equal(20m, TravelPerDiemCalculator.DeductionPercent(once, new(Breakfast: false, Lunch: true, Dinner: true, Lodging: false)));
        Assert.Equal(40m, TravelPerDiemCalculator.DeductionPercent(each, new(Breakfast: false, Lunch: true, Dinner: true, Lodging: false)));
        Assert.Equal(30m, TravelPerDiemCalculator.DeductionPercent(each, new(Breakfast: false, Lunch: false, Dinner: false, Lodging: true)));
        Assert.Equal(100m, TravelPerDiemCalculator.DeductionPercent(each, new(Breakfast: true, Lunch: true, Dinner: true, Lodging: true)));
    }

    /// <summary>The deductions reduce the allowance and the tax-free threshold with the same proportion.</summary>
    [Fact]
    public void CalculateDay_ReducesTheTaxFreeThreshold()
    {
        var rate = Rate();

        var full = TravelPerDiemCalculator.CalculateDay(rate, 14m, TravelProvidedMeals.None);
        var deducted = TravelPerDiemCalculator.CalculateDay(rate, 14m, new(Breakfast: false, Lunch: true, Dinner: false, Lodging: true));
        var half = TravelPerDiemCalculator.CalculateDay(rate, 9m, TravelProvidedMeals.None);
        var none = TravelPerDiemCalculator.CalculateDay(rate, 3m, TravelProvidedMeals.None);

        Assert.Equal(new TravelPerDiemLine(14m, 1m, 100m, 0m, 100m, 60m, 40m), full);
        Assert.Equal(new TravelPerDiemLine(14m, 1m, 100m, 50m, 50m, 30m, 20m), deducted);
        Assert.Equal(new TravelPerDiemLine(9m, 0.5m, 50m, 0m, 50m, 30m, 20m), half);
        Assert.Equal(new TravelPerDiemLine(3m, 0m, 0m, 0m, 0m, 0m, 0m), none);
    }

    /// <summary>A rate without a tax-free threshold is entirely tax free.</summary>
    [Fact]
    public void CalculateDay_WithoutAThreshold_IsEntirelyTaxFree()
    {
        var rate = Rate();
        rate.TaxFreeDailyAmount = null;

        var line = TravelPerDiemCalculator.CalculateDay(rate, 14m, new(Breakfast: true, Lunch: false, Dinner: false, Lodging: false));

        Assert.Equal(90m, line.Amount);
        Assert.Equal(90m, line.TaxFreeAmount);
        Assert.Equal(0m, line.TaxableAmount);
    }

    /// <summary>The calculator refuses a missing rate or meals.</summary>
    [Fact]
    public void Calculator_RefusesMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => TravelPerDiemCalculator.DayFactor(null!, 1m));
        Assert.Throws<ArgumentNullException>(() => TravelPerDiemCalculator.DeductionPercent(null!, TravelProvidedMeals.None));
        Assert.Throws<ArgumentNullException>(() => TravelPerDiemCalculator.DeductionPercent(Rate(), null!));
        Assert.Throws<ArgumentNullException>(() => TravelPerDiemCalculator.CalculateDay(null!, 1m, TravelProvidedMeals.None));
    }

    /// <summary>The scope is domestic when the destination is the country of the jurisdiction.</summary>
    [Fact]
    public void Scope_IsDomesticForTheCountryOfTheJurisdiction()
    {
        Assert.Equal(TravelRateScopes.Domestic, TravelPerDiemService.ScopeOf(new TravelTrip { DestinationCountry = "it", RateJurisdiction = "IT" }));
        Assert.Equal(TravelRateScopes.Abroad, TravelPerDiemService.ScopeOf(new TravelTrip { DestinationCountry = "DE", RateJurisdiction = "IT" }));
        Assert.Throws<ArgumentNullException>(() => TravelPerDiemService.ScopeOf(null!));
    }

    /// <summary>A rejection needs a reason of at most 2000 characters.</summary>
    [Fact]
    public void RejectValidator_NeedsAReason()
    {
        var validator = new RejectTripCommandValidator();

        Assert.Equal(["reason"], Fields(validator.Validate(new RejectTripCommand(Guid.NewGuid(), null))));
        Assert.Equal(["reason"], Fields(validator.Validate(new RejectTripCommand(Guid.NewGuid(), "  "))));
        Assert.Equal(["reason"], Fields(validator.Validate(new RejectTripCommand(Guid.NewGuid(), new string('r', 2001)))));
        Assert.True(validator.Validate(new RejectTripCommand(Guid.NewGuid(), new string('r', 2000))).IsValid);
    }

    /// <summary>The per-diem days are optional, at most 366, each with a distinct day.</summary>
    [Fact]
    public void PerDiemValidator_ChecksTheDays()
    {
        var validator = new CalculatePerDiemCommandValidator();
        var many = Enumerable.Range(0, 367).Select(i => new TravelPerDiemDayInput(Monday.AddDays(i), null, null, null, null)).ToList();

        Assert.True(validator.Validate(new CalculatePerDiemCommand(Guid.NewGuid(), null)).IsValid);
        Assert.True(validator.Validate(new CalculatePerDiemCommand(Guid.NewGuid(), [])).IsValid);
        Assert.True(validator.Validate(new CalculatePerDiemCommand(Guid.NewGuid(), [new(Monday, true, false, null, null), new(Monday.AddDays(1), null, null, null, null)])).IsValid);
        Assert.Equal(["days.0.day"], Fields(validator.Validate(new CalculatePerDiemCommand(Guid.NewGuid(), [new(null, null, null, null, null)]))));
        Assert.Equal(["days.1.day"], Fields(validator.Validate(new CalculatePerDiemCommand(Guid.NewGuid(), [new(Monday, null, null, null, null), new(Monday, null, null, null, null)]))));
        Assert.Equal(["days"], Fields(validator.Validate(new CalculatePerDiemCommand(Guid.NewGuid(), many))));
    }

    /// <summary>The business errors of the settlement name their field and carry their values.</summary>
    [Fact]
    public void Errors_NameTheirFieldAndParameters()
    {
        Assert.Equal(("travel_trip_submit_only_draft", "status"), (TravelErrors.SubmitOnlyDraft().Code, TravelErrors.SubmitOnlyDraft().Field));
        Assert.Equal("start_date", TravelErrors.OverlapsAnother().Field);
        Assert.Equal("travel_trip_reconcile_only_completed", TravelErrors.ReconcileOnlyCompleted().Code);
        Assert.Equal("travel_per_diem_day_outside_trip", TravelErrors.PerDiemDayOutsideTrip().Code);

        var pending = TravelErrors.PendingExpenses(2);
        Assert.Equal("expenses", pending.Field);
        Assert.Equal(2, pending.Parameters["count"]);
        Assert.Contains("2 linked", pending.Message, StringComparison.Ordinal);

        var missing = TravelErrors.PerDiemRateMissing("IT", 2027);
        Assert.Equal("rate", missing.Field);
        Assert.Equal(2027, missing.Parameters["year"]);
        Assert.Contains("IT in 2027", missing.Message, StringComparison.Ordinal);

        var mismatch = TravelErrors.PerDiemCurrencyMismatch("EUR", "CHF");
        Assert.Equal("currency", mismatch.Field);
        Assert.Equal("CHF", mismatch.Parameters["trip"]);
    }

    /// <summary>The per-diem days are sorted, mapped and totalled, and the detail of a trip carries them.</summary>
    [Fact]
    public void Presenter_TotalsThePerDiemDays()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<TravelMappingProfile>(), NullLoggerFactory.Instance);
        var presenter = new TravelTripPresenter(configuration.CreateMapper(), new KnownUserDirectory());
        var trip = new TravelTrip { UserId = Guid.NewGuid(), Currency = "CHF" };
        TravelPerDiemDay[] days =
        [
            new() { Day = Monday.AddDays(1), HoursAway = 24m, DayFactor = 1m, LodgingProvided = true, Currency = "CHF", GrossAmount = 100m, DeductionAmount = 30m, Amount = 70m, TaxFreeAmount = 40m, TaxableAmount = 30m },
            new() { Day = Monday, HoursAway = 10m, DayFactor = 0.5m, BreakfastProvided = true, LunchProvided = true, DinnerProvided = true, Currency = "CHF", GrossAmount = 50m, Amount = 50m, TaxFreeAmount = 50m },
        ];

        var result = presenter.PresentPerDiem(trip, days);

        Assert.Equal([Monday, Monday.AddDays(1)], result.Days.Select(d => d.Day));
        Assert.True(result.Days[1].LodgingProvided);
        Assert.True(result.Days[0].DinnerProvided);
        Assert.Equal(new TravelPerDiemTotalsDto(120m, 90m, 30m, "CHF"), result.Totals);
        Assert.Equal(0m, presenter.PresentPerDiem(trip, []).Totals.Amount);

        var detail = presenter.PresentDetail(trip, new Dictionary<Guid, string>(), [], [], days);
        Assert.Equal(2, detail.PerDiemDays!.Count);
        Assert.Empty(presenter.PresentDetail(trip, new Dictionary<Guid, string>(), [], []).PerDiemDays!);
        Assert.Throws<ArgumentNullException>(() => presenter.PresentPerDiem(null!, days));
        Assert.Throws<ArgumentNullException>(() => presenter.PresentPerDiem(trip, null!));
    }

    private static TravelPerDiemRate Rate() => new()
    {
        DailyAmount = 100m,
        TaxFreeDailyAmount = 60m,
        LodgingDeductionPercent = 30m,
        BreakfastDeductionPercent = 10m,
        MealDeductionPercent = 20m,
        DeductEachMeal = false,
        HalfDayMinHours = 8,
        FullDayMinHours = 12,
    };

    private static IReadOnlyList<string> Fields(ValidationResult result) =>
        [.. result.Errors.Select(x => x.PropertyName).Distinct(StringComparer.Ordinal)];
}
