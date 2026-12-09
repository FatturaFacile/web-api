// <copyright file="PurchaseOrderPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseOrderPresenterTests
{
    private const string RequisitionNumber = "REQ-1";
    private const string OrderNumber = "PO-1";
    private const string Item = "Bolts";

    private static readonly DateTime Moment = new(2026, 12, 2, 9, 30, 0, DateTimeKind.Utc);

    [Fact]
    public void Map_FallsBackToTheOrderNumberWhenThereIsNoPoNumber()
    {
        var order = NewOrder();

        var dto = Map(order);

        Assert.Equal(OrderNumber, dto.PoNumber);
    }

    [Fact]
    public void Map_PrefersThePoNumber()
    {
        var order = NewOrder();
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.PoNumber), "PO-X");

        var dto = Map(order);

        Assert.Equal("PO-X", dto.PoNumber);
    }

    [Fact]
    public void Map_WritesTheAmountsAsDecimalStrings()
    {
        var order = NewOrder();
        order.SetExchange(1.2345675m, day: null, source: null);
        order.SetTotals(100m, 22m, 122m);
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.BudgetCommittedAmount), 12.345m);

        var dto = Map(order);

        Assert.Equal("1.234568", dto.ExchangeRate);
        Assert.Equal(("100.00", "22.00", "122.00", "12.35"), (dto.NetAmount, dto.TaxAmount, dto.TotalAmount, dto.BudgetCommittedAmount));
    }

    [Fact]
    public void Map_CopiesTheOrderFields()
    {
        var order = NewOrder();
        var (contract, requisition, costCenter, project, approver) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var day = new DateOnly(2026, 12, 24);
        order.SetOrderType(PurchaseOrderTypes.Subcontract);
        order.SetDeliveryDueDate(day);
        order.SetExchange(0.95m, day, PurchaseOrderExchangeSources.Ecb);
        order.SetDimensions(branchId: null, departmentId: null, costCenter, project);
        order.SetCommercialTerms("NET30", "EXW", "{}");
        order.SetNotes("Handle with care");
        order.LinkSources(contract, requisition);
        order.MarkSubmitted(Moment);
        order.AwaitApproval();
        order.Approve(Moment.AddHours(1), approver);
        order.MarkSent(Moment.AddHours(2));
        order.StampCreated(Moment, Guid.NewGuid());

        var dto = Map(order);

        Assert.Equal((order.Id, order.SupplierId, PurchaseOrderStatus.Sent, PurchaseOrderTypes.Subcontract), (dto.Id, dto.SupplierId, dto.Status, dto.OrderType));
        Assert.Equal((order.Date, (DateOnly?)day, "EUR", (DateOnly?)day, PurchaseOrderExchangeSources.Ecb), (dto.OrderDate, dto.ExpectedDeliveryDate, dto.Currency, dto.ExchangeRateDate, dto.ExchangeRateSource));
        Assert.Equal(((Guid?)contract, (Guid?)requisition, (Guid?)costCenter, (Guid?)project), (dto.SupplierContractId, dto.PurchaseRequisitionId, dto.CostCenterId, dto.ProjectId));
        Assert.Equal(((DateTime?)Moment, (DateTime?)Moment.AddHours(1), (Guid?)approver, (DateTime?)Moment.AddHours(2)), (dto.SubmittedAt, dto.ApprovedAt, dto.ApprovedBy, dto.SentAt));
        Assert.Equal(("NET30", "EXW", "Handle with care", (DateTime?)Moment, (DateTime?)Moment), (dto.PaymentTermsCode, dto.Incoterms, dto.Notes, dto.CreatedAt, dto.UpdatedAt));
        Assert.False(dto.IsLocked);
        Assert.False(dto.IsBudgetEncumbered);
        Assert.False(dto.IsDropship);
        Assert.Equal(0, dto.ReminderCount);
        Assert.Null(dto.Supplier);
        Assert.Null(dto.RfqId);
        Assert.Null(dto.WorkflowInstanceId);
        Assert.Null(dto.SalesOrderId);
        Assert.Null(dto.SourceType);
        Assert.Null(dto.SourceId);
        Assert.Null(dto.DispatchChannel);
        Assert.Null(dto.SupplierConfirmationNumber);
        Assert.Null(dto.ConfirmedAt);
        Assert.Null(dto.PromisedDeliveryDate);
        Assert.Null(dto.LastReminderAt);
    }

    [Fact]
    public void Map_PassesTheLinesAndTheLinksThroughAndLeavesTheReceiptsEmpty()
    {
        var order = NewOrder();
        var line = PurchaseOrderPresenter.MapLine(NewLine());
        var link = PurchaseOrderPresenter.MapLink(NewLink(), RequisitionNumber);

        var dto = PurchaseOrderPresenter.Map(order, supplier: null, [line], [link]);

        Assert.Equal([line], dto.Lines);
        Assert.Equal([link], dto.SourceRequisitionLinks);
        Assert.Empty(dto.Receipts);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("[]")]
    [InlineData("  {}  ")]
    public void Map_WritesAnEmptyShippingAddressAsAnEmptyJsonArray(string stored)
    {
        var order = NewOrder();
        order.SetCommercialTerms(paymentTermsCode: null, incoterms: null, stored);

        var dto = Map(order);

        Assert.Equal(JsonValueKind.Array, dto.ShippingAddress.ValueKind);
        Assert.Equal("[]", dto.ShippingAddress.GetRawText());
    }

    [Fact]
    public void Map_KeepsANonEmptyShippingObject()
    {
        var order = NewOrder();
        order.SetCommercialTerms(paymentTermsCode: null, incoterms: null, /*lang=json,strict*/ "{\"city\":\"Lugano\"}");

        var dto = Map(order);

        Assert.Equal(JsonValueKind.Object, dto.ShippingAddress.ValueKind);
        Assert.Equal("Lugano", dto.ShippingAddress.GetProperty("city").GetString());
    }

    [Fact]
    public void Map_KeepsANonEmptyShippingList()
    {
        var order = NewOrder();
        order.SetCommercialTerms(paymentTermsCode: null, incoterms: null, /*lang=json,strict*/ "[{\"city\":\"Lugano\"}]");

        var dto = Map(order);

        Assert.Equal(JsonValueKind.Array, dto.ShippingAddress.ValueKind);
        Assert.Equal(1, dto.ShippingAddress.GetArrayLength());
    }

    [Fact]
    public void Map_WritesAScalarShippingAddressAsAnEmptyJsonArray()
    {
        var order = NewOrder();
        order.SetCommercialTerms(paymentTermsCode: null, incoterms: null, "\"text\"");

        var dto = Map(order);

        Assert.Equal("[]", dto.ShippingAddress.GetRawText());
    }

    [Fact]
    public void Map_RejectsNullArguments()
    {
        var order = NewOrder();
        IReadOnlyList<PurchaseOrderLineDto> lines = [];
        IReadOnlyList<PurchaseOrderSourceLinkDto> links = [];

        _ = Assert.Throws<ArgumentNullException>(() => PurchaseOrderPresenter.Map(null!, supplier: null, lines, links));
        _ = Assert.Throws<ArgumentNullException>(() => PurchaseOrderPresenter.Map(order, supplier: null, null!, links));
        _ = Assert.Throws<ArgumentNullException>(() => PurchaseOrderPresenter.Map(order, supplier: null, lines, null!));
    }

    [Fact]
    public void MapLine_WritesTheQuantitiesWithFourDecimalsAndTheAmountsWithTwo()
    {
        var line = NewLine();
        ProcurementHarness.SetProperty(line, nameof(PurchaseOrderLine.QuantityReceived), 3m);
        ProcurementHarness.SetProperty(line, nameof(PurchaseOrderLine.QuantityReturned), 1m);
        ProcurementHarness.SetProperty(line, nameof(PurchaseOrderLine.QuantityInvoiced), 2m);
        ProcurementHarness.SetProperty(line, nameof(PurchaseOrderLine.QuantityBaseReceived), 7.5m);

        var dto = PurchaseOrderPresenter.MapLine(line);

        Assert.Equal(("12.5000", "3.0000", "1.0000", "2.0000"), (dto.QuantityOrdered, dto.QuantityReceived, dto.QuantityReturned, dto.QuantityInvoiced));
        Assert.Equal(("1.000000", "125.0000", "7.5000", "20.0000"), (dto.UomConversionFactor, dto.QuantityBaseOrdered, dto.QuantityBaseReceived, dto.DiscountPercentEffective));
        Assert.Equal(("8.0000", "10.0000", "22.00"), (dto.UnitPrice, dto.ListUnitPrice, dto.TaxRate));
        Assert.Equal(("100.00", "22.00", "122.00"), (dto.LineNetAmount, dto.LineTaxAmount, dto.LineTotalAmount));
    }

    [Fact]
    public void MapLine_CopiesTheIdentityAndTheDates()
    {
        var line = NewLine();
        var (catalog, contractLine, salesLine) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        line.LinkSources(catalog, contractLine);
        line.SetOrigin(costCenterId: null, projectId: null, salesLine, sourceLineId: null);
        ProcurementHarness.SetProperty(line, nameof(PurchaseOrderLine.ConfirmedDeliveryDate), new DateOnly(2026, 12, 20));
        ProcurementHarness.SetProperty(line, nameof(PurchaseOrderLine.PromisedDeliveryDate), new DateOnly(2026, 12, 22));
        ProcurementHarness.SetProperty(line, nameof(PurchaseOrderLine.IsClosed), true);

        var dto = PurchaseOrderPresenter.MapLine(line);

        Assert.Equal((line.Id, 3, Item, "CTN", "KG"), (dto.Id, dto.LineNumber, dto.Description, dto.Uom, dto.BaseUom));
        Assert.Equal(((Guid?)catalog, (Guid?)contractLine, (Guid?)salesLine), (dto.SupplierCatalogId, dto.SupplierContractLineId, dto.SalesOrderLineId));
        Assert.Equal(((DateOnly?)new DateOnly(2026, 12, 20), (DateOnly?)new DateOnly(2026, 12, 22)), (dto.ConfirmedDeliveryDate, dto.PromisedDeliveryDate));
        Assert.True(dto.IsClosed);
    }

    [Fact]
    public void MapLine_WritesTheConfirmedQuantityWhenThereIsOne()
    {
        var line = NewLine();
        ProcurementHarness.SetProperty(line, nameof(PurchaseOrderLine.QuantityConfirmed), 4m);

        var dto = PurchaseOrderPresenter.MapLine(line);

        Assert.Equal("4.0000", dto.QuantityConfirmed);
    }

    [Fact]
    public void MapLine_LeavesTheOptionalFiguresNull()
    {
        var line = new PurchaseOrderLine(Guid.NewGuid(), 1, Item, 1m);

        var dto = PurchaseOrderPresenter.MapLine(line);

        Assert.Null(dto.QuantityConfirmed);
        Assert.Null(dto.ListUnitPrice);
        Assert.Null(dto.DiscountCascade);
        Assert.Null(dto.BaseUom);
        Assert.False(dto.IsClosed);
    }

    [Fact]
    public void MapLine_ReadsTheStoredCascadeBack()
    {
        var line = NewLine(PurchaseOrderPresenter.WriteCascade([20m, 10m, 5m]));

        var dto = PurchaseOrderPresenter.MapLine(line);

        Assert.Equal(["20.0000", "10.0000", "5.0000"], dto.DiscountCascade);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void MapLine_TreatsABlankStoredCascadeAsNone(string stored)
    {
        var line = NewLine(stored);

        var dto = PurchaseOrderPresenter.MapLine(line);

        Assert.Null(dto.DiscountCascade);
    }

    [Fact]
    public void MapLine_RejectsANullLine() => _ = Assert.Throws<ArgumentNullException>(() => PurchaseOrderPresenter.MapLine(null!));

    [Fact]
    public void MapLink_WritesTheConvertedQuantityWithFourDecimals()
    {
        var link = NewLink();

        var dto = PurchaseOrderPresenter.MapLink(link, RequisitionNumber);

        Assert.Equal((link.Id, link.PurchaseRequisitionId, link.PurchaseRequisitionLineId, RequisitionNumber), (dto.Id, dto.PurchaseRequisitionId, dto.PurchaseRequisitionLineId, dto.RequisitionNumber));
        Assert.Equal("2.5000", dto.ConvertedQuantity);
        Assert.Equal(link.TargetDocumentLineId, dto.TargetDocumentLineId);
    }

    [Fact]
    public void MapLink_KeepsTheTargetLineAndAllowsAMissingRequisitionNumber()
    {
        var link = NewLink();
        var targetLine = Guid.NewGuid();
        link.SetOrigin(targetLine, userId: null);

        var dto = PurchaseOrderPresenter.MapLink(link, requisitionNumber: null);

        Assert.Null(dto.RequisitionNumber);
        Assert.Equal((Guid?)targetLine, dto.TargetDocumentLineId);
    }

    [Fact]
    public void MapLink_RejectsANullLink() => _ = Assert.Throws<ArgumentNullException>(() => PurchaseOrderPresenter.MapLink(null!, RequisitionNumber));

    [Fact]
    public void WriteCascade_WithoutStepsIsNull() => Assert.Null(PurchaseOrderPresenter.WriteCascade([]));

    [Fact]
    public void WriteCascade_WritesAJsonListOfFourDecimalTexts()
    {
        var json = PurchaseOrderPresenter.WriteCascade([20m, 10.5m]);

        Assert.Equal("[\"20.0000\",\"10.5000\"]", json);
        Assert.Equal(["20.0000", "10.5000"], JsonSerializer.Deserialize<List<string>>(json!));
    }

    [Fact]
    public void WriteCascade_RejectsNullSteps() => _ = Assert.Throws<ArgumentNullException>(() => PurchaseOrderPresenter.WriteCascade(null!));

    private static PurchaseOrderDto Map(PurchaseOrder order) => PurchaseOrderPresenter.Map(order, supplier: null, [], []);

    private static PurchaseOrder NewOrder() => new(Guid.NewGuid(), OrderNumber, new DateOnly(2026, 12, 1), "EUR");

    private static RequisitionDocumentLink NewLink() =>
        new(Guid.NewGuid(), Guid.NewGuid(), RequisitionDocumentLink.OrderTarget, Guid.NewGuid(), OrderNumber, 2.5m);

    private static PurchaseOrderLine NewLine(string? cascade = null)
    {
        var line = new PurchaseOrderLine(Guid.NewGuid(), 3, Item, 12.5m);
        line.ApplyTerms(new PurchaseOrderLineTerms
        {
            Uom = "CTN",
            BaseUom = "KG",
            UomConversionFactor = 1m,
            QuantityBaseOrdered = 125m,
            DiscountCascade = cascade,
            DiscountPercentEffective = 20m,
            UnitPrice = 8m,
            ListUnitPrice = 10m,
            TaxRate = 22m,
            LineNetAmount = 100m,
            LineTaxAmount = 22m,
            LineTotalAmount = 122m,
        });
        return line;
    }
}
