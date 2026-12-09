// <copyright file="VatPeriodSettlementPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.VatPeriods;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class VatPeriodSettlementPayloadTests
{
    [Fact]
    public async Task ToPreviewAsync_ReadsThePeriod()
    {
        var query = await VatPeriodSettlementPayload.Parse(Json(/*lang=json,strict*/ """{ "period_type": "quarterly", "year": 2026, "period": 2 }""")).ToPreviewAsync(new PassPreview(), CancellationToken.None);

        Assert.Equal(("quarterly", 2026, 2), (query.PeriodType, query.Year, query.Period));
    }

    [Fact]
    public async Task ToLockAsync_ReadsThePeriod()
    {
        var command = await VatPeriodSettlementPayload.Parse(Json(/*lang=json,strict*/ """{ "period_type": "monthly", "year": 2026, "period": 3 }""")).ToLockAsync(new PassLock(), CancellationToken.None);

        Assert.Equal(("monthly", 2026, 3), (command.PeriodType, command.Year, command.Period));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesTheFieldsUnset()
    {
        var command = await VatPeriodSettlementPayload.Parse(Json("{}")).ToLockAsync(new PassLock(), CancellationToken.None);

        Assert.Equal((null, null, null), (command.PeriodType, command.Year, command.Period));
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            VatPeriodSettlementPayload.Parse(Json(/*lang=json,strict*/ """{ "period_type": 1, "year": "x", "period": "y" }""")).ToPreviewAsync(new PassPreview(), CancellationToken.None));

        Assert.Equal(["period", "period_type", "year"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassPreview : AbstractValidator<PreviewVatPeriodSettlementQuery>;

    private sealed class PassLock : AbstractValidator<LockVatPeriodSettlementCommand>;
}
