// <copyright file="ProcurementDropshipDeliveryPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Dropshipments;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementDropshipDeliveryPayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var line = Guid.NewGuid();
        var body = Json($$"""{ "delivered_at": "2026-12-03T10:30:00Z", "delivery_proof_reference": " POD-1 ", "supplier_shipment_reference": "SHIP-1", "lines": [ { "purchase_order_line_id": "{{line}}", "quantity_delivered": "4.5" } ] }""");

        var command = await DropshipDeliveryPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Equal(Route, command.Id);
        var delivery = command.Delivery;
        Assert.Equal((new DateTime(2026, 12, 3, 10, 30, 0, DateTimeKind.Utc), "POD-1", "SHIP-1"), (delivery.DeliveredAt, delivery.DeliveryProofReference, delivery.SupplierShipmentReference));
        var row = Assert.Single(delivery.Lines!);
        Assert.Equal((line, 4.5m), (row.PurchaseOrderLineId, row.QuantityDelivered));
    }

    [Fact]
    public async Task Parse_ADayWithoutATimeIsMidnightUtc()
    {
        var command = await DropshipDeliveryPayload.Parse(Json(/*lang=json,strict*/ """{ "delivered_at": "2026-12-03" }""")).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Equal(new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc), command.Delivery.DeliveredAt);
    }

    [Fact]
    public async Task Parse_AnAbsentBodyHasNoFields()
    {
        var command = await DropshipDeliveryPayload.Parse(default).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Equal(new DropshipDeliveryInput(), command.Delivery);
    }

    [Fact]
    public async Task Parse_ExplicitNullsAreNull()
    {
        var body = Json(/*lang=json,strict*/ """{ "delivered_at": "", "delivery_proof_reference": null, "lines": [ { "purchase_order_line_id": null, "quantity_delivered": "" } ] }""");

        var command = await DropshipDeliveryPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Null(command.Delivery.DeliveredAt);
        var row = Assert.Single(command.Delivery.Lines!);
        Assert.Null(row.PurchaseOrderLineId);
        Assert.Null(row.QuantityDelivered);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var body = Json(/*lang=json,strict*/ """{ "delivered_at": "yesterday", "delivery_proof_reference": 1, "supplier_shipment_reference": [], "lines": [ { "purchase_order_line_id": "x", "quantity_delivered": "many" } ] }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => DropshipDeliveryPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None));

        Assert.Equal(["delivered_at", "delivery_proof_reference", "lines.0.purchase_order_line_id", "lines.0.quantity_delivered", "supplier_shipment_reference"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Parse_LinesThatAreNotAnArrayAreAnError()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => DropshipDeliveryPayload.Parse(Json(/*lang=json,strict*/ """{ "lines": "x" }""")).EnsureAsync(Route, new PassThrough(), CancellationToken.None));

        Assert.Equal(["lines"], error.Errors.Keys);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<RecordDropshipmentDeliveryCommand>;
}
