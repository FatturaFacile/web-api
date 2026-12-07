// <copyright file="CashFlowCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CashFlowCalculatorTests
{
    private static readonly CashFlowScope Scope = new(FiscalPeriodId: null, Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));

    private readonly Dictionary<Guid, string> _classes = [];

    [Fact]
    public void Build_SplitsTheMovementsIntoOperatingInvestingAndFinancing()
    {
        var statement = CashFlowCalculator.Build(Scope, January(), _classes, openingCash: 0m, PresentationScale.None("EUR"));

        Assert.Equal(("EUR", "EUR", null), (statement.Currency, statement.PresentationCurrency, statement.PresentationRate));
        Assert.Equal(("2026-01-01", "2026-01-31"), (statement.From, statement.To));
        Assert.Equal("350.0000", statement.NetIncome);
        Assert.Equal(
            [
                (CashFlowCalculator.NetIncomeCategory, "350.0000"),
                (ReportingClasses.Receivable, "-200.0000"),
                (ReportingClasses.Inventory, "-80.0000"),
                (ReportingClasses.CurrentLiability, "80.0000"),
                (ReportingClasses.NonCashExpense, "50.0000"),
            ],
            statement.Operating.Lines.Select(l => (l.Category, l.Amount)));
        Assert.Equal("200.0000", statement.Operating.Total);
        Assert.Equal(
            [(CashFlowCalculator.NonCashCounterpartCategory, "-50.0000"), (ReportingClasses.NonCurrentAsset, "-150.0000")],
            statement.Investing.Lines.Select(l => (l.Category, l.Amount)));
        Assert.Equal("-200.0000", statement.Investing.Total);
        Assert.Equal(("1000.0000", "1000.0000"), (Assert.Single(statement.Financing.Lines).Amount, statement.Financing.Total));
        Assert.Equal(("1000.0000", "0.0000", "1000.0000", "1000.0000", "0.0000", true), (statement.NetCashChange, statement.OpeningCash, statement.ClosingCash, statement.CashMovement, statement.Unclassified, statement.IsReconciled));
        Assert.Equal((null, Scope.FiscalYearId), (statement.FiscalPeriodId, statement.FiscalYearId));
    }

    [Fact]
    public void Build_AddsTheOpeningCashToTheClosingCash()
    {
        var statement = CashFlowCalculator.Build(Scope, January(), _classes, openingCash: 250m, PresentationScale.None("EUR"));

        Assert.Equal(("250.0000", "1250.0000"), (statement.OpeningCash, statement.ClosingCash));
    }

    [Fact]
    public void Build_LeavesOutTheCounterpartLineWithoutNonCashExpenses()
    {
        var movements = new[] { Cash(100m, 0m), Account("4000", LedgerAccountTypes.Revenue, 0m, 100m) };
        _ = Classify(movements[0], ReportingClasses.Cash);

        var statement = CashFlowCalculator.Build(Scope, movements, _classes, openingCash: 0m, PresentationScale.None("EUR"));

        Assert.Empty(statement.Investing.Lines);
        Assert.Equal(("100.0000", "100.0000", true), (statement.NetIncome, statement.CashMovement, statement.IsReconciled));
    }

    [Fact]
    public void Build_ReportsAccountsWithoutAClassAndTheCashDifference()
    {
        var movements = new[] { Cash(0m, 40m), Account("1500", LedgerAccountTypes.Wip, 40m, 0m), Account("4000", LedgerAccountTypes.Revenue, 0m, 0m) };
        _ = Classify(movements[0], ReportingClasses.Cash);

        var statement = CashFlowCalculator.Build(Scope, movements, _classes, openingCash: 0m, PresentationScale.None("EUR"));

        Assert.Equal(("-40.0000", "0.0000", "-40.0000", false), (statement.CashMovement, statement.NetCashChange, statement.Unclassified, statement.IsReconciled));
    }

    [Fact]
    public void Build_IgnoresIncomeAccountsThatAreNotNonCashExpenses()
    {
        var revenue = Account("4000", LedgerAccountTypes.Revenue, 0m, 100m);
        _ = Classify(revenue, ReportingClasses.Receivable);

        var statement = CashFlowCalculator.Build(Scope, [revenue], _classes, openingCash: 0m, PresentationScale.None("EUR"));

        Assert.Equal(["net_income"], statement.Operating.Lines.Select(l => l.Category));
    }

    [Fact]
    public void Build_TreatsABalanceSheetAccountOfTheNonCashClassAsAnOrdinaryMovement()
    {
        var provision = Account("2900", LedgerAccountTypes.Liability, 0m, 30m);
        _ = Classify(provision, ReportingClasses.NonCashExpense);

        var statement = CashFlowCalculator.Build(Scope, [provision], _classes, openingCash: 0m, PresentationScale.None("EUR"));

        Assert.Equal(("net_income", "0.0000"), (statement.Operating.Lines[0].Category, statement.Operating.Lines[0].Amount));
        Assert.Equal("30.0000", statement.Operating.Lines[1].Amount);
    }

    [Fact]
    public void Build_SkipsClassifiedAccountsWithoutAnEffect()
    {
        var receivable = Account("1200", LedgerAccountTypes.Asset, 10m, 10m);
        _ = Classify(receivable, ReportingClasses.Receivable);

        var statement = CashFlowCalculator.Build(Scope, [receivable], _classes, openingCash: 0m, PresentationScale.None("EUR"));

        Assert.Single(statement.Operating.Lines);
    }

    [Fact]
    public void Build_TranslatesTheAmountsIntoThePresentationCurrency()
    {
        var statement = CashFlowCalculator.Build(Scope, January(), _classes, openingCash: 0m, new PresentationScale("EUR", "USD", 2m, Converted: true));

        Assert.Equal(("USD", "2.000000", "175.0000", "500.0000"), (statement.PresentationCurrency, statement.PresentationRate, statement.NetIncome, statement.NetCashChange));
    }

    [Fact]
    public void Build_RejectsNullArguments()
    {
        var scale = PresentationScale.None("EUR");

        Assert.Throws<ArgumentNullException>(() => CashFlowCalculator.Build(null!, [], _classes, 0m, scale));
        Assert.Throws<ArgumentNullException>(() => CashFlowCalculator.Build(Scope, null!, _classes, 0m, scale));
        Assert.Throws<ArgumentNullException>(() => CashFlowCalculator.Build(Scope, [], null!, 0m, scale));
        Assert.Throws<ArgumentNullException>(() => CashFlowCalculator.Build(Scope, [], _classes, 0m, null!));
    }

    private static AccountMovement Account(string code, string type, decimal debit, decimal credit) =>
        new(Guid.NewGuid(), code, "Account " + code, type, debit, credit);

    private static AccountMovement Cash(decimal debit, decimal credit) => Account("1100", LedgerAccountTypes.Asset, debit, credit);

    private AccountMovement Classify(AccountMovement movement, string reportingClass)
    {
        _classes[movement.AccountId] = reportingClass;
        return movement;
    }

    private AccountMovement[] January() =>
    [
        Classify(Cash(1300m, 300m), ReportingClasses.Cash),
        Classify(Account("1200", LedgerAccountTypes.Asset, 500m, 300m), ReportingClasses.Receivable),
        Classify(Account("1300", LedgerAccountTypes.Asset, 80m, 0m), ReportingClasses.Inventory),
        Classify(Account("1700", LedgerAccountTypes.Asset, 200m, 50m), ReportingClasses.NonCurrentAsset),
        Classify(Account("2000", LedgerAccountTypes.Liability, 0m, 80m), ReportingClasses.CurrentLiability),
        Classify(Account("3000", LedgerAccountTypes.Equity, 0m, 1000m), ReportingClasses.Equity),
        Account("4000", LedgerAccountTypes.Revenue, 0m, 500m),
        Account("6000", LedgerAccountTypes.Expense, 100m, 0m),
        Classify(Account("6100", LedgerAccountTypes.Expense, 50m, 0m), ReportingClasses.NonCashExpense),
    ];
}
