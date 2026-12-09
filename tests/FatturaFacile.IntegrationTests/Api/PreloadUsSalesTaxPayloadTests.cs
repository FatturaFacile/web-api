// <copyright file="PreloadUsSalesTaxPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.UsTax;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class PreloadUsSalesTaxPayloadTests
{
    [Fact]
    public async Task Parse_ReadsTheStates()
    {
        var command = await PreloadUsSalesTaxPayload.Parse(Json(/*lang=json,strict*/ """{ "states": ["CA", "TX"] }""")).ToCommandAsync(new Pass(), CancellationToken.None);

        Assert.Equal(["CA", "TX"], command.States);
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesTheStatesUnset()
    {
        var command = await PreloadUsSalesTaxPayload.Parse(Json("{}")).ToCommandAsync(new Pass(), CancellationToken.None);

        Assert.Null(command.States);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorOfTheStates()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            PreloadUsSalesTaxPayload.Parse(Json(/*lang=json,strict*/ """{ "states": "CA" }""")).ToCommandAsync(new Pass(), CancellationToken.None));

        Assert.Contains("states", error.Errors.Keys);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<PreloadUsSalesTaxCommand>;
}
