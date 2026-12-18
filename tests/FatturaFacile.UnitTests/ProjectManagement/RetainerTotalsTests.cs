// <copyright file="RetainerTotalsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Retainer;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>The figures of the prepaid retainer of a contract.</summary>
public sealed class RetainerTotalsTests
{
    /// <summary>A bank of hours adds the top-ups to the allowance and takes the burned hours away.</summary>
    [Fact]
    public void Hours_AreAllowancePlusTopUpsLessConsumption()
    {
        var contract = new PrjBillingContract { PrepaidHoursAllowance = 100m, LowBalanceAlertThresholdPercent = 10m };

        var totals = RetainerTotals.Of(contract, [TopUp(50m, 5000m), Use(60m, 6000m)]);

        Assert.True(totals.ByHours);
        Assert.Equal((150m, 90m, 60m, false), (totals.TotalHours, totals.RemainingHours, totals.Percent, totals.IsLow));
        var dto = totals.ToDto(contract);
        Assert.Equal("hours", dto.Unit);
        Assert.Equal((100m, 50m, 60m, 90m), (dto.AllowanceHours, dto.ToppedUpHours, dto.ConsumedHours, dto.RemainingHours));
        Assert.Equal((5000m, 6000m, 10m, false), (dto.ToppedUpAmount, dto.ConsumedAmount, dto.LowBalanceThresholdPercent, dto.IsLowBalance));
    }

    /// <summary>The balance is low once it falls to the threshold.</summary>
    [Fact]
    public void Balance_IsLowAtTheThreshold()
    {
        var contract = new PrjBillingContract { PrepaidHoursAllowance = 100m, LowBalanceAlertThresholdPercent = 10m };

        var low = RetainerTotals.Of(contract, [Use(90m, 0m)]);
        var above = RetainerTotals.Of(contract, [Use(89m, 0m)]);

        Assert.True(low.IsLow);
        Assert.Equal(10m, low.Percent);
        Assert.False(above.IsLow);
    }

    /// <summary>A bank of amount is counted in amount.</summary>
    [Fact]
    public void Amount_IsCountedWhenNoHoursWerePrepaid()
    {
        var contract = new PrjBillingContract { PrepaidAmountAllowance = 1000m, LowBalanceAlertThresholdPercent = 10m };

        var totals = RetainerTotals.Of(contract, [Use(5m, 600m)]);

        Assert.False(totals.ByHours);
        Assert.Equal((400m, 40m, false), (totals.RemainingAmount, totals.Percent, totals.IsLow));
        Assert.Equal("amount", totals.ToDto(contract).Unit);
    }

    /// <summary>A contract without allowance has an empty bank that is never low.</summary>
    [Fact]
    public void EmptyBank_IsNeverLow()
    {
        var totals = RetainerTotals.Of(new PrjBillingContract(), []);

        Assert.Equal((0m, false), (totals.Percent, totals.IsLow));
    }

    /// <summary>The arguments are checked.</summary>
    [Fact]
    public void Arguments_AreChecked()
    {
        Assert.Throws<ArgumentNullException>(() => RetainerTotals.Of(null!, []));
        Assert.Throws<ArgumentNullException>(() => RetainerTotals.Of(new PrjBillingContract(), null!));
        Assert.Throws<ArgumentNullException>(() => RetainerTotals.Of(new PrjBillingContract(), []).ToDto(null!));
    }

    private static PrjRetainerLedgerEntry TopUp(decimal hours, decimal amount) =>
        new() { EntryType = PrjBillingVocabulary.RetainerTopUp, Hours = hours, Amount = amount };

    private static PrjRetainerLedgerEntry Use(decimal hours, decimal amount) =>
        new() { EntryType = PrjBillingVocabulary.RetainerConsumption, Hours = hours, Amount = amount };
}
