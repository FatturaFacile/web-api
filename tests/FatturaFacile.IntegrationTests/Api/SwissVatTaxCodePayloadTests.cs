// <copyright file="SwissVatTaxCodePayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.SwissVat;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.SwissVat.Setup;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class SwissVatTaxCodePayloadTests
{
    [Fact]
    public async Task TaxCodePayload_ReadsEveryFieldAndTheId()
    {
        var id = Guid.NewGuid();
        var payload = SwissVatTaxCodePayload.Parse(Json(/*lang=json,strict*/ """{ "code": "S81", "name": "Standard", "description": "d", "rate_type": "standard", "exemption_type": "none", "rate_percent": 8.1, "afc_box": "303", "is_bezugsteuer": true, "is_input_tax_deductible": false, "sss_sector_code": "x", "effective_from": "2024-01-01", "effective_to": "2025-12-31", "is_active": false }"""));

        var command = await payload.ToCommandAsync(id, new Pass<SaveSwissVatTaxCodeCommand>(), CancellationToken.None);

        Assert.Equal(id, command.Id);
        Assert.Equal(("S81", "Standard", "d", "standard", "none", 8.1m, "303"), (command.Code.Value, command.Name.Value, command.Description.Value, command.RateType.Value, command.ExemptionType.Value, command.RatePercent.Value, command.AfcBox.Value));
        Assert.Equal((true, false, "x", new DateOnly(2024, 1, 1), new DateOnly(2025, 12, 31), false), (command.IsBezugsteuer.Value, command.IsInputTaxDeductible.Value, command.SssSectorCode.Value, command.EffectiveFrom.Value, command.EffectiveTo.Value, command.IsActive.Value));
    }

    [Fact]
    public async Task TaxCodePayload_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            SwissVatTaxCodePayload.Parse(Json(/*lang=json,strict*/ """{ "code": 1, "rate_percent": "x", "is_active": "x", "effective_from": "no" }""")).ToCommandAsync(id: null, new Pass<SaveSwissVatTaxCodeCommand>(), CancellationToken.None));

        Assert.Equal(["code", "effective_from", "is_active", "rate_percent"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass<T> : AbstractValidator<T>;
}
