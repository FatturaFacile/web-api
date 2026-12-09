// <copyright file="SwissVatConfigPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.SwissVat;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.SwissVat.Setup;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class SwissVatConfigPayloadTests
{
    [Fact]
    public async Task ConfigPayload_ReadsEveryField()
    {
        var payload = SwissVatConfigPayload.Parse(Json(/*lang=json,strict*/ """{ "uid_mwst": "CHE-1", "accounting_method": "saldosteuersatz", "consideration_basis": "received", "reporting_frequency": "monthly", "sss_rate_primary": 6.2, "sss_rate_secondary": 1.3, "sss_sector_primary": "a", "sss_sector_secondary": "b", "rounding_mode": "standard_001", "auto_detect_bezugsteuer": false, "bezugsteuer_threshold_chf": 500, "default_currency": "EUR", "canton": "ZH", "gl_accounts": {"vat": "1170"} }"""));

        var command = await payload.ToCommandAsync(new Pass<SaveSwissVatConfigCommand>(), CancellationToken.None);

        Assert.Equal(("CHE-1", "saldosteuersatz", "received", "monthly", 6.2m, 1.3m, "a", "b"), (command.UidMwst.Value, command.AccountingMethod.Value, command.ConsiderationBasis.Value, command.ReportingFrequency.Value, command.SssRatePrimary.Value, command.SssRateSecondary.Value, command.SssSectorPrimary.Value, command.SssSectorSecondary.Value));
        Assert.Equal(("standard_001", false, 500m, "EUR", "ZH"), (command.RoundingMode.Value, command.AutoDetectBezugsteuer.Value, command.BezugsteuerThresholdChf.Value, command.DefaultCurrency.Value, command.Canton.Value));
        Assert.Equal("1170", command.GlAccounts.Value!.Value.GetProperty("vat").GetString());
    }

    [Fact]
    public async Task ConfigPayload_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            SwissVatConfigPayload.Parse(Json(/*lang=json,strict*/ """{ "accounting_method": 1, "sss_rate_primary": "x", "auto_detect_bezugsteuer": "x", "gl_accounts": "x" }""")).ToCommandAsync(new Pass<SaveSwissVatConfigCommand>(), CancellationToken.None));

        Assert.Equal(["accounting_method", "auto_detect_bezugsteuer", "gl_accounts", "sss_rate_primary"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass<T> : AbstractValidator<T>;
}
