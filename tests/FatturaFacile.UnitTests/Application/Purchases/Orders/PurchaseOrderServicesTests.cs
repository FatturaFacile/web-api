// <copyright file="PurchaseOrderServicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Purchases;
using FatturaFacile.Application.Purchases.Orders;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.Orders;

public sealed class PurchaseOrderServicesTests
{
    private readonly PurchasesHarness _purchases = new();

    [Fact]
    public async Task LineStore_List_ReturnsTheLinesOfTheOrderByPosition()
    {
        var order = _purchases.AddOrder();
        var other = _purchases.AddOrder("PO-2");
        _ = _purchases.AddItem(order, "B", 1);
        _ = _purchases.AddItem(order, "A", 0);
        _ = _purchases.AddItem(other, "Other", 0);

        var lines = await _purchases.Lines.ListAsync(order.Id, CancellationToken.None);

        Assert.Equal(["A", "B"], lines.Select(l => l.Description));
    }

    [Fact]
    public async Task LineStore_Write_AddsThePricedLinesAndSetsTheTotals()
    {
        var order = new PurchaseOrder(Guid.NewGuid(), "PO-1", SalesFixtures.Today, "EUR");
        var product = Guid.NewGuid();

        var totals = await _purchases.Lines.WriteAsync(order, [PurchasesHarness.Line(2m, 100m, 22m, "A", product), PurchasesHarness.Line(1m, 50m, 0m, "B")], replace: false, CancellationToken.None);

        Assert.Equal((250m, 44m, 294m), (totals.TotalNet, totals.TotalTax, totals.TotalGross));
        Assert.Equal((250m, 44m, 294m), (order.TotalNet, order.TotalTax, order.TotalGross));
        var stored = _purchases.OrderItems.Added;
        Assert.Equal(["A", "B"], stored.Select(i => i.Description));
        Assert.Equal([0, 1], stored.Select(i => i.Position));
        Assert.Equal([200m, 50m], stored.Select(i => i.LineTotal));
        Assert.Equal(product, stored[0].ProductId);
        Assert.All(stored, i => Assert.Equal(_purchases.TenantId, i.TenantId));
    }

    [Fact]
    public async Task LineStore_Write_KeepsTheTenantOfTheOrder()
    {
        var tenant = Guid.NewGuid();
        var order = new PurchaseOrder(Guid.NewGuid(), "PO-1", SalesFixtures.Today, "EUR");
        order.AssignTenant(tenant);

        _ = await _purchases.Lines.WriteAsync(order, [PurchasesHarness.Line()], replace: false, CancellationToken.None);

        Assert.Equal(tenant, Assert.Single(_purchases.OrderItems.Added).TenantId);
    }

    [Fact]
    public async Task LineStore_Write_ReplaceRemovesTheStoredLines()
    {
        var order = _purchases.AddOrder();
        _ = _purchases.AddItem(order, "Stale");

        _ = await _purchases.Lines.WriteAsync(order, [PurchasesHarness.Line(description: "Fresh")], replace: true, CancellationToken.None);

        Assert.Equal(["Fresh"], _purchases.OrderItems.Items.Select(i => i.Description));
    }

    [Fact]
    public async Task LineStore_Write_WithoutReplaceKeepsTheStoredLines()
    {
        var order = _purchases.AddOrder();
        _ = _purchases.AddItem(order, "Kept");

        _ = await _purchases.Lines.WriteAsync(order, [PurchasesHarness.Line(description: "New")], replace: false, CancellationToken.None);

        Assert.Equal(2, _purchases.OrderItems.Items.Count);
    }

    [Fact]
    public void LineStore_Write_NullArguments_Throw()
    {
        var order = _purchases.AddOrder();

        Assert.Throws<ArgumentNullException>(() => _purchases.Lines.WriteAsync(null!, [], replace: false, CancellationToken.None).IsCompleted);
        Assert.Throws<ArgumentNullException>(() => _purchases.Lines.WriteAsync(order, null!, replace: false, CancellationToken.None).IsCompleted);
    }

