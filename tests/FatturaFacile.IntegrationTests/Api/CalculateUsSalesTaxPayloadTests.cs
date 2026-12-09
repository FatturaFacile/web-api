// <copyright file="CalculateUsSalesTaxPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.UsTax;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class CalculateUsSalesTaxPayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var customer = Guid.NewGuid();
        var payload = CalculateUsSalesTaxPayload.Parse(Json($$"""{ "state": "CA", "date": "2026-03-01", "taxable_amount": 100, "shipping_amount": 10, "county": "LA", "city": "LA", "zip": "90001", "customer_id": "{{customer}}" }"""));

        var query = await payload.ToQueryAsync(new Pass(), CancellationToken.None);

        Assert.Equal(("CA", new DateOnly(2026, 3, 1), 100m, 10m, "LA", "LA", "90001", customer), (query.State, query.Date, query.TaxableAmount, query.ShippingAmount, query.County, query.City, query.Zip, query.CustomerId));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var query = await CalculateUsSalesTaxPayload.Parse(Json("{}")).ToQueryAsync(new Pass(), CancellationToken.None);

        Assert.Equal(new CalculateUsSalesTaxQuery(), query);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            CalculateUsSalesTaxPayload.Parse(Json(/*lang=json,strict*/ """{ "state": 1, "date": "x", "taxable_amount": "a", "shipping_amount": "b", "county": 2, "city": 3, "zip": 4, "customer_id": "c" }""")).ToQueryAsync(new Pass(), CancellationToken.None));

        Assert.Equal(["city", "county", "customer_id", "date", "shipping_amount", "state", "taxable_amount", "zip"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<CalculateUsSalesTaxQuery>;
}
