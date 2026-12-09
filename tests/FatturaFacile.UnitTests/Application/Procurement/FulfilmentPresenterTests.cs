// <copyright file="FulfilmentPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class FulfilmentPresenterTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void MapDispatch_CopiesTheDispatchAndParsesItsMetadata()
    {
        var order = _harness.AddFulfilmentOrder();
        var at = new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);
        var user = Guid.NewGuid();
        var dispatch = new PurchaseOrderDispatch(order.Id, "email", "EMAIL-PO-1-ABCD1234", at);
        dispatch.Describe("buyer@acme.test", user, /*lang=json,strict*/ """{"po_status":"sent"}""");

        var dto = FulfilmentPresenter.MapDispatch(dispatch);

        Assert.Equal((dispatch.Id, order.Id, "email", "sent", "buyer@acme.test", "EMAIL-PO-1-ABCD1234", user, at), (dto.Id, dto.PurchaseOrderId, dto.Channel, dto.Status, dto.Recipient, dto.MessageReference, dto.DispatchedBy, dto.DispatchedAt));
        Assert.Equal("sent", dto.Metadata!.Value.GetProperty("po_status").GetString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void MapDispatch_HasNoMetadataWhenTheStoredTextIsBlank(string? metadata)
    {
        var order = _harness.AddFulfilmentOrder();
        var dispatch = _harness.AddDispatch(order, "pdf");
        dispatch.Describe(null, null, metadata);

        var dto = FulfilmentPresenter.MapDispatch(dispatch);

        Assert.Null(dto.Metadata);
        Assert.Null(dto.Recipient);
        Assert.Null(dto.DispatchedBy);
    }

    [Fact]
    public void MapDispatch_RejectsAMissingDispatch() => Assert.Throws<ArgumentNullException>(() => FulfilmentPresenter.MapDispatch(null!));

    [Fact]
    public void MapReminder_CopiesTheReminderAndReadsTheOverdueLines()
    {
        var order = _harness.AddFulfilmentOrder();
        var lines = new[] { Guid.NewGuid(), Guid.NewGuid() };
        var user = Guid.NewGuid();
        var at = new DateTime(2026, 12, 4, 7, 0, 0, DateTimeKind.Utc);
        var reminder = new PurchaseOrderReminder(order.Id, 2, "edi", PurchaseOrderReminder.ManualTrigger, 4, JsonSerializer.Serialize(lines), "REM-PO-1-2-AB12CD");
        reminder.Record(at, user);

        var dto = FulfilmentPresenter.MapReminder(reminder);

        Assert.Equal((reminder.Id, order.Id, 2, "edi", "manual", 4, "REM-PO-1-2-AB12CD", user, at), (dto.Id, dto.PurchaseOrderId, dto.Level, dto.Channel, dto.Trigger, dto.DaysOverdue, dto.MessageReference, dto.SentBy, dto.SentAt));
        Assert.Equal(lines, dto.OverdueLineIds);
    }

    [Fact]
    public void MapReminder_ReadsAJsonNullAsNoLines()
    {
        var order = _harness.AddFulfilmentOrder();
        var reminder = new PurchaseOrderReminder(order.Id, 1, "email", PurchaseOrderReminder.AutoTrigger, 1, "null", "REM-1");

        Assert.Empty(FulfilmentPresenter.MapReminder(reminder).OverdueLineIds);
    }

    [Fact]
    public void MapReminder_RejectsAMissingReminder() => Assert.Throws<ArgumentNullException>(() => FulfilmentPresenter.MapReminder(null!));

    [Fact]
    public void MapConfirmation_CopiesTheConfirmationAndFormatsTheLines()
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order, quantity: 10m, unitPrice: 5m);
        var confirmation = _harness.AddConfirmation(order, "SC-7", ConfirmationReviewStatuses.Pending, (line, 12m, 6m, "2026-12-20"));
        var rows = _harness.Repository<PurchaseOrderConfirmationLine>().Items.ToList();

        var dto = FulfilmentPresenter.MapConfirmation(confirmation, rows);

        Assert.Equal((confirmation.Id, order.Id, "SC-7", true, true, ConfirmationReviewStatuses.Pending, "0.00", "0.0000"), (dto.Id, dto.PurchaseOrderId, dto.ConfirmationNumber, dto.HasVariance, dto.RequiresReview, dto.ReviewStatus, dto.PriceVarianceTotal, dto.QuantityVarianceTotal));
        Assert.Equal(TestDays.Of("2026-12-02"), dto.ConfirmedAt);
        var row = Assert.Single(dto.Lines);
        Assert.Equal((line.Id, "10.0000", "12.0000", "5.0000", "6.0000", "2.0000", "1.0000", TestDays.Of("2026-12-20")), (row.PurchaseOrderLineId, row.OrderedQuantity, row.ConfirmedQuantity, row.OrderedUnitPrice, row.ConfirmedUnitPrice, row.QuantityVariance, row.PriceVariance, row.ConfirmedDeliveryDate));
        Assert.Equal(("2.0000", "0.0000", "0.00", 0), (row.QuantityVarianceBase, row.PriceVariancePercent, row.LineTotalVariance, row.DeliveryDelayDays));
        Assert.Null(row.VarianceReason);
    }

    [Fact]
    public void MapConfirmation_CarriesTheReviewOutcome()
    {
        var order = _harness.AddFulfilmentOrder();
        var confirmation = _harness.AddConfirmation(order, "SC-8", ConfirmationReviewStatuses.Rejected);

        var dto = FulfilmentPresenter.MapConfirmation(confirmation, []);

        Assert.Equal((ConfirmationReviewStatuses.Rejected, "No"), (dto.ReviewStatus, dto.RejectionReason));
        Assert.NotNull(dto.ReviewedAt);
        Assert.Empty(dto.Lines);
    }

    [Fact]
    public void MapConfirmation_RejectsMissingArguments()
    {
        var order = _harness.AddFulfilmentOrder();
        var confirmation = _harness.AddConfirmation(order);

        Assert.Throws<ArgumentNullException>(() => FulfilmentPresenter.MapConfirmation(null!, []));
        Assert.Throws<ArgumentNullException>(() => FulfilmentPresenter.MapConfirmation(confirmation, null!));
    }

    [Fact]
    public void MapReceipt_WithoutLinesOmitsThem()
    {
        var order = _harness.AddFulfilmentOrder();
        var receipt = _harness.AddPurchaseReceipt(order, "RCV-9");
        var warehouse = Guid.NewGuid();
        receipt.Describe("DN-9", warehouse, inspectionRequired: true, inspectionStatus: null, notes: "Dented");

        var dto = FulfilmentPresenter.MapReceipt(receipt, lines: null);

        Assert.Equal((receipt.Id, "RCV-9", order.Id, "DN-9", TestDays.Of("2026-12-02"), _harness.ActingUser, warehouse, true, PurchaseReceipt.PendingInspection, "0.00"), (dto.Id, dto.ReceiptNumber, dto.PurchaseOrderId, dto.SupplierDeliveryNoteRef, dto.ReceivedDate, dto.ReceivedByUserId, dto.WarehouseId, dto.InspectionRequired, dto.InspectionStatus, dto.LandedCostAmount));
        Assert.Null(dto.Lines);
    }

    [Fact]
    public void MapReceipt_FormatsTheLinesAndReadsTheirSerialNumbers()
    {
        var order = _harness.AddFulfilmentOrder();
        var orderLine = _harness.AddFulfilmentLine(order);
        var receipt = _harness.AddPurchaseReceipt(order);
        var listed = _harness.AddPurchaseReceiptLine(receipt, orderLine, 5m, 4m, 1m);
        listed.Trace("LOT-1", "S1", """["A","B"]""", Guid.NewGuid(), "Scratched");
        listed.Value(2.5m, inspectionRequired: true);
        var single = _harness.AddPurchaseReceiptLine(receipt, orderLine);
        single.Trace(null, "S2", null, null, null);
        var none = _harness.AddPurchaseReceiptLine(receipt, orderLine);
        var jsonNull = _harness.AddPurchaseReceiptLine(receipt, orderLine);
        jsonNull.Trace(null, "Z", "null", null, null);

        var dto = FulfilmentPresenter.MapReceipt(receipt, [listed, single, none, jsonNull]);

        var rows = dto.Lines!;
        Assert.Equal(4, rows.Count);
        Assert.Equal((listed.Id, orderLine.Id, "5.0000", "4.0000", "1.0000", "0.0000", "0.0000", "2.5000", "pending", "LOT-1", "Scratched"), (rows[0].Id, rows[0].PurchaseOrderLineId, rows[0].QuantityReceived, rows[0].QuantityAccepted, rows[0].QuantityRejected, rows[0].QuantityReleased, rows[0].QuantityReturned, rows[0].UnitCost, rows[0].InspectionStatus, rows[0].LotNumber, rows[0].RejectionReason));
        Assert.Equal(["A", "B"], rows[0].SerialNumbers);
        Assert.Equal(["S2"], rows[1].SerialNumbers);
        Assert.Empty(rows[2].SerialNumbers);
        Assert.Equal(["Z"], rows[3].SerialNumbers);
        Assert.Null(rows[1].UnitCost);
        Assert.Equal(PurchaseReceiptLine.NotRequiredInspection, rows[1].InspectionStatus);
    }

    [Fact]
    public void MapReceipt_RejectsAMissingReceipt() => Assert.Throws<ArgumentNullException>(() => FulfilmentPresenter.MapReceipt(null!, null));

    [Fact]
    public void MapReturn_CopiesTheReturnAndItsLines()
    {
        var order = _harness.AddFulfilmentOrder();
        var supplier = order.SupplierId;
        var orderLine = _harness.AddFulfilmentLine(order);
        var purchaseReturn = new PurchaseReturn(order.Id, supplier, "RTV-1", TestDays.Of("2026-12-03"), Guid.NewGuid());
        purchaseReturn.Open(credit: true, receiptId: null, "Damaged", notes: null, _harness.Now);
        purchaseReturn.SetTotal(12.5m);
        var receiptLine = Guid.NewGuid();
        var row = new PurchaseReturnLine(purchaseReturn.Id, orderLine.Id, 2m, 5m, 10m);
        row.Describe(receiptLine, "Broken");

        var withLines = FulfilmentPresenter.MapReturn(purchaseReturn, [row]);
        var withoutLines = FulfilmentPresenter.MapReturn(purchaseReturn, lines: null);

        Assert.Equal((purchaseReturn.Id, "RTV-1", order.Id, supplier, TestDays.Of("2026-12-03"), PurchaseReturnStatuses.CreditRequested, 12.5m, "Damaged"), (withLines.Id, withLines.ReturnNumber, withLines.PurchaseOrderId, withLines.SupplierId, withLines.ReturnDate, withLines.Status, withLines.TotalAmount, withLines.Reason));
        var line = Assert.Single(withLines.Lines!);
        Assert.Equal((row.Id, purchaseReturn.Id, orderLine.Id, receiptLine, "2.0000", "5.0000", "10.00", "Broken"), (line.Id, line.PurchaseReturnId, line.PurchaseOrderLineId, line.PurchaseReceiptLineId, line.QuantityReturned, line.UnitPrice, line.LineTotal, line.Reason));
        Assert.Null(withoutLines.Lines);
    }

    [Fact]
    public void MapReturn_RejectsAMissingReturn() => Assert.Throws<ArgumentNullException>(() => FulfilmentPresenter.MapReturn(null!, null));
}
