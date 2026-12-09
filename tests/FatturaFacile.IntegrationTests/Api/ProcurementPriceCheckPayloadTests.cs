// <copyright file="ProcurementPriceCheckPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.PriceChecks;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementPriceCheckPayloadTests
{
    [Fact]
    public async Task Parse_ReadsTheOrderTheDayTheToleranceAndTheLines()
    {
        var order = Guid.NewGuid();
        var body = Json($$"""{ "purchase_order_id": "{{order}}", "date": "2026-12-01", "tolerance_percent": 2.5, "lines": [ { "code": "PN-1", "description": "Bolt", "quantity": 3, "unit_price": 4.5 } ] }""");

        var query = await PriceCheckPayload.Parse(body).EnsureAsync(new PassThrough(), CancellationToken.None);

        Assert.Equal((order, new DateOnly(2026, 12, 1), 2.5m), (query.Input.PurchaseOrderId, query.Input.Date, query.Input.TolerancePercent));
        var line = Assert.Single(query.Input.Lines!);
        Assert.Equal(("PN-1", "Bolt", 3m, 4.5m), (line.Code, line.Description, line.Quantity, line.UnitPrice));
    }

    [Fact]
    public async Task Parse_AnAbsentBodyHasNoFields()
    {
        var query = await PriceCheckPayload.Parse(default).EnsureAsync(new PassThrough(), CancellationToken.None);

        Assert.Null(query.Input.PurchaseOrderId);
        Assert.Null(query.Input.Lines);
    }

    [Fact]
    public async Task Parse_ReadsTheInvoiceReference()
    {
        var invoice = Guid.NewGuid();

        var payload = PriceCheckPayload.Parse(Json($$"""{ "passive_invoice_id": "{{invoice}}" }"""));

        Assert.Equal(invoice, payload.Input.PassiveInvoiceId);
        _ = await payload.EnsureAsync(new PassThrough(), CancellationToken.None);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsOfTheFieldsAndTheLines()
    {
        var body = Json(/*lang=json,strict*/ """{ "purchase_order_id": 5, "tolerance_percent": "x", "lines": [ { "code": 1, "unit_price": "y" } ] }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => PriceCheckPayload.Parse(body).EnsureAsync(new PassThrough(), CancellationToken.None));

        Assert.Contains("purchase_order_id", error.Errors.Keys);
        Assert.Contains("tolerance_percent", error.Errors.Keys);
        Assert.Contains("lines.0.code", error.Errors.Keys);
        Assert.Contains("lines.0.unit_price", error.Errors.Keys);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<CheckPurchasePricesQuery>;
}
