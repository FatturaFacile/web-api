// <copyright file="CalculateTaxSettlementPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class CalculateTaxSettlementPayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var period = Guid.NewGuid();
        var payload = CalculateTaxSettlementPayload.Parse(Json($$"""{ "fiscal_period_id": "{{period}}", "period_type": "quarterly", "year": 2026, "period": 2 }"""));

        var command = await payload.ToCommandAsync(new Pass(), CancellationToken.None);

        Assert.Equal((period, "quarterly", 2026, 2), (command.FiscalPeriodId, command.PeriodType, command.Year, command.Period));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await CalculateTaxSettlementPayload.Parse(Json("{}")).ToCommandAsync(new Pass(), CancellationToken.None);

        Assert.Equal((null, null, null, null), (command.FiscalPeriodId, command.PeriodType, command.Year, command.Period));
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            CalculateTaxSettlementPayload.Parse(Json(/*lang=json,strict*/ """{ "fiscal_period_id": "no", "period_type": 1, "year": "x", "period": "y" }""")).ToCommandAsync(new Pass(), CancellationToken.None));

        Assert.Equal(["fiscal_period_id", "period", "period_type", "year"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<CalculateTaxSettlementCommand>;
}
