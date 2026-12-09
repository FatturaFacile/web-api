// <copyright file="CategorizeBankLinePayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Banking;
using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Application.Exceptions;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class CategorizeBankLinePayloadTests
{
    [Fact]
    public async Task EnsureTypes_CarriesTheLineAndTheFieldsOfTheBody()
    {
        var line = Guid.NewGuid();
        var payload = CategorizeBankLinePayload.Parse(Json(/*lang=json,strict*/ """{"category":"tax","ledger_account_code":"6100","notes":"n"}"""));

        var command = await payload.EnsureTypesAsync(line, new InlineValidator<CategorizeBankLineCommand>(), CancellationToken.None);

        Assert.Equal((line, "tax", "6100", "n"), (command.LineId, command.Category.Value, command.LedgerAccountCode.Value, command.Notes.Value));
    }

    [Fact]
    public async Task EnsureTypes_RejectsAWrongTypeAsAValidationError()
    {
        var payload = CategorizeBankLinePayload.Parse(Json(/*lang=json,strict*/ """{"category":5}"""));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => payload.EnsureTypesAsync(Guid.NewGuid(), new InlineValidator<CategorizeBankLineCommand>(), CancellationToken.None));

        Assert.Contains("category", error.Errors.Keys);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);
}
