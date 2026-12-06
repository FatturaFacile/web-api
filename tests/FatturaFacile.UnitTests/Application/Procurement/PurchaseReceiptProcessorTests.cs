// <copyright file="PurchaseReceiptProcessorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.Settings;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

#pragma warning disable IDE0042 // The recorded event is read member by member.

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseReceiptProcessorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task ProcessAsync_RejectsNullArguments()
    {
        var processor = _harness.Service<PurchaseReceiptProcessor>();
        var order = _harness.AddFulfilmentOrder();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => processor.ProcessAsync(null!, new ReceiptInput(), _harness.ActingUser, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => processor.ProcessAsync(order, null!, _harness.ActingUser, CancellationToken.None));
    }

    [Fact]
    public async Task ProcessAsync_ReceivingEverythingWritesTheReceiptAndCompletesTheOrder()
    {
        var (order, line) = Order();
        var company = Guid.NewGuid();
        order.AssignCompany(company);
        var input = new ReceiptInput
        {
            SupplierDeliveryNoteRef = "DN-7",
            ReceivedDate = TestDays.Of("2026-12-05"),
            Notes = "Pallet",
            Lines = [new ReceiptLineInput { PurchaseOrderLineId = line.Id, QuantityReceived = 10m }],
        };

        var (receipt, lines) = await Receive(order, input);

        Assert.Equal(("PO-2026-0001", order.Id, "DN-7", TestDays.Of("2026-12-05"), _harness.ActingUser), (receipt.ReceiptNumber, receipt.PurchaseOrderId, receipt.SupplierDeliveryNoteRef, receipt.ReceivedDate, receipt.ReceivedByUserId));
        Assert.Equal((_harness.Tenant, company, "passed", "Pallet"), (receipt.TenantId, receipt.CompanyId, receipt.InspectionStatus, receipt.Notes));
        var written = Assert.Single(lines);
        Assert.Equal((10m, 10m, 0m, 5m, "not_required"), (written.QuantityReceived, written.QuantityAccepted, written.QuantityRejected, written.UnitCost, written.InspectionStatus));
        Assert.Equal(_harness.Tenant, written.TenantId);
        Assert.Equal((10m, 10m, true), (line.QuantityReceived, line.QuantityBaseReceived, line.IsClosed));
        Assert.Equal(PurchaseOrderStatus.Received, order.Status);
        Assert.Same(receipt, Assert.Single(_harness.Repository<PurchaseReceipt>().Added));
        Assert.Same(written, Assert.Single(_harness.Repository<PurchaseReceiptLine>().Added));
        var recorded = Assert.Single(_harness.Events);
        Assert.Equal(("goods_received", order.Id), (recorded.Name, recorded.DocumentId));
        Assert.Equal("PO-2026-0001", recorded.Payload!["receipt_number"]);
        Assert.Equal(1, (int)recorded.Payload["lines_count"]!);
    }

    [Fact]
    public async Task ProcessAsync_APartialReceiptMovesTheOrderToPartiallyReceived()
    {
        var (order, line) = Order();

        var (_, lines) = await Receive(order, Input(Line(line, 4m)));

        Assert.Equal(PurchaseOrderStatus.PartiallyReceived, order.Status);
        Assert.Equal((4m, false), (line.QuantityReceived, line.IsClosed));
        Assert.Equal(4m, Assert.Single(lines).QuantityAccepted);
    }

    [Fact]
    public async Task ProcessAsync_SuccessiveReceiptsAccumulateAndTheLastOneCompletesTheOrder()
    {
        var (order, line) = Order();

        _ = await Receive(order, Input(Line(line, 4m)));
        _ = await Receive(order, Input(Line(line, 6m)));

        Assert.Equal((10m, true), (line.QuantityReceived, line.IsClosed));
        Assert.Equal(PurchaseOrderStatus.Received, order.Status);
        Assert.Equal("PO-2026-0002", _harness.Repository<PurchaseReceipt>().Items[1].ReceiptNumber);
    }

    [Fact]
    public async Task ProcessAsync_AnOrderStaysOpenWhileAnotherLineIsOpen()
    {
        var (order, line) = Order();
        var other = _harness.AddFulfilmentLine(order, 5m);

        _ = await Receive(order, Input(Line(line, 10m)));

        Assert.Equal(PurchaseOrderStatus.PartiallyReceived, order.Status);
        Assert.False(other.IsClosed);
    }

    [Fact]
    public async Task ProcessAsync_WithoutLinesWritesAnEmptyReceiptAndKeepsTheStatus()
    {
        var (order, _) = Order();

        var (receipt, lines) = await Receive(order, new ReceiptInput { ReceivedDate = TestDays.Of("2026-12-05"), Lines = null });

        Assert.Empty(lines);
        Assert.Equal(PurchaseOrderStatus.Approved, order.Status);
        Assert.Equal(0, (int)_harness.Events.Single().Payload!["lines_count"]!);
        Assert.NotNull(receipt);
    }

    [Fact]
    public async Task ProcessAsync_AnOrderWithoutLinesBecomesReceived()
    {
        var order = _harness.AddFulfilmentOrder();

        _ = await Receive(order, new ReceiptInput { ReceivedDate = TestDays.Of("2026-12-05") });

        Assert.Equal(PurchaseOrderStatus.Received, order.Status);
    }

    [Fact]
    public async Task ProcessAsync_TheAcceptedQuantityDefaultsToTheReceivedLessTheRejected()
    {
        var (order, line) = Order();
        var input = Input(new ReceiptLineInput { PurchaseOrderLineId = line.Id, QuantityReceived = 10m, QuantityRejected = 2m, RejectionReason = "Damaged" });

        var (_, lines) = await Receive(order, input);

        var written = Assert.Single(lines);
        Assert.Equal((8m, 2m, "Damaged"), (written.QuantityAccepted, written.QuantityRejected, written.RejectionReason));
        Assert.Equal(8m, line.QuantityReceived);
    }

    [Fact]
    public async Task ProcessAsync_ExplicitAcceptedAndRejectedQuantitiesAreRounded()
    {
        var (order, line) = Order();
        var input = Input(new ReceiptLineInput { PurchaseOrderLineId = line.Id, QuantityReceived = 5.00004m, QuantityAccepted = 3m, QuantityRejected = 2m });

        var (_, lines) = await Receive(order, input);

        var written = Assert.Single(lines);
        Assert.Equal((5m, 3m, 2m), (written.QuantityReceived, written.QuantityAccepted, written.QuantityRejected));
    }

    [Fact]
    public async Task ProcessAsync_RefusesQuantitiesThatDoNotAddUp()
    {
        var (order, line) = Order();
        var input = Input(new ReceiptLineInput { PurchaseOrderLineId = line.Id, QuantityReceived = 10m, QuantityAccepted = 5m, QuantityRejected = 2m });

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Receive(order, input));

        Assert.Equal("Line 1: accepted and rejected quantities must add up to the received quantity.", Only(error, "lines.0.quantity_accepted"));
    }

    [Fact]
    public async Task ProcessAsync_RefusesALineThatBelongsToAnotherOrder()
    {
        var (order, line) = Order();
        var other = _harness.AddFulfilmentOrder();
        var foreign = _harness.AddFulfilmentLine(other);
        var input = Input(Line(line, 1m), Line(foreign, 1m));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Receive(order, input));

        Assert.Equal("Line 2 does not belong to the purchase order.", Only(error, "lines.1.purchase_order_line_id"));
    }

    [Fact]
    public async Task ProcessAsync_RefusesALineWithoutAnIdentifier()
    {
        var (order, _) = Order();
        var input = Input(new ReceiptLineInput { PurchaseOrderLineId = null, QuantityReceived = 1m });

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Receive(order, input));

        Assert.Equal("Line 1 does not belong to the purchase order.", Only(error, "lines.0.purchase_order_line_id"));
    }

    [Fact]
    public async Task ProcessAsync_ReceivingBeyondTheDefaultToleranceIsRefused()
    {
        var (order, line) = Order();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Receive(order, Input(Line(line, 11m))));

        Assert.Equal("Line 1: the received quantity exceeds the ordered quantity beyond the 0.00% tolerance.", Only(error, "lines.0.quantity_accepted"));
    }

    [Fact]
    public async Task ProcessAsync_TheSupplierToleranceAllowsAnOverReceiptUpToItsLimit()
    {
        var (order, line) = Order(configure: s => s.SetTolerances(10m, null));

        _ = await Receive(order, Input(Line(line, 11m)));
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Receive(order, Input(Line(line, 1m))));

        Assert.Equal(11m, line.QuantityReceived);
        Assert.Equal("Line 1: the received quantity exceeds the ordered quantity beyond the 10.00% tolerance.", Only(error, "lines.0.quantity_accepted"));
    }

    [Fact]
    public async Task ProcessAsync_TheTenantToleranceAppliesWhenTheSupplierHasNone()
    {
        await Tolerances(over: 20m, under: 0m);
        var (order, line) = Order();

        _ = await Receive(order, Input(Line(line, 12m)));
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Receive(order, Input(Line(line, 1m))));

        Assert.Equal(12m, line.QuantityReceived);
        Assert.Contains("20.00% tolerance", error.Errors["lines.0.quantity_accepted"][0], StringComparison.Ordinal);
    }

    [Fact]
    public async Task ProcessAsync_TheSupplierToleranceWinsOverTheTenantOne()
    {
        await Tolerances(over: 50m, under: 0m);
        var (order, line) = Order(configure: s => s.SetTolerances(0m, null));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Receive(order, Input(Line(line, 11m))));

        Assert.Contains("0.00% tolerance", error.Errors["lines.0.quantity_accepted"][0], StringComparison.Ordinal);
    }

    [Fact]
    public async Task ProcessAsync_AnApprovedOverToleranceReceiptIsAccepted()
    {
        var (order, line) = Order();
        var input = new ReceiptInput { ReceivedDate = TestDays.Of("2026-12-05"), OverToleranceApproved = true, Lines = [Line(line, 50m)] };

        _ = await Receive(order, input);

        Assert.Equal((50m, true), (line.QuantityReceived, line.IsClosed));
        Assert.Equal(PurchaseOrderStatus.Received, order.Status);
    }

    [Fact]
    public async Task ProcessAsync_TheUnderToleranceClosesALineBelowTheOrderedQuantity()
    {
        await Tolerances(over: 0m, under: 10m);
        var (order, line) = Order();

        _ = await Receive(order, Input(Line(line, 9m)));

        Assert.True(line.IsClosed);
        Assert.Equal(PurchaseOrderStatus.Received, order.Status);
    }

    [Fact]
    public async Task ProcessAsync_WithoutUnderToleranceTheLineStaysOpen()
    {
        var (order, line) = Order();

        _ = await Receive(order, Input(Line(line, 9m)));

        Assert.False(line.IsClosed);
        Assert.Equal(PurchaseOrderStatus.PartiallyReceived, order.Status);
    }

    [Fact]
    public async Task ProcessAsync_TheCancelledQuantityIsNotExpected()
    {
        var (order, line) = Order();
        ProcurementHarness.SetProperty(line, nameof(PurchaseOrderLine.QuantityCancelled), 2m);

        _ = await Receive(order, Input(Line(line, 8m)));

        Assert.True(line.IsClosed);
        Assert.Equal(PurchaseOrderStatus.Received, order.Status);
    }

    [Fact]
    public async Task ProcessAsync_TheBaseQuantityUsesTheConversionFactor()
    {
        var (order, line) = Order();
        ProcurementHarness.SetProperty(line, nameof(PurchaseOrderLine.UomConversionFactor), 2m);

        _ = await Receive(order, Input(Line(line, 4m)));

        Assert.Equal((4m, 8m), (line.QuantityReceived, line.QuantityBaseReceived));
    }

    [Fact]
    public async Task ProcessAsync_TheUnitCostFollowsTheExchangeRate()
    {
        var (order, line) = Order();
        order.SetExchange(2m, null, null);

        var (_, lines) = await Receive(order, Input(Line(line, 1m)));

        Assert.Equal(10m, Assert.Single(lines).UnitCost);
    }

    [Fact]
    public async Task ProcessAsync_AListOfSerialNumbersDropsTheBlankOnesAndIsStoredAsJson()
    {
        var (order, line) = Order();
        var input = Input(new ReceiptLineInput { PurchaseOrderLineId = line.Id, QuantityReceived = 2m, SerialNumbers = ["S-1", string.Empty, "S-2"], SerialNumber = "IGNORED", LotNumber = "L-9" });

        var (_, lines) = await Receive(order, input);

        var written = Assert.Single(lines);
        Assert.Equal(("S-1", "[\"S-1\",\"S-2\"]", "L-9"), (written.SerialNumber, written.SerialNumbers, written.LotNumber));
    }

    [Fact]
    public async Task ProcessAsync_ASingleSerialNumberIsStoredAsAOneItemList()
    {
        var (order, line) = Order();
        var location = Guid.NewGuid();
        var input = Input(new ReceiptLineInput { PurchaseOrderLineId = line.Id, QuantityReceived = 1m, SerialNumber = "S-1", WarehouseLocationId = location });

        var (_, lines) = await Receive(order, input);

        var written = Assert.Single(lines);
        Assert.Equal(("S-1", "[\"S-1\"]", location), (written.SerialNumber, written.SerialNumbers, written.WarehouseLocationId));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task ProcessAsync_WithoutSerialNumbersNothingIsStored(string? serial)
    {
        var (order, line) = Order();
        var input = Input(new ReceiptLineInput { PurchaseOrderLineId = line.Id, QuantityReceived = 1m, SerialNumber = serial });

        var (_, lines) = await Receive(order, input);

        var written = Assert.Single(lines);
        Assert.Null(written.SerialNumbers);
        Assert.Null(written.SerialNumber);
    }

    [Fact]
    public async Task ProcessAsync_WhenInspectionIsRequiredTheReceiptAndItsLinesArePending()
    {
        var (order, line) = Order();
        var warehouse = Guid.NewGuid();
        var input = new ReceiptInput { ReceivedDate = TestDays.Of("2026-12-05"), InspectionRequired = true, InspectionStatus = "passed", WarehouseId = warehouse, Lines = [Line(line, 1m)] };

        var (receipt, lines) = await Receive(order, input);

        Assert.Equal((true, "pending", warehouse), (receipt.InspectionRequired, receipt.InspectionStatus, receipt.WarehouseId));
        Assert.Equal("pending", Assert.Single(lines).InspectionStatus);
    }

    [Fact]
    public async Task ProcessAsync_AGivenInspectionStatusIsKeptWhenNoInspectionIsRequired()
    {
        var (order, line) = Order();
        var input = new ReceiptInput { ReceivedDate = TestDays.Of("2026-12-05"), InspectionStatus = "conditional", Lines = [Line(line, 1m)] };

        var (receipt, _) = await Receive(order, input);

        Assert.Equal("conditional", receipt.InspectionStatus);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Closed)]
    [InlineData(PurchaseOrderStatus.Cancelled)]
    public async Task ProcessAsync_AnOrderThatCannotMoveToTheTargetStatusIsRefused(string status)
    {
        var (order, line) = Order(status);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Receive(order, Input(Line(line, 10m))));

        Assert.Equal($"A document in status {status} cannot move to received.", Only(error, "status"));
    }

    [Fact]
    public async Task ProcessAsync_AReceivedOrderCanMoveBackToPartiallyReceived()
    {
        var (order, line) = Order(PurchaseOrderStatus.Received);
        var other = _harness.AddFulfilmentLine(order, 5m);

        _ = await Receive(order, Input(Line(line, 1m)));

        Assert.Equal(PurchaseOrderStatus.PartiallyReceived, order.Status);
        Assert.False(other.IsClosed);
    }

    private static string Only(RequestValidationException error, string field) => Assert.Single(error.Errors[field]);

    private static ReceiptLineInput Line(PurchaseOrderLine orderLine, decimal quantity) => new() { PurchaseOrderLineId = orderLine.Id, QuantityReceived = quantity };

    private static ReceiptInput Input(params ReceiptLineInput[] lines) => new() { ReceivedDate = TestDays.Of("2026-12-05"), Lines = lines };

    private (PurchaseOrder Order, PurchaseOrderLine Line) Order(string status = PurchaseOrderStatus.Approved, Action<Supplier>? configure = null)
    {
        var order = _harness.AddFulfilmentOrder(status, configure: configure);
        return (order, _harness.AddFulfilmentLine(order));
    }

    private Task<(PurchaseReceipt Receipt, IReadOnlyList<PurchaseReceiptLine> Lines)> Receive(PurchaseOrder order, ReceiptInput input) =>
        _harness.Service<PurchaseReceiptProcessor>().ProcessAsync(order, input, _harness.ActingUser, CancellationToken.None);

    private async Task Tolerances(decimal over, decimal under)
    {
        var row = await _harness.Service<ProcurementSettingsService>().ForTenantAsync(CancellationToken.None);
        row.Apply(new ProcurementSettingsChange { OverReceiptTolerancePercent = over, UnderReceiptTolerancePercent = under });
    }
}
