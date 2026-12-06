// <copyright file="GoodsReceiptInspectorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GoodsReceiptInspectorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task InspectAsync_ReleasingEverythingPassesTheLineAndTheReceipt()
    {
        var (receipt, lines) = Receipt(10m);

        var all = await Inspect(receipt, Results((lines[0].Id, 10m, "Fine")));

        Assert.Equal(lines.Count, all.Count);
        Assert.Equal((PurchaseReceiptLine.PassedInspection, 10m, "Fine"), (lines[0].InspectionStatus, lines[0].QuantityReleased, lines[0].InspectionNotes));
        Assert.Equal((PurchaseReceipt.PassedInspection, (DateTime?)_harness.Now, (Guid?)_harness.ActingUser), (receipt.InspectionStatus, receipt.InspectedAt, receipt.InspectedBy));
    }

    [Fact]
    public async Task InspectAsync_ReleasingNothingFailsTheLineAndTheReceipt()
    {
        var (receipt, lines) = Receipt(10m);

        _ = await Inspect(receipt, Results((lines[0].Id, 0m, null)));

        Assert.Equal((PurchaseReceiptLine.FailedInspection, PurchaseReceipt.FailedInspection), (lines[0].InspectionStatus, receipt.InspectionStatus));
    }

    [Fact]
    public async Task InspectAsync_MixedOutcomesMakeTheReceiptConditional()
    {
        var (receipt, lines) = Receipt(10m, 5m);

        _ = await Inspect(receipt, Results((lines[0].Id, 4m, null), (lines[1].Id, 5m, null)));

        Assert.Equal((PurchaseReceiptLine.PartialInspection, PurchaseReceiptLine.PassedInspection), (lines[0].InspectionStatus, lines[1].InspectionStatus));
        Assert.Equal(PurchaseReceipt.ConditionalInspection, receipt.InspectionStatus);
    }

    [Fact]
    public async Task InspectAsync_TheReceiptStaysPendingWhileALineWaits()
    {
        var (receipt, lines) = Receipt(10m, 5m);

        _ = await Inspect(receipt, Results((lines[0].Id, 10m, null)));

        Assert.Equal((PurchaseReceipt.PendingInspection, null, (Guid?)_harness.ActingUser), (receipt.InspectionStatus, receipt.InspectedAt, receipt.InspectedBy));
        Assert.True(lines[1].IsInspectionPending);
    }

    [Fact]
    public async Task InspectAsync_ASecondInspectionCompletesTheReceipt()
    {
        var (receipt, lines) = Receipt(10m, 5m);
        _ = await Inspect(receipt, Results((lines[0].Id, 10m, null)));

        _ = await Inspect(receipt, Results((lines[1].Id, 5m, null)));

        Assert.Equal((PurchaseReceipt.PassedInspection, (DateTime?)_harness.Now), (receipt.InspectionStatus, receipt.InspectedAt));
    }

    [Fact]
    public async Task InspectAsync_WhatWentBackToTheSupplierCannotBeReleased()
    {
        var (receipt, lines) = Receipt(10m);
        lines[0].RecordReturned(4m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Inspect(receipt, Results((lines[0].Id, 7m, null))));

        Assert.Equal(["results.0.quantity_released"], error.Errors.Keys);
        Assert.Contains("between 0 and 6.0000", error.Errors["results.0.quantity_released"][0], StringComparison.Ordinal);
        Assert.True(lines[0].IsInspectionPending);
    }

    [Fact]
    public async Task InspectAsync_ReleasesWhatIsLeftInQuarantine()
    {
        var (receipt, lines) = Receipt(10m);
        lines[0].RecordReturned(4m);

        _ = await Inspect(receipt, Results((lines[0].Id, 6m, null)));

        Assert.Equal(PurchaseReceiptLine.PassedInspection, lines[0].InspectionStatus);
    }

    [Fact]
    public async Task InspectAsync_RefusesAReceiptThatNeedsNoInspection()
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order);
        var receipt = _harness.AddPurchaseReceipt(order);
        var row = _harness.AddPurchaseReceiptLine(receipt, line);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Inspect(receipt, Results((row.Id, 1m, null))));

        Assert.Equal(["inspection"], error.Errors.Keys);
    }

    [Fact]
    public async Task InspectAsync_RefusesALineOfAnotherReceipt()
    {
        var (receipt, _) = Receipt(10m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Inspect(receipt, Results((Guid.NewGuid(), 1m, null))));

        Assert.Equal(["results.0.purchase_receipt_line_id"], error.Errors.Keys);
        Assert.Contains("Result 1 names a line of another receipt", error.Errors["results.0.purchase_receipt_line_id"][0], StringComparison.Ordinal);
    }

    [Fact]
    public async Task InspectAsync_RefusesALineThatWasAlreadyInspected()
    {
        var (receipt, lines) = Receipt(10m, 5m);
        _ = await Inspect(receipt, Results((lines[0].Id, 10m, null)));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Inspect(receipt, Results((lines[1].Id, 5m, null), (lines[0].Id, 1m, null))));

        Assert.Equal(["results.1.purchase_receipt_line_id"], error.Errors.Keys);
        Assert.Contains("Result 2: the line was already inspected", error.Errors["results.1.purchase_receipt_line_id"][0], StringComparison.Ordinal);
    }

    [Fact]
    public async Task InspectAsync_RefusesMissingArguments()
    {
        var (receipt, _) = Receipt(10m);
        var inspector = _harness.Service<GoodsReceiptInspector>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => inspector.InspectAsync(null!, new InspectionInput(), _harness.ActingUser, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => inspector.InspectAsync(receipt, null!, _harness.ActingUser, CancellationToken.None));
    }

    private static InspectionInput Results(params (Guid Line, decimal Released, string? Notes)[] rows) =>
        new() { Results = [.. rows.Select(r => new InspectionResultInput { PurchaseReceiptLineId = r.Line, QuantityReleased = r.Released, Notes = r.Notes })] };

    private (PurchaseReceipt Receipt, IReadOnlyList<PurchaseReceiptLine> Lines) Receipt(params decimal[] accepted)
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order, accepted.Sum());
        return _harness.AddInspectionReceipt(order, line, "RCV-INS", accepted);
    }

    private Task<IReadOnlyList<PurchaseReceiptLine>> Inspect(PurchaseReceipt receipt, InspectionInput input) =>
        _harness.Service<GoodsReceiptInspector>().InspectAsync(receipt, input, _harness.ActingUser, CancellationToken.None);
}
