// <copyright file="ReceivablesAnalyticsPayloadsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Receivables;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Receivables.Analytics;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ReceivablesAnalyticsPayloadsTests
{
    [Fact]
    public void Rates_ReadsTheMapOfPercentages()
    {
        var body = Json(/*lang=json,strict*/ """{ "rates": { "current": 1.5, "31_60": "10" } }""");

        var command = AnalyticsProvisionRatesPayload.Parse(body).EnsureTypes(new SaveProvisionRatesCommandValidator());

        Assert.True(command.Rates.HasValue);
        Assert.Equal(1.5m, command.Rates.Value!["current"]);
        Assert.Equal(10m, command.Rates.Value["31_60"]);
    }

    [Fact]
    public void Rates_WithoutTheField_LeavesItAbsent()
    {
        var command = AnalyticsProvisionRatesPayload.Parse(Json("{}")).EnsureTypes(new SaveProvisionRatesCommandValidator());

        Assert.False(command.Rates.HasValue);
    }

    [Fact]
    public void Rates_WithNonNumericValues_ReportsEveryFieldAtOnce()
    {
        var body = Json(/*lang=json,strict*/ """{ "rates": { "current": "abc", "1_30": 500 } }""");

        var exception = Assert.Throws<RequestValidationException>(() => AnalyticsProvisionRatesPayload.Parse(body).EnsureTypes(new SaveProvisionRatesCommandValidator()));

        Assert.Equal(["rates.1_30", "rates.current"], exception.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Post_ReadsTheDayAndTheCurrency()
    {
        var command = AnalyticsProvisionPostPayload.Parse(Json(/*lang=json,strict*/ """{ "as_of": "2026-06-30", "currency": "chf" }""")).EnsureTypes(new PostBadDebtProvisionCommandValidator());

        Assert.Equal((new DateOnly(2026, 6, 30), "chf"), (command.AsOf.Value, command.Currency.Value));
    }

    [Fact]
    public void Post_WithAnEmptyBody_LeavesBothAbsent()
    {
        var command = AnalyticsProvisionPostPayload.Parse(Json("{}")).EnsureTypes(new PostBadDebtProvisionCommandValidator());

        Assert.False(command.AsOf.HasValue);
        Assert.False(command.Currency.HasValue);
    }

    [Fact]
    public void Post_WithABadDateAndABadCurrency_ReportsBoth()
    {
        var body = Json(/*lang=json,strict*/ """{ "as_of": "tomorrow", "currency": "EU" }""");

        var exception = Assert.Throws<RequestValidationException>(() => AnalyticsProvisionPostPayload.Parse(body).EnsureTypes(new PostBadDebtProvisionCommandValidator()));

        Assert.Equal(["as_of", "currency"], exception.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);
}
