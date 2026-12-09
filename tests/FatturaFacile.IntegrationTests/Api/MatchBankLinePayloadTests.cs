// <copyright file="MatchBankLinePayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Banking;
using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Application.Exceptions;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class MatchBankLinePayloadTests
{
    [Fact]
    public async Task EnsureTypes_CarriesTheLineTheInvoiceAndTheHandling()
    {
        var line = Guid.NewGuid();
        var invoice = Guid.NewGuid();
        var payload = MatchBankLinePayload.Parse(Json($"{{\"invoice_id\":\"{invoice}\",\"difference_handling\":\"write_off\"}}"));

        var command = await payload.EnsureTypesAsync(line, new InlineValidator<MatchBankLineCommand>(), CancellationToken.None);

        Assert.Equal((line, invoice, "write_off"), (command.LineId, command.InvoiceId.Value, command.DifferenceHandling.Value));
    }

    [Fact]
    public async Task EnsureTypes_RejectsAnInvoiceThatIsNotAnIdentifier()
    {
        var payload = MatchBankLinePayload.Parse(Json(/*lang=json,strict*/ """{"invoice_id":"abc"}"""));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => payload.EnsureTypesAsync(Guid.NewGuid(), new InlineValidator<MatchBankLineCommand>(), CancellationToken.None));

        Assert.Contains("invoice_id", error.Errors.Keys);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);
}
