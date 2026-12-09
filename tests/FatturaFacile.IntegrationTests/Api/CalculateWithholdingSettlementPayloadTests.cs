// <copyright file="CalculateWithholdingSettlementPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Withholding;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class CalculateWithholdingSettlementPayloadTests
{
    [Fact]
    public async Task Parse_ReadsTheYearAndTheMonth()
    {
        var command = await CalculateWithholdingSettlementPayload.Parse(Json(/*lang=json,strict*/ """{ "year": 2026, "month": 3 }""")).ToCommandAsync(new Pass(), CancellationToken.None);

        Assert.Equal((2026, 3), (command.Year, command.Month));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesTheFieldsUnset()
    {
        var command = await CalculateWithholdingSettlementPayload.Parse(Json("{}")).ToCommandAsync(new Pass(), CancellationToken.None);

        Assert.Equal((null, null), (command.Year, command.Month));
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            CalculateWithholdingSettlementPayload.Parse(Json(/*lang=json,strict*/ """{ "year": "x", "month": "y" }""")).ToCommandAsync(new Pass(), CancellationToken.None));

        Assert.Equal(["month", "year"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<CalculateWithholdingSettlementCommand>;
}
