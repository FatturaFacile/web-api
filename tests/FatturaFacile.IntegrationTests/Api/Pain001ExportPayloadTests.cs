// <copyright file="Pain001ExportPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Banking;
using FatturaFacile.Application.Banking.Iso20022;
using FatturaFacile.Application.Exceptions;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class Pain001ExportPayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var bank = Guid.NewGuid();
        var payload = Pain001ExportPayload.Parse(Json($$"""{ "invoice_ids": ["a", " b "], "version": "09", "scheme": "ch", "execution_date": "2026-07-06", "bank_account_id": "{{bank}}" }"""));

        var command = await payload.EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.Equal(["a", "b"], command.InvoiceIds!);
        Assert.Equal(("09", "ch", new DateOnly(2026, 7, 6), bank), (command.Version, command.Scheme, command.ExecutionDate, command.BankAccountId));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldNull()
    {
        var command = await Pain001ExportPayload.Parse(Json("{}")).EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.Equal(new ExportPain001Command(null, null, null, null, null), command);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            Pain001ExportPayload.Parse(Json(/*lang=json,strict*/ """{ "invoice_ids": "x", "version": 9, "scheme": 1, "execution_date": "no", "bank_account_id": "no" }""")).EnsureTypesAsync(new Pass(), CancellationToken.None));

        Assert.Equal(["bank_account_id", "execution_date", "invoice_ids", "scheme", "version"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<ExportPain001Command>;
}
