// <copyright file="BillsPortfolioListDomainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.BillsPortfolio.Lists;
using FatturaFacile.Domain.BillsPortfolio;

namespace FatturaFacile.UnitTests.BillsPortfolio;

/// <summary>
/// The terms, entries and states of the bank presentation lists.
/// </summary>
public sealed class BillsPortfolioListDomainTests
{
    private static readonly DateOnly Presented = new(2026, 3, 1);

    private static ListTerms Terms => new(Presented, 6m, 80m, 2, 0.5m, 3m);

    [Theory]
    [InlineData(ListTypes.Discount, "EUR", "10000", 92, "153.33", "9793.67")]
    [InlineData(ListTypes.Discount, "CHF", "10000", 92, "151.23", "9795.77")]
    [InlineData(ListTypes.SubjectToCollection, "EUR", "8000", 92, "122.67", "7824.33")]
    public void Quote_FinancesTheNominalOrTheAdvance(string type, string currency, string exposure, int days, string interest, string net)
    {
        var quote = BillDiscountCalculator.Quote(type, 10000m, Presented.AddDays(90), currency, Terms);

        Assert.Equal(
            new EffectQuote(
                decimal.Parse(exposure, CultureInfo.InvariantCulture),
                days,
                decimal.Parse(interest, CultureInfo.InvariantCulture),
                53m,
                decimal.Parse(net, CultureInfo.InvariantCulture)),
            quote);
    }

    [Fact]
    public void Quote_OfUnfinancedListsOnlyChargesCommissions()
    {
        var after = BillDiscountCalculator.Quote(ListTypes.AfterCollection, 1000m, Presented.AddDays(10), "EUR", Terms);
        var deposit = BillDiscountCalculator.Quote(ListTypes.CheckDeposit, 1000m, Presented.AddDays(10), "EUR", Terms);

        Assert.Equal(new EffectQuote(0m, 12, 0m, 8m, 0m), after);
        Assert.Equal(new EffectQuote(0m, 2, 0m, 8m, 992m), deposit);
        Assert.Equal(Presented.AddDays(2), BillDiscountCalculator.ValueDate(Presented, 2));
        Assert.Equal(3, BillDiscountCalculator.BankDays(Presented, Presented.AddDays(-5), 3));
    }

    [Theory]
    [InlineData(ListTypes.Discount, EffectTypes.PromissoryNote, true)]
    [InlineData(ListTypes.Discount, EffectTypes.BankCheque, false)]
    [InlineData(ListTypes.AfterCollection, EffectTypes.PayableBill, false)]
    [InlineData(ListTypes.SubjectToCollection, EffectTypes.CashierCheque, true)]
    [InlineData(ListTypes.SubjectToCollection, EffectTypes.PayableBill, false)]
    [InlineData(ListTypes.CheckDeposit, EffectTypes.BankCheque, true)]
    [InlineData(ListTypes.CheckDeposit, EffectTypes.AcceptedDraft, false)]
    public void Lists_AcceptOnlyTheirInstruments(string list, string effect, bool accepted) =>
        Assert.Equal(accepted, ListTypes.Accepts(list, effect));

    [Theory]
    [InlineData(ListTypes.Discount, EffectStatuses.Discounted, "DS", true)]
    [InlineData(ListTypes.SubjectToCollection, EffectStatuses.SubjectToCollection, "SB", true)]
    [InlineData(ListTypes.AfterCollection, EffectStatuses.AfterCollection, "DI", false)]
    [InlineData(ListTypes.CheckDeposit, EffectStatuses.Deposited, "VA", false)]
    public void ListTypes_NameStatusPrefixAndCastelletto(string type, string status, string prefix, bool castelletto)
    {
        Assert.Equal(status, ListTypes.EffectStatusOf(type));
        Assert.Equal(prefix, ListTypes.NumberPrefix(type));
        Assert.Equal(castelletto, ListTypes.UsesCastelletto(type));
    }

