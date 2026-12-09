// <copyright file="ProcurementPurchaseSuggestionConvertPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Suggestions;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementPurchaseSuggestionConvertPayloadTests
{
    [Fact]
    public async Task Parse_ReadsTheIds()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();

        var command = await PurchaseSuggestionConvertPayload.Parse(Json($$"""{ "suggestion_ids": ["{{first}}", "{{second}}"] }""")).EnsureAsync(new PassThrough(), CancellationToken.None);

        Assert.Equal([first, second], command.SuggestionIds);
    }

    [Fact]
    public async Task Parse_ATextThatIsNotAGuidBecomesTheEmptyGuid()
    {
        var command = await PurchaseSuggestionConvertPayload.Parse(Json(/*lang=json,strict*/ """{ "suggestion_ids": ["nope"] }""")).EnsureAsync(new PassThrough(), CancellationToken.None);

        Assert.Equal([Guid.Empty], command.SuggestionIds);
    }

    [Fact]
    public async Task Parse_AnAbsentBodyHasNoIds()
    {
        var command = await PurchaseSuggestionConvertPayload.Parse(default).EnsureAsync(new PassThrough(), CancellationToken.None);

        Assert.Null(command.SuggestionIds);
    }

    [Fact]
    public async Task Parse_ReportsATypeErrorOnTheIds()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => PurchaseSuggestionConvertPayload.Parse(Json(/*lang=json,strict*/ """{ "suggestion_ids": 5 }""")).EnsureAsync(new PassThrough(), CancellationToken.None));

        Assert.Contains("suggestion_ids", error.Errors.Keys);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<ConvertPurchaseSuggestionsCommand>;
}
