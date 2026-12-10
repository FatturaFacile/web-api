// <copyright file="BillingPeriodsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.RecurringContracts;

namespace FatturaFacile.UnitTests.Application.RecurringContracts;

/// <summary>
/// The billing cycles of a recurring contract, with the month-end clamping of the legacy API.
/// </summary>
public sealed class BillingPeriodsTests
{
    [Theory]
    [InlineData(BillingFrequencies.Monthly, "2026-01-01", null, "2026-01-31", "2026-02-01")]
    [InlineData(BillingFrequencies.Monthly, "2026-01-31", null, "2026-02-27", "2026-02-28")]
    [InlineData(BillingFrequencies.Monthly, "2024-01-31", null, "2024-02-28", "2024-02-29")]
    [InlineData(BillingFrequencies.Quarterly, "2026-01-15", null, "2026-04-14", "2026-04-15")]
    [InlineData(BillingFrequencies.SemiAnnual, "2026-03-01", null, "2026-08-31", "2026-09-01")]
    [InlineData(BillingFrequencies.Annual, "2026-02-01", null, "2027-01-31", "2027-02-01")]
    [InlineData(BillingFrequencies.Annual, "2024-02-29", null, "2025-02-27", "2025-02-28")]
    [InlineData(BillingFrequencies.CustomDays, "2026-01-01", 10, "2026-01-10", "2026-01-11")]
    [InlineData(BillingFrequencies.CustomDays, "2026-01-01", null, "2026-01-30", "2026-01-31")]
    [InlineData(BillingFrequencies.CustomDays, "2026-01-01", 0, "2026-01-01", "2026-01-02")]
    [InlineData("weekly", "2026-01-10", null, "2026-02-09", "2026-02-10")]
    public void Advance_ClampsTheMonthEnds(string frequency, string start, int? customDays, string end, string next)
    {
        var period = BillingPeriods.Advance(DateOnly.Parse(start, System.Globalization.CultureInfo.InvariantCulture), frequency, customDays);

        Assert.Equal(DateOnly.Parse(start, System.Globalization.CultureInfo.InvariantCulture), period.Start);
        Assert.Equal(DateOnly.Parse(end, System.Globalization.CultureInfo.InvariantCulture), period.End);
        Assert.Equal(DateOnly.Parse(next, System.Globalization.CultureInfo.InvariantCulture), period.NextStart);
    }

    [Fact]
    public void Resolve_InAdvance_StartsOnTheNextBillingDate()
    {
        var contract = Contract(BillingTimings.InAdvance, new DateOnly(2026, 3, 1));

        var period = BillingPeriods.Resolve(contract);

        Assert.Equal(new DateOnly(2026, 3, 1), period.Start);
        Assert.Equal(new DateOnly(2026, 3, 31), period.End);
    }

    [Fact]
    public void Resolve_InArrears_StartsAtTheContractStart_WhenNothingWasBilled()
    {
        var contract = Contract(BillingTimings.InArrears, new DateOnly(2026, 3, 1));

        var period = BillingPeriods.Resolve(contract);

        Assert.Equal(new DateOnly(2026, 1, 1), period.Start);
        Assert.Equal(new DateOnly(2026, 1, 31), period.End);
    }

    [Fact]
    public void Resolve_InArrears_StartsTheDayAfterTheLastBilledCycle()
    {
        var contract = Contract(BillingTimings.InArrears, new DateOnly(2026, 3, 1));
        contract.RecordBilling(new DateOnly(2026, 1, 31), new DateOnly(2026, 3, 1));

        var period = BillingPeriods.Resolve(contract);

        Assert.Equal(new DateOnly(2026, 2, 1), period.Start);
        Assert.Equal(new DateOnly(2026, 2, 28), period.End);
        Assert.Equal(new DateOnly(2026, 3, 1), period.NextStart);
    }

    [Fact]
    public void IdempotencyKey_NamesTheContractAndTheCycle()
    {
        var id = Guid.NewGuid();
        var period = new BillingPeriod(new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), new DateOnly(2026, 4, 1));

        var key = BillingPeriods.IdempotencyKey(id, period);

        Assert.Equal($"contract:{id:D}:2026-03-01:2026-03-31", key);
    }

    private static RecurringContract Contract(string timing, DateOnly nextBilling)
    {
        var contract = new RecurringContract(Guid.NewGuid(), "CTR-1", "Title", "maintenance", new DateOnly(2026, 1, 1), "CHF");
        contract.SetBilling(BillingFrequencies.Monthly, customDays: null, timing, nextBilling);
        return contract;
    }
}