    [Theory]
    [InlineData(0, CastellettoLights.Green)]
    [InlineData(69.9, CastellettoLights.Green)]
    [InlineData(70, CastellettoLights.Amber)]
    [InlineData(90, CastellettoLights.Red)]
    public void TrafficLight_FollowsTheUtilisation(double percentage, string light) =>
        Assert.Equal(light, CastellettoLights.ForPercentage(Math.Round((decimal)percentage, 8, MidpointRounding.ToEven)));

    [Fact]
    public void Percentage_IsZeroWithoutCeiling()
    {
        Assert.Equal(0m, CastellettoReader.Percentage(10m, 0m));
        Assert.Equal(33.3m, CastellettoReader.Percentage(100m, 300m));
    }

    [Theory]
    [InlineData(ListTypes.Discount)]
    [InlineData(ListTypes.SubjectToCollection)]
    [InlineData(ListTypes.AfterCollection)]
    [InlineData(ListTypes.CheckDeposit)]
    public void PresentationAndSettlement_AreBalanced(string type)
    {
        var exposure = string.Equals(type, ListTypes.Discount, StringComparison.Ordinal) ? 1000m : 800m;
        var deposit = string.Equals(type, ListTypes.CheckDeposit, StringComparison.Ordinal);
        var financed = ListTypes.UsesCastelletto(type);
        var interest = financed ? 10m : 0m;
        var totals = new ListTotals(1000m, financed ? exposure : 0m, interest, 5m, financed ? exposure - interest - 5m : 0m, 30m);

        var presentation = PortfolioPostingPlanner.Presentation(type, deposit ? 0m : 1000m, deposit ? 1000m : 0m, totals);
        var settlement = PortfolioPostingPlanner.ListSettlement(type, 1000m, totals.Exposure, 5m);

        Assert.Equal(presentation.Sum(l => l.Debit), presentation.Sum(l => l.Credit));
        Assert.Equal(settlement.Sum(l => l.Debit), settlement.Sum(l => l.Credit));
        Assert.NotEmpty(presentation);
        Assert.All(settlement, line => Assert.True(line.Debit > 0m || line.Credit > 0m));
    }

    [Fact]
    public void ReturnOfAnSbfEffect_TakesTheAdvanceBack()
    {
        var effect = new PortfolioEffect("EF-1", EffectTypes.PromissoryNote, "1", Presented, Presented.AddDays(30), 1000m, "EUR");
        effect.Present(EffectStatuses.SubjectToCollection, Guid.NewGuid());

        var lines = PortfolioPostingPlanner.Returned(effect, 0m, 0m, 0m, contingentRecorded: false, advance: 800m);

        Assert.Equal(lines.Sum(l => l.Debit), lines.Sum(l => l.Credit));
        Assert.Contains(lines, l => string.Equals(l.Account, PortfolioAccountRoles.SbfAdvances, StringComparison.Ordinal) && l.Debit == 800m);
        Assert.Contains(lines, l => string.Equals(l.Account, PortfolioPostingPlanner.Bank, StringComparison.Ordinal) && l.Credit == 800m);
    }

    [Fact]
    public void List_MovesThroughItsStates()
    {
        var list = new BillDiscountList(Guid.NewGuid(), 1, "VA-2026-0001", ListTypes.CheckDeposit, "EUR");
        list.Price(Terms, new ListTotals(10m, 0m, 0m, 1m, 9m, 2m), 1, Presented.AddDays(2), "note");
        Assert.Equal(ListStatuses.Draft, list.Status);

        list.Present(Guid.NewGuid());
        list.Settle(Guid.NewGuid(), Presented.AddDays(3));
        list.Close(Presented.AddDays(3));
        list.Discard();

        Assert.Equal((ListStatuses.Closed, Presented.AddDays(3), Presented.AddDays(3), true), (list.Status, list.CreditedAt!.Value, list.ClosedAt!.Value, list.Discarded));
    }

    [Fact]
    public void Effect_IsReservedAndFreed()
    {
        var effect = new PortfolioEffect("EF-1", EffectTypes.PromissoryNote, "1", Presented, Presented.AddDays(30), 10m, "EUR");
        var list = Guid.NewGuid();

        effect.Reserve(list);
        Assert.Equal(list, effect.CurrentListId);
        effect.Unreserve();
        Assert.Null(effect.CurrentListId);
    }
}
