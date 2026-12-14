// <copyright file="BillsPortfolioDomainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.BillsPortfolio;

namespace FatturaFacile.UnitTests.BillsPortfolio;

/// <summary>
/// The bills portfolio building blocks: effect types, the lifecycle state machine, stamp duty and the entities.
/// </summary>
public sealed class BillsPortfolioDomainTests
{
    private static readonly DateOnly Issued = new(2026, 3, 1);

    [Fact]
    public void Types_KnowTheirDirectionAndStampDuty()
    {
        Assert.Equal(EffectDirections.Payable, EffectTypes.DirectionOf(EffectTypes.PayableBill));
        Assert.Equal(EffectDirections.Receivable, EffectTypes.DirectionOf(EffectTypes.PromissoryNote));
        Assert.True(EffectTypes.IsCheck(EffectTypes.BankCheque));
        Assert.True(EffectTypes.IsCheck(EffectTypes.CashierCheque));
        Assert.False(EffectTypes.BearsStampDuty(EffectTypes.BankCheque));
        Assert.True(EffectTypes.BearsStampDuty(EffectTypes.AcceptedDraft));
        Assert.Equal(5, EffectTypes.All.Count);
        Assert.Equal(3, EffectTypes.Bills.Count);
    }

    [Theory]
    [InlineData(EffectStatuses.InPortfolio, EffectDirections.Receivable, 7)]
    [InlineData(EffectStatuses.Discounted, EffectDirections.Receivable, 4)]
    [InlineData(EffectStatuses.Unpaid, EffectDirections.Receivable, 3)]
    [InlineData(EffectStatuses.Protested, EffectDirections.Receivable, 2)]
    [InlineData(EffectStatuses.Collected, EffectDirections.Receivable, 0)]
    [InlineData(EffectStatuses.InPortfolio, EffectDirections.Payable, 3)]
    [InlineData(EffectStatuses.Protested, EffectDirections.Payable, 2)]
    [InlineData(EffectStatuses.Paid, EffectDirections.Payable, 0)]
    public void Statuses_AllowOnlyTheirMoves(string from, string direction, int moves) =>
        Assert.Equal(moves, EffectStatuses.AllowedFrom(from, direction).Count);

    [Theory]
    [InlineData("1000", "12", "100", "0", "12")]
    [InlineData("1000.50", "12", "100", "0", "13.20")]
    [InlineData("1000.50", "12", "0", "0", "12.01")]
    [InlineData("100", "11", "100", "2", "2")]
    [InlineData("0", "12", "100", "0", "0")]
    [InlineData("500", "0", "100", "0", "0")]
    public void StampDuty_IsComputedOnRoundedUpBlocks(string amount, string rate, string unit, string minimum, string expected) =>
        Assert.Equal(
            decimal.Parse(expected, CultureInfo.InvariantCulture),
            StampDutyCalculator.Expected(
                decimal.Parse(amount, CultureInfo.InvariantCulture),
                decimal.Parse(rate, CultureInfo.InvariantCulture),
                decimal.Parse(unit, CultureInfo.InvariantCulture),
                decimal.Parse(minimum, CultureInfo.InvariantCulture)));

    [Fact]
    public void StampDuty_IsAssessedAgainstTheDeclaredAmount()
    {
        Assert.Equal(StampStatuses.NotDue, StampDutyCalculator.Assess(0m, null));
        Assert.Equal(StampStatuses.Regular, StampDutyCalculator.Assess(12m, 12m));
        Assert.Equal(StampStatuses.Insufficient, StampDutyCalculator.Assess(12m, 11.99m));
        Assert.Equal(StampStatuses.Insufficient, StampDutyCalculator.Assess(12m, null));
        Assert.Equal(2m, StampDutyCalculator.Shortfall(12m, 10m));
        Assert.Equal(0m, StampDutyCalculator.Shortfall(12m, 15m));
        Assert.Equal(12m, StampDutyCalculator.Shortfall(12m, null));
    }

    [Fact]
    public void AccountRoles_AreFoundByName()
    {
        Assert.Equal("1300", PortfolioAccountRoles.Find(PortfolioAccountRoles.BillsInPortfolio)!.Code);
        Assert.Null(PortfolioAccountRoles.Find("nothing"));
        Assert.Equal(PortfolioAccountRoles.All.Count, PortfolioAccountRoles.All.Select(r => r.Role).Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void StampRules_ApplyOnlyWhileActiveAndValid()
    {
        var rule = new PortfolioStampRule("IT", EffectTypes.PromissoryNote);
        rule.SetValidity(Issued, Issued.AddDays(10), isActive: true, legalReference: null);

        Assert.True(rule.IsValidOn(Issued));
        Assert.False(rule.IsValidOn(Issued.AddDays(-1)));
        Assert.False(rule.IsValidOn(Issued.AddDays(11)));

        rule.SetValidity(validFrom: null, validTo: null, isActive: false, legalReference: null);
        Assert.False(rule.IsValidOn(Issued));
    }

    [Fact]
    public void Effects_KeepThePartyOfTheirDirectionAndTheirDetails()
    {
        var receivable = new PortfolioEffect("EF-2026-000001", EffectTypes.PromissoryNote, "A1", Issued, Issued.AddDays(30), 100m, "eur");
        var payable = new PortfolioEffect("EF-2026-000002", EffectTypes.PayableBill, "A2", Issued, Issued.AddDays(30), 100m, "EUR");
        var party = Guid.NewGuid();
        var details = new EffectDetails("Milano", "Banca", "12345", "54321", null, null, null, "Drawer", "Drawee", "Payee", 3, null, "note");

        receivable.SetParty(party);
        payable.SetParty(party);
        receivable.Describe(details);

        Assert.Equal((party, null, "EUR"), (receivable.CustomerId, receivable.SupplierId, receivable.Currency));
        Assert.Equal((null, party), (payable.CustomerId, payable.SupplierId));
        Assert.Equal(details, receivable.Details());
        Assert.True(receivable.IsEditable);
        Assert.Equal(StampStatuses.NotDue, receivable.StampDutyStatus);
    }
}
