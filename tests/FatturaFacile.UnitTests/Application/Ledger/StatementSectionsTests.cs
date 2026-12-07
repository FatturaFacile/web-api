// <copyright file="StatementSectionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class StatementSectionsTests
{
    private static readonly PresentationScale Euro = PresentationScale.None("EUR");
    private static readonly string[] Revenue = ["revenue"];
    private static readonly string[] Expense = ["expense"];

    private readonly Guid _sales = Guid.NewGuid();
    private readonly Guid _other = Guid.NewGuid();
    private readonly Guid _rent = Guid.NewGuid();

    [Fact]
    public void Build_ShowsTheAccountsOfTheTypesOnTheirNaturalSide()
    {
        var current = new[] { Move(_sales, "4000", "revenue", 10m, 110m), Move(_rent, "6000", "expense", 30m, 0m) };

        var revenue = StatementSections.Build(current, null, Revenue, creditNormal: true, Euro);
        var expense = StatementSections.Build(current, null, Expense, creditNormal: false, Euro);

        Assert.Equal("100.0000", Assert.Single(revenue.Lines).Amount);
        Assert.Null(revenue.Lines[0].CompareAmount);
        Assert.Equal(("100.0000", null), (revenue.Total, revenue.CompareTotal));
        Assert.Equal(("30.0000", "30.0000"), (expense.Lines[0].Amount, expense.Total));
    }

    [Fact]
    public void Build_PutsTheComparisonNextToEveryAccountOfEitherSide()
    {
        var current = new[] { Move(_sales, "4000", "revenue", 0m, 100m) };
        var comparison = new[] { Move(_sales, "4000", "revenue", 0m, 60m), Move(_other, "4100", "revenue", 0m, 5m), Move(_rent, "6000", "expense", 9m, 0m) };

        var section = StatementSections.Build(current, comparison, Revenue, creditNormal: true, Euro);

        Assert.Equal(["4000", "4100"], section.Lines.Select(l => l.AccountCode));
        Assert.Equal(("100.0000", "60.0000"), (section.Lines[0].Amount, section.Lines[0].CompareAmount));
        Assert.Equal(("0.0000", "5.0000"), (section.Lines[1].Amount, section.Lines[1].CompareAmount));
        Assert.Equal(("100.0000", "65.0000"), (section.Total, section.CompareTotal));
    }

    [Fact]
    public void Build_TranslatesIntoThePresentationCurrency()
    {
        var scale = new PresentationScale("EUR", "USD", 2m, Converted: true);

        var section = StatementSections.Build([Move(_sales, "4000", "revenue", 0m, 100m)], null, Revenue, creditNormal: true, scale);

        Assert.Equal("50.0000", section.Total);
    }

    [Fact]
    public void Total_SumsTheNaturalSideOfTheTypes()
    {
        var movements = new[] { Move(_sales, "4000", "revenue", 10m, 110m), Move(_rent, "6000", "expense", 30m, 0m) };

        Assert.Equal(100m, StatementSections.Total(movements, Revenue, creditNormal: true));
        Assert.Equal(30m, StatementSections.Total(movements, Expense, creditNormal: false));
        Assert.Equal(0m, StatementSections.Total(movements, ["asset"], creditNormal: false));
    }

    [Fact]
    public void Build_AndTotal_RejectNullInputs()
    {
        Assert.Throws<ArgumentNullException>(() => StatementSections.Build(null!, null, Revenue, creditNormal: true, Euro));
        Assert.Throws<ArgumentNullException>(() => StatementSections.Build([], null, null!, creditNormal: true, Euro));
        Assert.Throws<ArgumentNullException>(() => StatementSections.Build([], null, Revenue, creditNormal: true, null!));
        Assert.Throws<ArgumentNullException>(() => StatementSections.Total(null!, Revenue, creditNormal: true));
        Assert.Throws<ArgumentNullException>(() => StatementSections.Total([], null!, creditNormal: true));
    }

    private static AccountMovement Move(Guid id, string code, string type, decimal debit, decimal credit) =>
        new(id, code, "Account " + code, type, debit, credit);
}
