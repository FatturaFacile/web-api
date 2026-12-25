// <copyright file="ConsolidationFixedRatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

/// <summary>Tests of the rates a group fixes for a period end and their use in the translation.</summary>
public sealed class ConsolidationFixedRatesTests
{
    private static readonly DateOnly YearStart = new(2026, 1, 1);
    private static readonly DateOnly PeriodEnd = new(2026, 1, 31);

    private readonly ConsolidationRunFixtures _f = new();

    [Fact]
    public async Task FixedRates_WinOverThePublishedOnes()
    {
        var rows = new[] { Rate("closing", 1.1m), Rate("average", 1.2m), Rate("historical", 1.3m) };

        var result = await _f.Rates.TranslationAsync("CHF", "EUR", YearStart, PeriodEnd, rows, default);

        Assert.Equal((1.1m, 1.2m, 1.3m), (result.Closing, result.Average, result.Historical));
    }

    [Fact]
    public async Task AFixedClosingRate_StandsForTheAverage_WhenNothingIsPublished()
    {
        var result = await _f.Rates.TranslationAsync("CHF", "EUR", YearStart, PeriodEnd, [Rate("closing", 1.1m)], default);

        Assert.Equal((1.1m, 1.1m, null), (result.Closing, result.Average, result.Historical));
    }

    [Fact]
    public async Task SameCurrency_NeedsNoRate_AndAMissingOneRefuses()
    {
        var same = await _f.Rates.TranslationAsync("EUR", "eur", YearStart, PeriodEnd, [], default);

        _ = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _f.Rates.TranslationAsync("CHF", "EUR", YearStart, PeriodEnd, [], default));
        Assert.Equal((1m, 1m), (same.Closing, same.Average));
    }

    [Fact]
    public async Task Loader_UsesTheRatesOfThePeriodEnd_ForTheMember()
    {
        var group = _f.Harness.AddGroup();
        group.AssignTenant(_f.Harness.Parent.Id);
        _ = _f.Harness.AddMember(group, _f.Harness.Subsidiary);
        _f.SetLedger(_f.Harness.Subsidiary, "CHF", ConsolidationRunFixtures.Balance("3000", LedgerAccountTypes.Equity, -100m));
        _f.PeriodRates.Items.Add(Rate("closing", 1.1m));
        _f.PeriodRates.Items.Add(Rate("historical", 1.3m));
        _f.PeriodRates.Items.Add(new IntercompanyPeriodRate { Currency = "CHF", GroupCurrency = "EUR", RateType = "average", PeriodEnd = new DateOnly(2026, 2, 28), Rate = 9m });

        var inputs = await _f.Loader.LoadAsync(group, _f.Period.Id, default);

        var member = Assert.Single(inputs.Members);
        Assert.Equal((1.1m, 1.1m, 1.3m), (member.ClosingRate, member.AverageRate, member.HistoricalRate));
    }

    private static IntercompanyPeriodRate Rate(string type, decimal value) =>
        new() { Currency = "CHF", GroupCurrency = "EUR", RateType = type, PeriodEnd = PeriodEnd, Rate = value };
}
