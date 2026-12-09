// <copyright file="LetteringPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Letterings;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class LetteringPayloadTests
{
    [Fact]
    public async Task Read_ReadsTheIdentifiersAndTheDate()
    {
        var first = Guid.NewGuid().ToString("D");
        var second = Guid.NewGuid().ToString("D");

        var command = await LetteringPayload.ReadAsync(Json($$"""{ "journal_line_ids": [" {{first}} ", "{{second}}"], "lettered_on": "2026-03-31" }"""), new Pass(), CancellationToken.None);

        Assert.Equal([first, second], command.JournalLineIds);
        Assert.Equal(new DateOnly(2026, 3, 31), command.LetteredOn);
    }

    [Fact]
    public async Task Read_AnEmptyObjectLeavesBothFieldsUnset()
    {
        var command = await LetteringPayload.ReadAsync(Json("{}"), new Pass(), CancellationToken.None);

        Assert.Null(command.JournalLineIds);
        Assert.Null(command.LetteredOn);
    }

    [Fact]
    public async Task Read_ReportsAnItemThatIsNotATextAndAMalformedDate()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => LetteringPayload.ReadAsync(Json(/*lang=json,strict*/ """{ "journal_line_ids": ["a", 5], "lettered_on": "soon" }"""), new Pass(), CancellationToken.None));

        Assert.Equal(["journal_line_ids.1", "lettered_on"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void ReadAccountId_ReadsTheAccountOfTheQueryStringOrNothing()
    {
        var account = Guid.NewGuid();
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal) { ["account_id"] = account.ToString("D") });

        Assert.Equal(account, LetteringPayload.ReadAccountId(query));
        Assert.Null(LetteringPayload.ReadAccountId(new QueryCollection()));
    }

    [Fact]
    public void ReadAccountId_ReportsAMalformedIdentifier()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal) { ["account_id"] = "nope" });

        var error = Assert.Throws<RequestValidationException>(() => LetteringPayload.ReadAccountId(query));

        Assert.Equal("account_id", Assert.Single(error.Errors).Key);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<LetterJournalLinesCommand>;
}
