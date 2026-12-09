// <copyright file="PurchasePricingPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class PurchasePricingPayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var body = Json(/*lang=json,strict*/ """{ "quantity": "2.5", "unit_price": 10, "discount_cascade": [10, "5"], "uom_conversion_factor": 12, "exchange_rate": 1.1, "tax_rate": "22" }""");

        var query = await PurchasePricingPayload.Parse(body).EnsureAsync(new PassThrough(), CancellationToken.None);

        var input = query.Input;
        Assert.Equal((2.5m, 10m, 12m, 1.1m, 22m), (input.Quantity.Value, input.UnitPrice.Value, input.UomConversionFactor.Value, input.ExchangeRate.Value, input.TaxRate.Value));
        Assert.Equal([10m, 5m], input.DiscountCascade.Value);
    }

    [Fact]
    public async Task Parse_AnAbsentFieldIsNotPresentAndAnExplicitNullIs()
    {
        var absent = await PurchasePricingPayload.Parse(Json("{}")).EnsureAsync(new PassThrough(), CancellationToken.None);
        var nulls = await PurchasePricingPayload.Parse(Json(/*lang=json,strict*/ """{ "tax_rate": null, "discount_cascade": null }""")).EnsureAsync(new PassThrough(), CancellationToken.None);

        Assert.False(absent.Input.TaxRate.HasValue);
        Assert.False(absent.Input.DiscountCascade.HasValue);
        Assert.True(nulls.Input.TaxRate.HasValue);
        Assert.Null(nulls.Input.TaxRate.Value);
        Assert.True(nulls.Input.DiscountCascade.HasValue);
        Assert.Null(nulls.Input.DiscountCascade.Value);
    }

    [Fact]
    public async Task Parse_AnEmptyCascadeIsAPresentEmptyList()
    {
        var query = await PurchasePricingPayload.Parse(Json(/*lang=json,strict*/ """{ "discount_cascade": [] }""")).EnsureAsync(new PassThrough(), CancellationToken.None);

        Assert.True(query.Input.DiscountCascade.HasValue);
        Assert.Empty(query.Input.DiscountCascade.Value!);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByFieldAndCascadeIndex()
    {
        var body = Json(/*lang=json,strict*/ """{ "quantity": "x", "unit_price": true, "discount_cascade": [1, "x", {}], "uom_conversion_factor": [], "exchange_rate": "fast", "tax_rate": {} }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => PurchasePricingPayload.Parse(body).EnsureAsync(new PassThrough(), CancellationToken.None));

        Assert.Equal(["discount_cascade.1", "discount_cascade.2", "exchange_rate", "quantity", "tax_rate", "unit_price", "uom_conversion_factor"], error.Errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(["The discount cascade.1 field must be a number."], error.Errors["discount_cascade.1"]);
    }

    [Fact]
    public async Task Parse_ACascadeThatIsNotAListIsReported()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => PurchasePricingPayload.Parse(Json(/*lang=json,strict*/ """{ "discount_cascade": "10" }""")).EnsureAsync(new PassThrough(), CancellationToken.None));

        Assert.Equal(["discount_cascade"], error.Errors.Keys);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<PreviewOrderPricingQuery>;
}
