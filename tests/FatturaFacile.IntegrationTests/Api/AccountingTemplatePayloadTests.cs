// <copyright file="AccountingTemplatePayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.AccountingTemplates;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class AccountingTemplatePayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var id = Guid.NewGuid();
        var payload = AccountingTemplatePayload.Parse(Json(/*lang=json,strict*/ """{ "code": "T1", "category": "payroll", "journal_type": "adjusting", "ledger_type": "tax", "is_active": false, "names": { "it": "a", "de": "b", "fr": "c", "en": "d" }, "descriptions": { "en": "x" }, "parameters": [ { "key": "amount", "type": "amount" } ], "lines": [ { "account": "$a", "side": "debit", "amount": "amount", "description": "n" } ] }"""), "it");

        var command = await payload.EnsureTypesAsync(id, new Pass(), CancellationToken.None);

        Assert.Equal(id, command.Id);
        Assert.Equal(("T1", "payroll", "adjusting", "tax", false), (command.Code.Value, command.Category.Value, command.JournalType.Value, command.LedgerType.Value, command.IsActive.Value));
        Assert.Equal("d", command.Names.Value!["en"]);
        Assert.Equal("x", command.Descriptions.Value!["en"]);
        Assert.Equal("amount", Assert.Single(command.Parameters.Value!).Key);
        var line = Assert.Single(command.Lines.Value!);
        Assert.Equal(("$a", "debit", "amount", "n"), (line.Account, line.Side, line.Amount, line.Description));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await AccountingTemplatePayload.Parse(Json("{}"), "en").EnsureTypesAsync(id: null, new Pass(), CancellationToken.None);

        Assert.Null(command.Id);
        Assert.False(command.Code.HasValue);
        Assert.False(command.Lines.HasValue);
        Assert.False(command.IsActive.HasValue);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            AccountingTemplatePayload.Parse(Json(/*lang=json,strict*/ """{ "code": 1, "is_active": "x", "names": "n", "lines": [ { "account": 1 } ], "parameters": [ { "key": 2 } ] }"""), "en").EnsureTypesAsync(null, new Pass(), CancellationToken.None));

        Assert.Contains("code", error.Errors.Keys);
        Assert.Contains("is_active", error.Errors.Keys);
        Assert.Contains("names", error.Errors.Keys);
        Assert.Contains("lines.0.account", error.Errors.Keys);
        Assert.Contains("parameters.0.key", error.Errors.Keys);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<SaveAccountingTemplateCommand>;
}
