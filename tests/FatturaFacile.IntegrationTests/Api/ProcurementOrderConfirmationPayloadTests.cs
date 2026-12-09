// <copyright file="ProcurementOrderConfirmationPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementOrderConfirmationPayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var lineId = Guid.NewGuid();
        var body = Json($$"""{ "confirmation_number": " SC-1 ", "confirmed_at": "2026-12-02", "confirmed_delivery_date": "2026-12-20", "notes": " Thanks ", "lines": [ { "purchase_order_line_id": "{{lineId}}", "confirmed_quantity": "8", "confirmed_unit_price": 12.5, "confirmed_delivery_date": "2026-12-25", "variance_reason": " Short " } ] }""");

        var command = await OrderConfirmationPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Equal(Route, command.Id);
        Assert.Equal(("SC-1", "2026-12-02", "2026-12-20", "Thanks"), (command.Input.ConfirmationNumber, command.Input.ConfirmedAt, command.Input.ConfirmedDeliveryDate, command.Input.Notes));
        var line = Assert.Single(command.Input.Lines!);
        Assert.Equal((lineId, 8m, 12.5m, "2026-12-25", "Short"), (line.PurchaseOrderLineId, line.ConfirmedQuantity, line.ConfirmedUnitPrice, line.ConfirmedDeliveryDate, line.VarianceReason));
    }

    [Fact]
    public async Task Parse_AnAbsentBodyHasNoFields()
    {
        var command = await OrderConfirmationPayload.Parse(default).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Null(command.Input.ConfirmationNumber);
        Assert.Null(command.Input.ConfirmedAt);
        Assert.Null(command.Input.ConfirmedDeliveryDate);
        Assert.Null(command.Input.Notes);
        Assert.Null(command.Input.Lines);
    }

    [Fact]
    public async Task Parse_ABodyThatIsNotAnObjectHasNoFields()
    {
        var command = await OrderConfirmationPayload.Parse(Json("[1]")).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Null(command.Input.ConfirmationNumber);
        Assert.Null(command.Input.Lines);
    }

    [Fact]
    public async Task Parse_ExplicitNullsAndBlankTextAreNull()
    {
        var body = Json(/*lang=json,strict*/ """{ "confirmation_number": "  ", "confirmed_at": null, "notes": "", "lines": [ { "purchase_order_line_id": null, "confirmed_quantity": "", "confirmed_unit_price": null, "variance_reason": "  " } ] }""");

        var command = await OrderConfirmationPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Null(command.Input.ConfirmationNumber);
        Assert.Null(command.Input.ConfirmedAt);
        Assert.Null(command.Input.Notes);
        var line = Assert.Single(command.Input.Lines!);
        Assert.Null(line.PurchaseOrderLineId);
        Assert.Null(line.ConfirmedQuantity);
        Assert.Null(line.ConfirmedUnitPrice);
        Assert.Null(line.ConfirmedDeliveryDate);
        Assert.Null(line.VarianceReason);
    }

    [Fact]
    public async Task Parse_ANullLinesFieldIsNoLines()
    {
        var command = await OrderConfirmationPayload.Parse(Json(/*lang=json,strict*/ """{ "lines": null }""")).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Null(command.Input.Lines);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsOfTheHeaderByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => OrderConfirmationPayload.Parse(Json(/*lang=json,strict*/ """{ "confirmation_number": 1, "confirmed_at": [], "confirmed_delivery_date": {}, "notes": 5, "lines": "x" }""")).EnsureAsync(Route, new PassThrough(), CancellationToken.None));

        Assert.Equal(["confirmation_number", "confirmed_at", "confirmed_delivery_date", "lines", "notes"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsOfALineByIndexedField()
    {
        var body = Json(/*lang=json,strict*/ """{ "lines": [ { "purchase_order_line_id": "x", "confirmed_quantity": "abc" }, { "confirmed_unit_price": [], "confirmed_delivery_date": 5, "variance_reason": 7 } ] }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => OrderConfirmationPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None));

        Assert.Equal(["lines.0.confirmed_quantity", "lines.0.purchase_order_line_id", "lines.1.confirmed_delivery_date", "lines.1.confirmed_unit_price", "lines.1.variance_reason"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<RecordOrderConfirmationCommand>;
}
