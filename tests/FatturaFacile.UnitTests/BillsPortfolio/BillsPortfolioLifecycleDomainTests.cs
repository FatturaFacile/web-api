// <copyright file="BillsPortfolioLifecycleDomainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.BillsPortfolio.Forms;
using FatturaFacile.Domain.BillsPortfolio;

namespace FatturaFacile.UnitTests.BillsPortfolio;

/// <summary>
/// The moves, entries and words of the lifecycle of the effects.
/// </summary>
public sealed class BillsPortfolioLifecycleDomainTests
{
    private static readonly DateOnly Issued = new(2026, 3, 1);

    [Theory]
    [InlineData(EffectStatuses.InPortfolio, EffectStatuses.Deposited, EffectTypes.BankCheque, true)]
    [InlineData(EffectStatuses.InPortfolio, EffectStatuses.Deposited, EffectTypes.PromissoryNote, false)]
    [InlineData(EffectStatuses.InPortfolio, EffectStatuses.Renewed, EffectTypes.BankCheque, false)]
    [InlineData(EffectStatuses.InPortfolio, EffectStatuses.Discounted, EffectTypes.AcceptedDraft, true)]
    [InlineData(EffectStatuses.InPortfolio, EffectStatuses.Endorsed, EffectTypes.PayableBill, false)]
    [InlineData(EffectStatuses.Collected, EffectStatuses.Unpaid, EffectTypes.PromissoryNote, false)]
    public void Moves_FollowTheTypeOfTheInstrument(string from, string to, string type, bool allowed) =>
        Assert.Equal(allowed, EffectStatuses.CanMove(from, to, type));

    [Theory]
    [InlineData(RecoveryStatuses.Open, RecoveryStatuses.Recharged, true)]
    [InlineData(RecoveryStatuses.Recharged, RecoveryStatuses.Legal, true)]
    [InlineData(RecoveryStatuses.Legal, RecoveryStatuses.Closed, true)]
    [InlineData(RecoveryStatuses.Legal, RecoveryStatuses.Recharged, false)]
    [InlineData(RecoveryStatuses.Closed, RecoveryStatuses.Open, false)]
    public void Recovery_OnlyMovesForward(string from, string to, bool allowed) => Assert.Equal(allowed, RecoveryStatuses.CanMove(from, to));

    [Fact]
    public void Kinds_NameTheStatusAndTheCreditBlock()
    {
        Assert.Equal(EffectStatuses.Recalled, DossierKinds.StatusOf(DossierKinds.Recall));
        Assert.Equal(EffectStatuses.Unpaid, DossierKinds.StatusOf(DossierKinds.Unpaid));
        Assert.Equal(EffectStatuses.Protested, DossierKinds.StatusOf(DossierKinds.Protest));
        Assert.False(DossierKinds.BlocksCredit(DossierKinds.Recall));
        Assert.True(DossierKinds.BlocksCredit(DossierKinds.Unpaid));
        Assert.True(EffectStatuses.IsWithBank(EffectStatuses.Deposited));
        Assert.True(EffectStatuses.IsException(EffectStatuses.Protested));
        Assert.False(EffectStatuses.IsException(EffectStatuses.Recalled));
    }

    [Theory]
    [InlineData(EffectStatuses.Endorsed)]
    [InlineData(EffectStatuses.Discounted)]
    [InlineData(EffectStatuses.SubjectToCollection)]
    [InlineData(EffectStatuses.AfterCollection)]
    [InlineData(EffectStatuses.Deposited)]
    [InlineData(EffectStatuses.Unpaid)]
    public void Returns_AlwaysBalance(string status)
    {
        var effect = Effect(EffectTypes.PromissoryNote);
        effect.MarkReturned(status);

        AssertBalanced(PortfolioPostingPlanner.Returned(effect, 10m, 20m, 5m, contingentRecorded: true));
    }

    [Fact]
    public void OtherEntries_Balance()
    {
        var note = Effect(EffectTypes.PromissoryNote);
        var payable = Effect(EffectTypes.PayableBill);
        var successor = Effect(EffectTypes.PromissoryNote);

        AssertBalanced(PortfolioPostingPlanner.Endorsement(note));
        AssertBalanced(PortfolioPostingPlanner.EndorsedCollected(note));
        AssertBalanced(PortfolioPostingPlanner.DirectSettlement(note));
        AssertBalanced(PortfolioPostingPlanner.DirectSettlement(payable));
        AssertBalanced(PortfolioPostingPlanner.Recovery(note, 110m));
        AssertBalanced(PortfolioPostingPlanner.Recovery(payable, 100m));
        AssertBalanced(PortfolioPostingPlanner.Renewal(note, successor, 3m, 0m));
        AssertBalanced(PortfolioPostingPlanner.Returned(payable, 1m, 2m, 3m, contingentRecorded: false));
        Assert.Empty(PortfolioPostingPlanner.Returned(payable, 0m, 0m, 0m, contingentRecorded: false));
    }

    [Theory]
    [InlineData("it", 0, "zero/00")]
    [InlineData("it", 1288.5, "milleduecentottantotto/50")]
    [InlineData("it", 2_000_021, "due milioni ventuno/00")]
    [InlineData("de", 1, "eins/00")]
    [InlineData("de", 101_021, "einhunderteintausendeinundzwanzig/00")]
    [InlineData("de", 2_000_000, "zwei Millionen/00")]
    [InlineData("fr", 71, "septante et un/00")]
    [InlineData("fr", 280, "deux cent quatre-vingts/00")]
    [InlineData("fr", 80_000, "quatre-vingt mille/00")]
    [InlineData("en", 1200.07, "one thousand two hundred/07")]
    [InlineData("en", 1_000_000_045, "one billion forty-five/00")]
    public void Amounts_AreSpelled(string language, double amount, string words) =>
        Assert.Equal(words, AmountInWords.Of(Math.Round((decimal)amount, 8, MidpointRounding.ToEven), language));

    private static PortfolioEffect Effect(string type) => new("EF-2026-000001", type, "N-1", Issued, Issued.AddDays(30), 100m, "EUR");

    private static void AssertBalanced(IReadOnlyList<PortfolioLine> lines)
    {
        Assert.NotEmpty(lines);
        Assert.Equal(lines.Sum(l => l.Debit), lines.Sum(l => l.Credit));
    }
}
