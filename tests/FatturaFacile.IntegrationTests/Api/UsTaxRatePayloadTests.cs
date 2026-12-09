// <copyright file="UsTaxRatePayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.UsTax;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class UsTaxRatePayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryFieldAndTheIds()
    {
        var jurisdiction = Guid.NewGuid();
        var rate = Guid.NewGuid();
        var payload = UsTaxRatePayload.Parse(Json(/*lang=json,strict*/ """{ "rate_percent": 7.25, "effective_from": "2026-01-01", "effective_to": "2026-12-31", "applies_to_shipping": true }"""));

        var command = await payload.ToCommandAsync(jurisdiction, rate, new Pass(), CancellationToken.None);

        Assert.Equal((jurisdiction, rate), (command.JurisdictionId, command.RateId));
        Assert.Equal((7.25m, new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), true), (command.RatePercent.Value, command.EffectiveFrom.Value, command.EffectiveTo.Value, command.AppliesToShipping.Value));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await UsTaxRatePayload.Parse(Json("{}")).ToCommandAsync(jurisdictionId: null, rateId: null, new Pass(), CancellationToken.None);

        Assert.Equal(new SaveUsTaxRateCommand(), command);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            UsTaxRatePayload.Parse(Json(/*lang=json,strict*/ """{ "rate_percent": "a", "effective_from": "b", "effective_to": "c", "applies_to_shipping": "d" }""")).ToCommandAsync(jurisdictionId: null, rateId: null, new Pass(), CancellationToken.None));

        Assert.Equal(["applies_to_shipping", "effective_from", "effective_to", "rate_percent"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<SaveUsTaxRateCommand>;
}