    [Fact]
    public async Task Assembler_Assemble_AddsTheSupplierSummaryAndTheLines()
    {
        var supplier = _purchases.AddSupplier("Acme");
        var order = _purchases.AddOrder(supplier: supplier.Id);
        _ = _purchases.AddItem(order, "Second", 1);
        _ = _purchases.AddItem(order, "First", 0);

        var dto = await _purchases.OrderAssembler.AssembleAsync(order, CancellationToken.None);

        Assert.Equal(order.Id, dto.Id);
        Assert.Equal(new PurchaseSupplierDto(supplier.Id, "Acme"), dto.Supplier);
        Assert.Equal(["First", "Second"], dto.Items!.Select(i => i.Description));
    }

    [Fact]
    public async Task Assembler_Assemble_WithoutASupplierOmitsTheSummary()
    {
        var order = _purchases.AddOrder();

        var dto = await _purchases.OrderAssembler.AssembleAsync(order, CancellationToken.None);

        Assert.Null(dto.Supplier);
        Assert.Empty(dto.Items!);
    }

    [Fact]
    public void Assembler_NullArguments_Throw()
    {
        var order = _purchases.AddOrder();

        Assert.Throws<ArgumentNullException>(() => _purchases.OrderAssembler.AssembleAsync(null!, CancellationToken.None).IsCompleted);
        Assert.Throws<ArgumentNullException>(() => _purchases.OrderAssembler.Assemble(null!, [], supplier: null));
        Assert.Throws<ArgumentNullException>(() => _purchases.OrderAssembler.Assemble(order, null!, supplier: null));
    }

    [Fact]
    public void SupplierDto_From_MapsAContactOrNull()
    {
        var contact = new Contact(ContactTypes.Supplier, "CH");
        contact.SetLegalProfile(LegalTypes.Company, "Acme", null, null);

        Assert.Null(PurchaseSupplierDto.From(null));
        Assert.Equal(new PurchaseSupplierDto(contact.Id, "Acme"), PurchaseSupplierDto.From(contact));
    }

    [Fact]
    public void Rules_AssertEditable_AcceptsDraftAndSentOnly()
    {
        PurchaseOrderRules.AssertEditable(_purchases.AddOrder());
        PurchaseOrderRules.AssertEditable(_purchases.AddOrder("PO-2", PurchaseOrderStatus.Sent));

        var failure = Assert.Throws<RequestValidationException>(() => PurchaseOrderRules.AssertEditable(_purchases.AddOrder("PO-3", PurchaseOrderStatus.Approved)));
        Assert.Contains("order", failure.Errors.Keys);
        Assert.Throws<ArgumentNullException>(() => PurchaseOrderRules.AssertEditable(null!));
    }

    [Fact]
    public void Rules_AssertConfirmable_AcceptsDraftAndApprovedOnly()
    {
        PurchaseOrderRules.AssertConfirmable(_purchases.AddOrder());
        PurchaseOrderRules.AssertConfirmable(_purchases.AddOrder("PO-2", PurchaseOrderStatus.Approved));

        var failure = Assert.Throws<RequestValidationException>(() => PurchaseOrderRules.AssertConfirmable(_purchases.AddOrder("PO-3", PurchaseOrderStatus.Sent)));
        Assert.Contains("order", failure.Errors.Keys);
        Assert.Throws<ArgumentNullException>(() => PurchaseOrderRules.AssertConfirmable(null!));
    }

    [Fact]
    public void Rules_AssertReceivable_AcceptsTheOpenStatusesOnly()
    {
        PurchaseOrderRules.AssertReceivable(_purchases.AddOrder("PO-1", PurchaseOrderStatus.Sent));
        PurchaseOrderRules.AssertReceivable(_purchases.AddOrder("PO-2", PurchaseOrderStatus.PartiallyReceived));

        var failure = Assert.Throws<RequestValidationException>(() => PurchaseOrderRules.AssertReceivable(_purchases.AddOrder("PO-3")));
        Assert.Contains("order", failure.Errors.Keys);
        Assert.Throws<ArgumentNullException>(() => PurchaseOrderRules.AssertReceivable(null!));
    }
}
