// <copyright file="TrialBalanceCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class TrialBalanceCalculatorTests
{
    private static readonly DateOnly From = new(2026, 1, 1);
    private static readonly DateOnly To = new(2026, 12, 31);
    private static readonly PresentationScale Euro = PresentationScale.None("EUR");

    private readonly Guid _cash = Guid.NewGuid();
    private readonly Guid _sales = Guid.NewGuid();
    private readonly Guid _idle = Guid.NewGuid();

    [Fact]
    public void Build_AddsThePeriodToTheOpeningBalanceAndSplitsItBySide()
    {
        var opening = new[] { Move(_cash, "1100", 100m, 0m), Move(_sales, "4000", 0m, 30m) };
        var period = new[] { Move(_cash, "1100", 50m, 20m), Move(_sales, "4000", 0m, 200m) };

        var section = TrialBalanceCalculator.Build(From, To, opening, period, twoColumns: false, Euro);

        Assert.Equal(("2026-01-01", "2026-12-31"), (section.From, section.To));
        Assert.Equal(["1100", "4000"], section.Rows.Select(r => r.AccountCode));
        Assert.Equal(("50.0000", "20.0000", "130.0000", "0.0000"), (section.Rows[0].Debit, section.Rows[0].Credit, section.Rows[0].BalanceDebit, section.Rows[0].BalanceCredit));
        Assert.Equal(("0.0000", "200.0000", "0.0000", "230.0000"), (section.Rows[1].Debit, section.Rows[1].Credit, section.Rows[1].BalanceDebit, section.Rows[1].BalanceCredit));
        Assert.Equal(("50.0000", "220.0000", "130.0000", "230.0000"), (section.Totals.Debit, section.Totals.Credit, section.Totals.BalanceDebit, section.Totals.BalanceCredit));
    }

    [Fact]
    public void Build_TwoColumnsShowOnlyTheBalances()
    {
        var section = TrialBalanceCalculator.Build(From, To, [], [Move(_cash, "1100", 50m, 20m)], twoColumns: true, Euro);

        var row = Assert.Single(section.Rows);
        Assert.Null(row.Debit);
        Assert.Null(row.Credit);
        Assert.Equal("30.0000", row.BalanceDebit);
        Assert.Null(section.Totals.Debit);
        Assert.Null(section.Totals.Credit);
        Assert.Equal("30.0000", section.Totals.BalanceDebit);
    }

    [Fact]
    public void Build_SkipsAnAccountWithoutMovementThatIsSettled()
    {
        var opening = new[] { Move(_idle, "9000", 10m, 10m), Move(_cash, "1100", 5m, 0m) };

        var section = TrialBalanceCalculator.Build(From, To, opening, [], twoColumns: false, Euro);

        Assert.Equal(["1100"], section.Rows.Select(r => r.AccountCode));
    }

    [Fact]
    public void Build_KeepsAnAccountWithMovementEvenWhenItsBalanceIsZero()
    {
        var section = TrialBalanceCalculator.Build(From, To, [], [Move(_idle, "9000", 10m, 10m)], twoColumns: false, Euro);

        Assert.Equal("0.0000", Assert.Single(section.Rows).BalanceDebit);
    }

    [Fact]
    public void Build_TranslatesIntoThePresentationCurrency()
    {
        var scale = new PresentationScale("EUR", "USD", 2m, Converted: true);

        var section = TrialBalanceCalculator.Build(From, To, [], [Move(_cash, "1100", 100m, 0m)], twoColumns: false, scale);

        Assert.Equal(("50.0000", "50.0000"), (section.Rows[0].Debit, section.Rows[0].BalanceDebit));
    }

    [Fact]
    public void Build_RejectsNullInputs()
    {
        Assert.Throws<ArgumentNullException>(() => TrialBalanceCalculator.Build(From, To, null!, [], twoColumns: false, Euro));
        Assert.Throws<ArgumentNullException>(() => TrialBalanceCalculator.Build(From, To, [], null!, twoColumns: false, Euro));
        Assert.Throws<ArgumentNullException>(() => TrialBalanceCalculator.Build(From, To, [], [], twoColumns: false, null!));
    }

    private static AccountMovement Move(Guid id, string code, decimal debit, decimal credit) =>
        new(id, code, "Account " + code, "asset", debit, credit);
}
