// <copyright file="ProcurementPurchaseReturnPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementPurchaseReturnPayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var ids = Enumerable.Range(0, 4).Select(_ => Guid.NewGuid()).ToArray();
        var body = Json($$"""{ "purchase_receipt_id": "{{ids[0]}}", "supplier_id": "{{ids[1]}}", "return_date": "2026-12-03", "return_type": " replacement ", "reason": " Defective ", "notes": " Pallet ", "lines": [ { "purchase_order_line_id": "{{ids[2]}}", "purchase_receipt_line_id": "{{ids[3]}}", "quantity_returned": "3", "unit_price": 9.5, "reason": " Cracked " } ] }""");

        var command = await PurchaseReturnPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        var input = command.Input;
        Assert.Equal(Route, command.Id);
        Assert.Equal((ids[0], ids[1], new DateOnly(2026, 12, 3), "replacement", "Defective", "Pallet"), (input.PurchaseReceiptId, input.SupplierId, input.ReturnDate, input.ReturnType, input.Reason, input.Notes));
        var line = Assert.Single(input.Lines!);
        Assert.Equal((ids[2], ids[3], 3m, 9.5m, "Cracked"), (line.PurchaseOrderLineId, line.PurchaseReceiptLineId, line.QuantityReturned, line.UnitPrice, line.Reason));
    }

    [Fact]
    public async Task Parse_AnAbsentBodyHasNoFields()
    {
        var command = await PurchaseReturnPayload.Parse(default).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        var input = command.Input;
        Assert.Null(input.PurchaseReceiptId);
        Assert.Null(input.SupplierId);
        Assert.Null(input.ReturnDate);
        Assert.Null(input.ReturnType);
        Assert.Null(input.Reason);
        Assert.Null(input.Notes);
        Assert.Null(input.Lines);
    }

    [Fact]
    public async Task Parse_ABodyThatIsNotAnObjectHasNoFields()
    {
        var command = await PurchaseReturnPayload.Parse(Json("[1]")).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Null(command.Input.Lines);
        Assert.Null(command.Input.ReturnDate);
    }

    [Fact]
    public async Task Parse_ExplicitNullsAndBlankTextAreNull()
    {
        var body = Json(/*lang=json,strict*/ """{ "purchase_receipt_id": null, "supplier_id": "", "return_date": " ", "reason": "  ", "lines": [ { "purchase_order_line_id": null, "quantity_returned": "", "unit_price": null, "reason": " " } ] }""");

        var command = await PurchaseReturnPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Null(command.Input.PurchaseReceiptId);
        Assert.Null(command.Input.SupplierId);
        Assert.Null(command.Input.ReturnDate);
        Assert.Null(command.Input.Reason);
        var line = Assert.Single(command.Input.Lines!);
        Assert.Null(line.PurchaseOrderLineId);
        Assert.Null(line.QuantityReturned);
        Assert.Null(line.UnitPrice);
        Assert.Null(line.Reason);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsOfTheHeaderByField()
    {
        var body = Json(/*lang=json,strict*/ """{ "purchase_receipt_id": "x", "supplier_id": "y", "return_date": "03/12/2026", "return_type": 5, "reason": [], "notes": {}, "lines": "x" }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => PurchaseReturnPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None));

        Assert.Equal(["lines", "notes", "purchase_receipt_id", "reason", "return_date", "return_type", "supplier_id"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsOfALineByIndexedField()
    {
        var body = Json(/*lang=json,strict*/ """{ "lines": [ { "purchase_order_line_id": "x", "purchase_receipt_line_id": "y", "quantity_returned": "abc", "unit_price": [], "reason": 1 } ] }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => PurchaseReturnPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None));

        Assert.Equal(["lines.0.purchase_order_line_id", "lines.0.purchase_receipt_line_id", "lines.0.quantity_returned", "lines.0.reason", "lines.0.unit_price"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<ReturnProcurementGoodsCommand>;
}
