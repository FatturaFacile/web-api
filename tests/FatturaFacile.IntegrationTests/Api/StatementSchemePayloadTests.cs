// <copyright file="StatementSchemePayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.StatementSchemes;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class StatementSchemePayloadTests
{
    [Fact]
    public async Task Parse_ReadsTheSchemeItsRowsPrefixesAndFormulas()
    {
        const string Body = /*lang=json,strict*/ """{ "name": "Income", "statement_type": "income_statement", "description": " Layout ", "rows": [ { "code": "R1", "label": "Revenue", "row_type": "accounts", "sign": -1, "account_prefixes": ["3", " 4 "] }, { "code": "T", "label": "Total", "row_type": "subtotal", "sign": "1", "formula": [ { "row": "R1", "sign": 1 }, { "row": "R1" } ] } ] }""";

        var command = await StatementSchemePayload.Parse(Json(Body)).EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.Equal(("Income", "income_statement", "Layout"), (command.Name.Value, command.StatementType.Value, command.Description.Value));
        var rows = command.Rows.Value!;
        Assert.Equal(2, rows.Count);
        Assert.Equal(("R1", "Revenue", "accounts", -1), (rows[0].Code, rows[0].Label, rows[0].RowType, rows[0].Sign));
        Assert.Equal(["3", "4"], rows[0].AccountPrefixes);
        Assert.Null(rows[0].Formula);
        Assert.Equal(1, rows[1].Sign);
        Assert.Null(rows[1].AccountPrefixes);
        Assert.Equal([new StatementFormulaOperandInput("R1", 1), new StatementFormulaOperandInput("R1", null)], rows[1].Formula);
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await StatementSchemePayload.Parse(Json("{}")).EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.False(command.Name.HasValue);
        Assert.False(command.StatementType.HasValue);
        Assert.False(command.Description.HasValue);
        Assert.False(command.Rows.HasValue);
    }

    [Fact]
    public async Task Parse_ARowThatIsNotAnObjectHasNoFields()
    {
        var command = await StatementSchemePayload.Parse(Json(/*lang=json,strict*/ """{ "rows": [ 5, { "code": "R1" } ] }""")).EnsureTypesAsync(new Pass(), CancellationToken.None);

        var rows = command.Rows.Value!;
        Assert.Null(rows[0].Code);
        Assert.Equal("R1", rows[1].Code);
    }

    [Fact]
    public async Task Parse_ReportsEveryTypeErrorUnderItsRowKey()
    {
        const string Body = /*lang=json,strict*/ """{ "name": 5, "rows": [ { "code": 1, "label": [], "row_type": 2, "sign": "x", "account_prefixes": ["ok", 3], "formula": [ { "row": 4, "sign": "y" } ] }, { "code": "R2", "account_prefixes": "3", "formula": "x" } ] }""";

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => StatementSchemePayload.Parse(Json(Body)).EnsureTypesAsync(new Pass(), CancellationToken.None));

        Assert.Equal(
            [
                "name",
                "rows.0.account_prefixes.1",
                "rows.0.code",
                "rows.0.formula.0.row",
                "rows.0.formula.0.sign",
                "rows.0.label",
                "rows.0.row_type",
                "rows.0.sign",
                "rows.1.account_prefixes",
                "rows.1.formula",
            ],
            error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Parse_RowsThatAreNotAnArrayAreATypeError()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => StatementSchemePayload.Parse(Json(/*lang=json,strict*/ """{ "rows": "x" }""")).EnsureTypesAsync(new Pass(), CancellationToken.None));

        Assert.Equal("rows", Assert.Single(error.Errors.Keys));
    }

    [Fact]
    public async Task Parse_KeepsANullRowsField()
    {
        var command = await StatementSchemePayload.Parse(Json(/*lang=json,strict*/ """{ "rows": null }""")).EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.True(command.Rows.HasValue);
        Assert.Null(command.Rows.Value);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<CreateStatementSchemeCommand>;
}
