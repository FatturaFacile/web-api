// <copyright file="PurchasesMappingProfileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Purchases.CostRules;
using FatturaFacile.Application.Purchases.GoodsReceipts;
using FatturaFacile.Application.Purchases.Orders;
using FatturaFacile.Application.Purchases.Requests;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.Mapping;

public sealed class PurchasesMappingProfileTests
{
    private readonly IMapper _mapper = TestMapper.Create();

    [Fact]
    public void Configuration_IsValid() =>
        new MapperConfiguration(cfg => cfg.AddProfile<PurchasesMappingProfile>(), NullLoggerFactory.Instance).AssertConfigurationIsValid();

    [Fact]
    public void Map_PurchaseOrder_CopiesTheFieldsWithoutTheAssembledParts()
    {
        var order = new PurchaseOrder(Guid.NewGuid(), "PO-1", new DateOnly(2026, 3, 1), "CHF");
        order.SetTotals(100m, 8m, 108m);
        order.SetNotes("note");

        var dto = _mapper.Map<PurchaseOrderDto>(order);

        Assert.Equal((order.Id, order.SupplierId, "PO-1", "CHF", 108m, 108m, "draft", "note"), (dto.Id, dto.SupplierId, dto.OrderNumber, dto.Currency, dto.TotalGross, dto.TotalAmount, dto.Status, dto.Notes));
        Assert.Null(dto.Supplier);
        Assert.Null(dto.Items);
    }

    [Fact]
    public void Map_PurchaseOrderItem_CopiesTheLine()
    {
        var item = new PurchaseOrderItem(Guid.NewGuid(), "Paper", 2m, 5m, 22m);
        item.SetLineTotal(10m);

        var dto = _mapper.Map<PurchaseOrderItemDto>(item);

        Assert.Equal((item.PurchaseOrderId, "Paper", 2m, 10m, 0m), (dto.PurchaseOrderId, dto.Description, dto.Quantity, dto.LineTotal, dto.QuantityReceived));
    }

    [Fact]
    public void Map_GoodsReceiptAndItem_CopyTheFields()
    {
        var receipt = new GoodsReceipt(Guid.NewGuid(), "GR-1", new DateOnly(2026, 3, 1));
        var item = new GoodsReceiptItem(receipt.Id, "Paper", 2m, 5m);

        var receiptDto = _mapper.Map<GoodsReceiptDto>(receipt);
        var itemDto = _mapper.Map<GoodsReceiptItemDto>(item);

        Assert.Equal("GR-1", receiptDto.ReceiptNumber);
        Assert.Null(receiptDto.Items);
        Assert.Equal((receipt.Id, 2m, 5m), (itemDto.GoodsReceiptId, itemDto.Quantity, itemDto.UnitCost));
    }

    [Fact]
    public void Map_PurchaseRequestAndCostRule_CopyTheFields()
    {
        var request = new PurchaseRequest(Guid.NewGuid(), "PR-1", new DateOnly(2026, 3, 1));
        request.Describe("IT", "approved", 50m, null);
        var rule = new SupplierCostRule(Guid.NewGuid(), "fuel", Guid.NewGuid());

        var requestDto = _mapper.Map<PurchaseRequestDto>(request);
        var ruleDto = _mapper.Map<SupplierCostRuleDto>(rule);

        Assert.Equal(("PR-1", "IT", "approved", 50m), (requestDto.RequestNumber, requestDto.Department, requestDto.Status, requestDto.TotalEstimated));
        Assert.Equal((rule.SupplierId, "fuel", rule.CostAccountId), (ruleDto.SupplierId, ruleDto.Keyword, ruleDto.CostAccountId));
    }

    [Fact]
    public void Map_PassiveInvoiceAndLine_CopyTheFieldsWithoutTheSupplierName()
    {
        var invoice = new PassiveInvoice(Guid.NewGuid(), "F-1", new DateOnly(2026, 3, 1));
        invoice.SetAmounts(122m, 100m, 22m, 0m, 0m, 0m);
        invoice.SetWithholdings("[]");
        var line = new PassiveInvoiceLine(invoice.Id, 1, "Service", 100m, 100m, 22m);

        var invoiceDto = _mapper.Map<PassiveInvoiceDto>(invoice);
        var lineDto = _mapper.Map<PassiveInvoiceLineDto>(line);

        Assert.Equal(("F-1", 122m, "unpaid", "[]"), (invoiceDto.InvoiceNumber, invoiceDto.TotalAmount, invoiceDto.PaymentStatus, invoiceDto.Withholdings));
        Assert.Null(invoiceDto.SupplierName);
        Assert.Equal((invoice.Id, 1, "Service"), (lineDto.PassiveInvoiceId, lineDto.LineNumber, lineDto.Description));
    }
}
