// <copyright file="SchemeEvaluatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SchemeEvaluatorTests
{
    private static readonly Guid Scheme = Guid.NewGuid();

    private static readonly AccountMovement[] Movements =
    [
        Movement("4000", LedgerAccountTypes.Revenue, 0m, 500m),
        Movement("4100", LedgerAccountTypes.Revenue, 0m, 100m),
        Movement("6000", LedgerAccountTypes.Expense, 150m, 0m),
        Movement("1100", LedgerAccountTypes.Asset, 800m, 100m),
    ];

    [Fact]
    public void Evaluate_AnIncomeStatementSchemeShowsRevenueAsPositiveAndCostsAsNegative()
    {
        var rows = Evaluate(
            incomeStatement: true,
            Row("H", "Operating", StatementSchemeRules.Heading),
            Row("REV", "Revenue", StatementSchemeRules.Accounts, prefixes: ["4"]),
            Row("EXP", "Expenses", StatementSchemeRules.Accounts, prefixes: ["6"]),
            Row("NET", "Net", StatementSchemeRules.Subtotal, formula: [new StatementFormulaOperand("REV", null), new StatementFormulaOperand("EXP", null)]));

        Assert.Equal([null, "600.0000", "-150.0000", "450.0000"], rows.Select(r => r.Amount));
        Assert.Equal(["H", "REV", "EXP", "NET"], rows.Select(r => r.Code));
        Assert.Equal(("Revenue", StatementSchemeRules.Accounts), (rows[1].Label, rows[1].RowType));
    }

    [Fact]
    public void Evaluate_ABalanceSheetSchemeShowsDebitLessCredit()
    {
        var rows = Evaluate(incomeStatement: false, Row("ASSETS", "Assets", StatementSchemeRules.Accounts, prefixes: ["1"]));

        Assert.Equal("700.0000", Assert.Single(rows).Amount);
    }

    [Fact]
    public void Evaluate_AppliesTheSignOfARowAndOfAFormulaOperand()
    {
        var rows = Evaluate(
            incomeStatement: true,
            Row("REV", "Revenue", StatementSchemeRules.Accounts, prefixes: ["4"], sign: -1),
            Row("EXP", "Expenses", StatementSchemeRules.Accounts, prefixes: ["6"]),
            Row("GAP", "Gap", StatementSchemeRules.Subtotal, formula: [new StatementFormulaOperand("REV", -1), new StatementFormulaOperand("EXP", 1)], sign: -1));

        Assert.Equal(["-600.0000", "-150.0000", "-450.0000"], rows.Select(r => r.Amount));
    }

    [Fact]
    public void Evaluate_MatchesAnyOfTheAccountPrefixes()
    {
        var rows = Evaluate(incomeStatement: true, Row("MIX", "Mixed", StatementSchemeRules.Accounts, prefixes: ["41", "6"]));

        Assert.Equal("-50.0000", Assert.Single(rows).Amount);
    }

    [Fact]
    public void Evaluate_ASubtotalOfAMissingRowCountsZero()
    {
        var rows = Evaluate(incomeStatement: true, Row("T", "Total", StatementSchemeRules.Subtotal, formula: [new StatementFormulaOperand("NONE", 1)]));

        Assert.Equal("0.0000", Assert.Single(rows).Amount);
    }

    [Fact]
    public void Evaluate_AHeadingHasNoAmountAndAnEmptySchemeNoRows()
    {
        Assert.Null(Assert.Single(Evaluate(incomeStatement: true, Row("H", "Heading", StatementSchemeRules.Heading))).Amount);
        Assert.Empty(Evaluate(incomeStatement: true));
    }

    [Fact]
    public void Evaluate_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => SchemeEvaluator.Evaluate(null!, Movements, incomeStatement: true));
        Assert.Throws<ArgumentNullException>(() => SchemeEvaluator.Evaluate([], null!, incomeStatement: true));
    }

    private static AccountMovement Movement(string code, string type, decimal debit, decimal credit) =>
        new(Guid.NewGuid(), code, "Account " + code, type, debit, credit);

    private static StatementSchemeRow Row(string code, string label, string rowType, string[]? prefixes = null, StatementFormulaOperand[]? formula = null, int? sign = null) =>
        new(Scheme, 0, new StatementRowDefinition(code, label, rowType, sign, prefixes ?? [], formula ?? []));

    private static IReadOnlyList<ReclassifiedRowDto> Evaluate(bool incomeStatement, params StatementSchemeRow[] rows) =>
        SchemeEvaluator.Evaluate(rows, Movements, incomeStatement);
}
