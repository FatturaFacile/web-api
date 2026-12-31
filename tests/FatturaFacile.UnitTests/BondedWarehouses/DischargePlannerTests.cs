// <copyright file="DischargePlannerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.BondedWarehouses;

/// <summary>
/// Unit tests of the discharge planning, the proportional shares and the customs codes.
/// </summary>
public sealed class DischargePlannerTests
{
    /// <summary>FIFO takes the oldest lot first and the shares of a lot add up to its amounts.</summary>
    [Fact]
    public void Fifo_TakesTheOldestLotFirst()
    {
        var newer = Lot(new DateOnly(2030, 2, 1));
        var older = Lot(new DateOnly(2030, 1, 1));

        var parts = DischargePlanner.Fifo(BondedWarehouseVocabulary.Im4FreeCirculation, [newer, older], 4m);

        Assert.Equal([older, newer], parts.Select(p => p.Lot));
        Assert.Equal([3m, 1m], parts.Select(p => p.Quantity));
        Assert.Equal(100m, parts[0].ReleasedCustomsValue);
        Assert.Equal(33.33m, parts[1].ReleasedCustomsValue);
        Assert.Equal(parts[0].DutyAmount, parts[0].PaidDutyAmount);
        Assert.Equal(0m, parts[0].ExtinguishedDutyAmount);
        Assert.Equal(parts[0].DutyAmount + parts[0].VatAmount, parts[0].CguReleaseAmount);
    }

    /// <summary>A re-export extinguishes the debt and a usual handling creates none.</summary>
    [Fact]
    public void Specific_ExtinguishesOrKeepsTheDebt()
    {
        var lot = Lot(new DateOnly(2030, 1, 1));

        var export = Assert.Single(DischargePlanner.Specific("EX3_ReExport", [lot], [new DischargeAllocation(lot.Id, 3m, null)]));
        var handling = Assert.Single(DischargePlanner.Specific(BondedWarehouseVocabulary.UsualHandling, [lot], [new DischargeAllocation(lot.Id, 1m, 2m)]));

        Assert.Equal(10m, export.ExtinguishedDutyAmount);
        Assert.Equal(0m, export.PaidDutyAmount);
        Assert.Equal(30m, export.NetWeightKg);
        Assert.Equal(0m, handling.CguReleaseAmount);
        Assert.Equal(0m, handling.ExtinguishedDutyAmount);
        Assert.Equal(2m, handling.NetWeightKg);
    }

    /// <summary>Missing lots, quantities and weights are refused.</summary>
    [Fact]
    public void Planning_RefusesImpossibleDischarges()
    {
        var lot = Lot(new DateOnly(2030, 1, 1));

        _ = Assert.Throws<BusinessRuleViolationException>(() => DischargePlanner.Fifo("T1_Transit", [lot], 0m));
        _ = Assert.Throws<BusinessRuleViolationException>(() => DischargePlanner.Fifo("T1_Transit", [lot], 3.0001m));
        _ = Assert.Throws<BusinessRuleViolationException>(() => DischargePlanner.Specific("T1_Transit", [lot], []));
        _ = Assert.Throws<EntityNotFoundException>(() => DischargePlanner.Specific("T1_Transit", [lot], [new DischargeAllocation(Guid.NewGuid(), 1m, null)]));
        _ = Assert.Throws<BusinessRuleViolationException>(() => DischargePlanner.Specific("T1_Transit", [lot], [new DischargeAllocation(lot.Id, -1m, null)]));
        _ = Assert.Throws<BusinessRuleViolationException>(() => DischargePlanner.Specific("T1_Transit", [lot], [new DischargeAllocation(lot.Id, 1m, 99m)]));
        _ = Assert.Throws<BusinessRuleViolationException>(() => DischargePlanner.Specific(
            "T1_Transit",
            [lot],
            [new DischargeAllocation(lot.Id, 2m, null), new DischargeAllocation(lot.Id, 2m, null)]));
    }

    /// <summary>A lot named twice releases exactly what a single row would release.</summary>
    [Fact]
    public void Specific_ApportionsARepeatedLotAgainstWhatIsLeft()
    {
        var lot = Lot(new DateOnly(2030, 1, 1));

        var parts = DischargePlanner.Specific(
            "T1_Transit",
            [lot],
            [new DischargeAllocation(lot.Id, 1m, null), new DischargeAllocation(lot.Id, 2m, null)]);

        Assert.Equal(100m, parts.Sum(p => p.ReleasedCustomsValue));
        Assert.Equal(30m, parts.Sum(p => p.NetWeightKg));
        Assert.Equal(30m, parts.Sum(p => p.CguReleaseAmount));
    }

    /// <summary>Shares are zero without quantity, and the last share takes the rounding rest.</summary>
    [Fact]
    public void ProportionalShare_AddsUpToTheInitialAmount()
    {
        var first = ProportionalShare.Of(100m, 3m, 3m, 1m);
        var second = ProportionalShare.Of(100m, 3m, 2m, 1m);
        var third = ProportionalShare.Of(100m, 3m, 1m, 1m);

        Assert.Equal(100m, first + second + third);
        Assert.Equal(0m, ProportionalShare.Of(100m, 0m, 0m, 1m));
        Assert.Equal(0m, ProportionalShare.Of(100m, 3m, 3m, 0m));
    }

    /// <summary>MRN and TARIC formats.</summary>
    [Fact]
    public void CustomsCodes_ValidateFormats()
    {
        Assert.Equal("30IT12345678901234", CustomsCodes.NormalizeMrn(" 30it 12345678901234 "));
        Assert.True(CustomsCodes.IsValidMrn("30IT12345678901234"));
        Assert.False(CustomsCodes.IsValidMrn("30IT123"));
        Assert.True(CustomsCodes.IsValidTaric("73181500"));
        Assert.True(CustomsCodes.IsValidTaric("7318150010"));
        Assert.False(CustomsCodes.IsValidTaric("731815"));
    }

    private static BondedMrnLot Lot(DateOnly entry) => new()
    {
        EntryDate = entry,
        MrnNumber = "30IT12345678901234",
        InitialQuantity = 3m,
        RemainingQuantity = 3m,
        InitialNetWeightKg = 30m,
        RemainingNetWeightKg = 30m,
        CustomsStatisticalValue = 100m,
        SuspendedDutyAmount = 10m,
        SuspendedVatAmount = 20m,
        CguEngagedAmount = 30m,
    };
}
