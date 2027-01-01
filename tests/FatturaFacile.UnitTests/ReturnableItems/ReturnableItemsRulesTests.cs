// <copyright file="ReturnableItemsRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.UnitTests.ReturnableItems;

/// <summary>
/// Rules of the returnable transport items.
/// </summary>
public sealed class ReturnableItemsRulesTests
{
    private static readonly DateOnly s_day = new(2027, 1, 10);

    /// <summary>Only the days past free, grace and billed days are billable.</summary>
    /// <param name="held">The days held.</param>
    /// <param name="billed">The days already billed.</param>
    /// <param name="expected">The billable days.</param>
    [Theory]
    [InlineData(10, 0, 0)]
    [InlineData(12, 0, 0)]
    [InlineData(20, 0, 8)]
    [InlineData(20, 5, 3)]
    [InlineData(20, 9, 0)]
    public void BillableDays_SubtractsFreeGraceAndBilled(int held, int billed, int expected) =>
        Assert.Equal(expected, DemurrageMath.BillableDays(held, freeDays: 10, graceDays: 2, billed));

    /// <summary>Amounts are rounded to cents and days never go negative.</summary>
    [Fact]
    public void Amount_RoundsToCents()
    {
        Assert.Equal(2.35m, DemurrageMath.Amount(3m, 5, 0.1567m));
        Assert.Equal(0, DemurrageMath.DaysHeld(s_day, s_day.AddDays(-3)));
        Assert.True(DemurrageMath.BuyoutDue(31, 30));
        Assert.False(DemurrageMath.BuyoutDue(31, thresholdDays: null));
    }

    /// <summary>The rule of the counterparty and type wins over the broader ones; without rules the type applies.</summary>
    [Fact]
    public void Resolve_PicksTheMostSpecificRule()
    {
        var type = new RtiContainerType { DefaultFreeDays = 30, DefaultDailyDemurrageRate = 1m, ReplacementValue = 50m, Currency = "CHF" };
        var party = Guid.NewGuid();
        RtiDemurrageRule[] rules =
        [
            new() { CounterpartyType = "customer", FreeDays = 20, DailyDemurrageRate = 2m, IsActive = true },
            new() { CounterpartyType = "customer", CounterpartyId = party, ContainerTypeId = type.Id, FreeDays = 5, DailyDemurrageRate = 3m, IsActive = true },
        ];

        var own = DemurrageRuleResolver.Resolve(rules, type, "customer", party, s_day);
        var other = DemurrageRuleResolver.Resolve(rules, type, "customer", Guid.NewGuid(), s_day);
        var carrier = DemurrageRuleResolver.Resolve(rules, type, "carrier", party, s_day);

        Assert.Equal(5, own.FreeDays);
        Assert.Equal(20, other.FreeDays);
        Assert.Equal(30, carrier.FreeDays);
        Assert.Equal("container_type_default", carrier.Source);
        Assert.Equal(50m, own.ReplacementPrice);
    }

    /// <summary>A unit cannot jump to a status its current one does not allow.</summary>
    [Fact]
    public void MoveTo_RefusesAForbiddenTransition()
    {
        var unit = new RtiSerializedUnit { SerialNumber = "S-1", Status = RtiVocabulary.Scrapped };

        var error = Assert.Throws<BusinessRuleViolationException>(() => UnitLifecycle.MoveTo(unit, RtiVocabulary.AvailableClean));

        Assert.Equal("rti.INVALID_UNIT_TRANSITION", error.Code);
        Assert.True(UnitLifecycle.CanTransition(RtiVocabulary.AtCustomer, RtiVocabulary.ReturnedPendingSanitation));
        Assert.True(RtiVocabulary.BlocksDispatch(RtiVocabulary.Maintenance));
        Assert.False(RtiVocabulary.IsOutside(RtiVocabulary.AvailableClean));
        Assert.True(RtiVocabulary.IsInspection(RtiVocabulary.AdrInspection5Years));
    }

    /// <summary>Residues restrict the next load.</summary>
    /// <param name="residue">The residue.</param>
    /// <param name="next">The next load.</param>
    /// <param name="food">Whether the next load is food.</param>
    /// <param name="expected">The reason.</param>
    [Theory]
    [InlineData(null, "3", false, null)]
    [InlineData("3", "3", false, null)]
    [InlineData("3", "8", false, "HAZARD_CLASS_INCOMPATIBLE")]
    [InlineData("3", "3", true, "FOOD_AFTER_NON_FOOD")]
    public void Incompatibility_DependsOnTheResidue(string? residue, string next, bool food, string? expected) =>
        Assert.Equal(expected, ContaminationPolicy.Incompatibility(residue, [], next, [], food));

    /// <summary>An allergen residue asks for the same allergen or a decontamination.</summary>
    [Fact]
    public void Incompatibility_RefusesAnAllergenResidue()
    {
        Assert.Equal("ALLERGEN_RESIDUE", ContaminationPolicy.Incompatibility(residueHazard: null, ["MILK"], newHazard: null, [], newIsFoodContact: true));
        Assert.Null(ContaminationPolicy.Incompatibility(residueHazard: null, ["MILK"], newHazard: null, ["milk"], newIsFoodContact: true));
    }
}
