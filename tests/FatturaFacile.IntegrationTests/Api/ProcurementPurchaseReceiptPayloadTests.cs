// <copyright file="ProcurementPurchaseReceiptPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementPurchaseReceiptPayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var ids = Enumerable.Range(0, 4).Select(_ => Guid.NewGuid()).ToArray();
        var body = Json($$"""{ "supplier_delivery_note_ref": " DN-1 ", "received_date": "2026-12-02", "warehouse_id": "{{ids[0]}}", "inspection_required": "1", "inspection_status": "passed", "notes": " Dock ", "receipt_number": "R-9", "lines": [ { "purchase_order_line_id": "{{ids[1]}}", "quantity_received": "5", "quantity_accepted": 4, "quantity_rejected": 1.5, "serial_numbers": ["A", "B"], "warehouse_bin_id": "{{ids[2]}}", "lot_number": " L-1 ", "serial_number": "S-1", "warehouse_location_id": "{{ids[3]}}", "rejection_reason": " Cracked " } ] }""");

        var command = await PurchaseReceiptPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        var input = command.Input;
        Assert.Equal(Route, command.Id);
        Assert.Equal(("DN-1", new DateOnly(2026, 12, 2), ids[0], true, "passed", "Dock", "R-9"), (input.SupplierDeliveryNoteRef, input.ReceivedDate, input.WarehouseId, input.InspectionRequired, input.InspectionStatus, input.Notes, input.ReceiptNumber));
        var line = Assert.Single(input.Lines!);
        Assert.Equal((ids[1], 5m, 4m, 1.5m), (line.PurchaseOrderLineId, line.QuantityReceived, line.QuantityAccepted, line.QuantityRejected));
        Assert.Equal(["A", "B"], line.SerialNumbers);
        Assert.Equal((ids[2], "L-1", "S-1", ids[3], "Cracked"), (line.WarehouseBinId, line.LotNumber, line.SerialNumber, line.WarehouseLocationId, line.RejectionReason));
    }

    /// <summary>The over-tolerance approval is a domain input that the HTTP body does not carry: it is always false.</summary>
    /// <returns>A task that completes when the checks are done.</returns>
    [Fact]
    public async Task Parse_NeverReadsTheOverToleranceApprovalFromTheBody()
    {
        var command = await PurchaseReceiptPayload.Parse(Json(/*lang=json,strict*/ """{ "over_tolerance_approved": true }""")).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.False(command.Input.OverToleranceApproved);
    }

    [Fact]
    public async Task Parse_NonStringSerialNumbersAreWrittenAsText()
    {
        var command = await PurchaseReceiptPayload.Parse(Json(/*lang=json,strict*/ """{ "lines": [ { "serial_numbers": ["A", 7, true, null] } ] }""")).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Equal(["A", "7", "True", string.Empty], Assert.Single(command.Input.Lines!).SerialNumbers);
    }

    [Fact]
    public async Task Parse_AnAbsentBodyHasNoFields()
    {
        var command = await PurchaseReceiptPayload.Parse(default).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        var input = command.Input;
        Assert.Null(input.SupplierDeliveryNoteRef);
        Assert.Null(input.ReceivedDate);
        Assert.Null(input.WarehouseId);
        Assert.False(input.InspectionRequired);
        Assert.Null(input.InspectionStatus);
        Assert.Null(input.Notes);
        Assert.Null(input.ReceiptNumber);
        Assert.Null(input.Lines);
    }

    [Fact]
    public async Task Parse_ABodyThatIsNotAnObjectHasNoFields()
    {
        var command = await PurchaseReceiptPayload.Parse(Json("[1]")).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Null(command.Input.Lines);
        Assert.Null(command.Input.ReceivedDate);
    }

    [Fact]
    public async Task Parse_ExplicitNullsAndBlankTextAreNull()
    {
        var body = Json(/*lang=json,strict*/ """{ "supplier_delivery_note_ref": " ", "received_date": null, "warehouse_id": "", "inspection_required": null, "lines": [ { "purchase_order_line_id": null, "quantity_received": "", "serial_numbers": null, "lot_number": "  " } ] }""");

        var command = await PurchaseReceiptPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Null(command.Input.SupplierDeliveryNoteRef);
        Assert.Null(command.Input.ReceivedDate);
        Assert.Null(command.Input.WarehouseId);
        Assert.False(command.Input.InspectionRequired);
        var line = Assert.Single(command.Input.Lines!);
        Assert.Null(line.PurchaseOrderLineId);
        Assert.Null(line.QuantityReceived);
        Assert.Null(line.SerialNumbers);
        Assert.Null(line.LotNumber);
    }

    [Fact]
    public async Task Parse_NeverReadsTheOverToleranceApprovalLikeLaravel()
    {
        var body = Json(/*lang=json,strict*/ """{ "over_tolerance_approved": true, "lines": [ { "over_tolerance_approved": true } ] }""");

        var command = await PurchaseReceiptPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.False(command.Input.OverToleranceApproved);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsOfTheHeaderByField()
    {
        var body = Json(/*lang=json,strict*/ """{ "supplier_delivery_note_ref": 1, "received_date": "01/02/2026", "warehouse_id": "x", "inspection_required": "maybe", "inspection_status": [], "notes": 5, "receipt_number": {}, "lines": "x" }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => PurchaseReceiptPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None));

        Assert.Equal(["inspection_required", "inspection_status", "lines", "notes", "receipt_number", "received_date", "supplier_delivery_note_ref", "warehouse_id"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsOfALineByIndexedField()
    {
        var body = Json(/*lang=json,strict*/ """{ "lines": [ { "purchase_order_line_id": "x", "quantity_received": "abc", "quantity_accepted": [], "quantity_rejected": {}, "serial_numbers": "A", "warehouse_bin_id": "y", "lot_number": 1, "serial_number": 2, "warehouse_location_id": "z", "rejection_reason": 3 } ] }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => PurchaseReceiptPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None));

        Assert.Equal(
            ["lines.0.lot_number", "lines.0.purchase_order_line_id", "lines.0.quantity_accepted", "lines.0.quantity_received", "lines.0.quantity_rejected", "lines.0.rejection_reason", "lines.0.serial_number", "lines.0.serial_numbers", "lines.0.warehouse_bin_id", "lines.0.warehouse_location_id"],
            error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<ReceiveProcurementGoodsCommand>;
}
