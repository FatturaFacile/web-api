// <copyright file="InputTaxAdjustmentPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.SwissVat;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.SwissVat.Adjustments;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class InputTaxAdjustmentPayloadTests
{
    [Fact]
    public async Task AdjustmentPayload_ReadsEveryFieldAndTheId()
    {
        var id = Guid.NewGuid();
        var payload = InputTaxAdjustmentPayload.Parse(Json(/*lang=json,strict*/ """{ "adjustment_type": "autoconsumo", "effective_date": "2026-03-01", "asset_category": "movable", "description": "Laptop", "reference_document": "R-1", "original_cost_chf": 1000, "original_vat_rate": 8.1, "years_elapsed": 2, "private_or_exempt_ratio": 50, "adjustment_amount_chf": 12.5, "notes": "n" }"""));

        var command = await payload.ToCommandAsync(id, new Pass<SaveInputTaxAdjustmentCommand>(), CancellationToken.None);

        Assert.Equal(id, command.Id);
        Assert.Equal(("autoconsumo", new DateOnly(2026, 3, 1), "movable", "Laptop", "R-1", 1000m), (command.AdjustmentType.Value, command.EffectiveDate.Value, command.AssetCategory.Value, command.Description.Value, command.ReferenceDocument.Value, command.OriginalCostChf.Value));
        Assert.Equal((8.1m, 2, 50m, 12.5m, "n"), (command.OriginalVatRate.Value, command.YearsElapsed.Value, command.PrivateOrExemptRatio.Value, command.AdjustmentAmountChf.Value, command.Notes.Value));
    }

    [Fact]
    public async Task AdjustmentPayload_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            InputTaxAdjustmentPayload.Parse(Json(/*lang=json,strict*/ """{ "adjustment_type": 1, "effective_date": "no", "original_cost_chf": "x", "years_elapsed": "x" }""")).ToCommandAsync(id: null, new Pass<SaveInputTaxAdjustmentCommand>(), CancellationToken.None));

        Assert.Equal(["adjustment_type", "effective_date", "original_cost_chf", "years_elapsed"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass<T> : AbstractValidator<T>;
}
