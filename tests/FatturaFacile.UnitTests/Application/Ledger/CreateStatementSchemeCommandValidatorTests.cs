// <copyright file="CreateStatementSchemeCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.StatementSchemes;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateStatementSchemeCommandValidatorTests
{
    private static readonly CreateStatementSchemeCommandValidator Validator = new();

    [Fact]
    public async Task AcceptsAValidScheme()
    {
        var command = Command(
            new StatementSchemeRowInput("H", "Heading", "heading", null, null, null),
            Accounts("R1", sign: -1),
            Subtotal("T", new StatementFormulaOperandInput("R1", 1), new StatementFormulaOperandInput("H", null)));

        var result = await Validator.ValidateAsync(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task RequiresTheNameTheTypeAndTheRows()
    {
        var result = await Validator.ValidateAsync(new CreateStatementSchemeCommand());

        Assert.Equal(["name", "rows", "statement_type"], Keys(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The rows field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task RejectsEmptyRows()
    {
        var result = await Validator.ValidateAsync(Command());

        Assert.Equal("The rows field is required.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task RejectsTooManyRows()
    {
        var rows = Enumerable.Range(0, 501).Select(i => Accounts(string.Create(CultureInfo.InvariantCulture, $"R{i}"))).ToArray();

        var result = await Validator.ValidateAsync(Command(rows));

        Assert.Equal("The rows field must not have more than 500 items.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task RejectsInvalidSchemeFields()
    {
        var command = Command(Accounts()) with
        {
            Name = new Optional<string?>(new string('n', 191)),
            StatementType = new Optional<string?>("cash_flow"),
            Description = new Optional<string?>(new string('d', 5001)),
        };

        var result = await Validator.ValidateAsync(command);

        Assert.Equal(["description", "name", "statement_type"], Keys(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The selected statement type is invalid.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task RejectsInvalidRowFields()
    {
        var result = await Validator.ValidateAsync(Command(
            new StatementSchemeRowInput(null, null, null, null, null, null),
            new StatementSchemeRowInput(new string('c', 41), new string('l', 256), "total", 2, null, null)));

        Assert.Equal(["rows.0.code", "rows.0.label", "rows.0.row_type", "rows.1.code", "rows.1.label", "rows.1.row_type", "rows.1.sign"], Keys(result));
    }

    [Fact]
    public async Task RejectsDuplicateRowCodesOnEveryRowThatRepeatsOne()
    {
        var result = await Validator.ValidateAsync(Command(Accounts("R1"), Accounts("R2"), Accounts("R1")));

        Assert.Equal(["rows.0.code", "rows.2.code"], Keys(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The rows.0.code field has a duplicate value.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task AnAccountsRowNeedsPrefixes()
    {
        var missing = await Validator.ValidateAsync(Command(new StatementSchemeRowInput("R1", "Revenue", "accounts", null, null, null)));
        var empty = await Validator.ValidateAsync(Command(new StatementSchemeRowInput("R1", "Revenue", "accounts", null, [], null)));
        var heading = await Validator.ValidateAsync(Command(new StatementSchemeRowInput("R1", "Heading", "heading", null, null, null)));

        Assert.Equal("The rows.0.account_prefixes field is required when rows.0.row_type is accounts.", Assert.Single(missing.Errors).ErrorMessage);
        Assert.Equal("rows.0.account_prefixes", Assert.Single(empty.Errors).PropertyName);
        Assert.True(heading.IsValid);
    }

    [Fact]
    public async Task RejectsATooLongPrefix()
    {
        var result = await Validator.ValidateAsync(Command(Accounts("R1", "Revenue", null, "3", new string('p', 51))));

        Assert.Equal("rows.0.account_prefixes.1", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public async Task ASubtotalNeedsAFormulaOfValidOperands()
    {
        var missing = await Validator.ValidateAsync(Command(Accounts("R1"), new StatementSchemeRowInput("T", "Total", "subtotal", null, null, null)));
        var invalid = await Validator.ValidateAsync(Command(
            Accounts("R1"),
            Subtotal("A", new StatementFormulaOperandInput(null, 5)),
            Subtotal("B", new StatementFormulaOperandInput(new string('r', 41), null))));

        Assert.Equal("rows.1.formula", Assert.Single(missing.Errors).PropertyName);
        Assert.Equal(["rows.1.formula", "rows.1.formula.0.row", "rows.1.formula.0.sign", "rows.2.formula", "rows.2.formula.0.row"], Keys(invalid));
    }

    [Fact]
    public async Task ASubtotalCanOnlyUseRowsAboveIt()
    {
        var below = await Validator.ValidateAsync(Command(Subtotal("T", new StatementFormulaOperandInput("R1", null)), Accounts("R1")));
        var self = await Validator.ValidateAsync(Command(Subtotal("T", new StatementFormulaOperandInput("T", null))));
        var unknown = await Validator.ValidateAsync(Command(Accounts("R1"), Subtotal("T", new StatementFormulaOperandInput("R1", null), new StatementFormulaOperandInput("ZZ", null))));

        Assert.Equal("A subtotal can only use rows above it.", Assert.Single(below.Errors).ErrorMessage);
        Assert.Equal("rows.0.formula", Assert.Single(self.Errors).PropertyName);
        Assert.Equal("rows.1.formula", Assert.Single(unknown.Errors).PropertyName);
    }

    private static StatementSchemeRowInput Accounts(string code = "R1", string label = "Revenue", int? sign = null, params string[] prefixes) =>
        new(code, label, "accounts", sign, prefixes.Length == 0 ? ["3"] : prefixes, null);

    private static StatementSchemeRowInput Subtotal(string code, params StatementFormulaOperandInput[] formula) =>
        new(code, "Total " + code, "subtotal", null, null, formula);

    private static CreateStatementSchemeCommand Command(params StatementSchemeRowInput[] rows) =>
        new()
        {
            Name = new Optional<string?>("Income"),
            StatementType = new Optional<string?>("income_statement"),
            Rows = new Optional<IReadOnlyList<StatementSchemeRowInput>?>(rows),
        };

    private static IReadOnlyList<string> Keys(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
