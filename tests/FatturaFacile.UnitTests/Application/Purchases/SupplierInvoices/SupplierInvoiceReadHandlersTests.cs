// <copyright file="SupplierInvoiceReadHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.SupplierInvoices;

public sealed class SupplierInvoiceReadHandlersTests
{
    private readonly PassiveInvoicesHarness _harness = new();

    [Fact]
    public async Task Get_ReturnsTheDocumentWithTheSupplierName()
    {
        var supplier = _harness.AddSupplier("Fornitore SRL");
        var invoice = _harness.AddInvoice(supplier.Id);

        var dto = await new GetSupplierInvoiceQueryHandler(_harness.Invoices, _harness.Assembler).Handle(new GetSupplierInvoiceQuery(invoice.Id), CancellationToken.None);

        Assert.Equal(invoice.Id, dto.Id);
        Assert.Equal("Fornitore SRL", dto.SupplierName);
    }

    [Fact]
    public async Task Get_UnknownDocument_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            new GetSupplierInvoiceQueryHandler(_harness.Invoices, _harness.Assembler).Handle(new GetSupplierInvoiceQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Get_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetSupplierInvoiceQueryHandler(_harness.Invoices, _harness.Assembler).Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Lines_ReturnsTheLinesInOrder()
    {
        var invoice = _harness.AddInvoice();
        var other = _harness.AddInvoice(number: "F-2");
        _ = _harness.AddLine(invoice, "Second", 2);
        _ = _harness.AddLine(invoice, "First", 1);
        _ = _harness.AddLine(other, "Foreign", 1);

        var lines = await LinesHandler().Handle(new ListSupplierInvoiceLinesQuery(invoice.Id), CancellationToken.None);

        Assert.Equal(["First", "Second"], lines.Select(l => l.Description));
    }

    [Fact]
    public async Task Lines_UnknownDocument_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => LinesHandler().Handle(new ListSupplierInvoiceLinesQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Lines_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => LinesHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task List_ReturnsNewestFirstWithTheSupplierNames()
    {
        var acme = _harness.AddSupplier("Acme");
        var old = _harness.AddInvoice(acme.Id, "F-1", date: new DateOnly(2026, 1, 1));
        var recent = _harness.AddInvoice(Guid.NewGuid(), "F-2", date: new DateOnly(2026, 2, 1));

        var result = await ListHandler().Handle(new ListSupplierInvoicesQuery(GridRequest.Default), CancellationToken.None);

        var rows = result.Page!.Items;
        Assert.Equal([recent.InvoiceNumber, old.InvoiceNumber], rows.Select(i => i.InvoiceNumber));
        Assert.Null(rows[0].SupplierName);
        Assert.Equal("Acme", rows[1].SupplierName);
    }

    [Fact]
    public async Task List_FiltersBySupplierDocumentTypeAndPaymentStatusIgnoringBlanks()
    {
        var supplier = Guid.NewGuid();
        var match = _harness.AddInvoice(supplier, "F-1", documentType: "TD04");
        match.ApplyPaid(10m);
        _ = _harness.AddInvoice(supplier, "F-2", documentType: "TD01");
        _ = _harness.AddInvoice(Guid.NewGuid(), "F-3", documentType: "TD04");

        var filtered = await ListHandler().Handle(new ListSupplierInvoicesQuery(GridRequest.Default, supplier, " TD04 ", " partially_paid "), CancellationToken.None);
        var blank = await ListHandler().Handle(new ListSupplierInvoicesQuery(GridRequest.Default, null, " ", string.Empty), CancellationToken.None);

        Assert.Equal(["F-1"], filtered.Page!.Items.Select(i => i.InvoiceNumber));
        Assert.Equal(3, blank.Page!.Total);
    }

    [Fact]
    public async Task List_ColumnValuesAreReturnedWithoutTheSupplierLookup()
    {
        _ = _harness.AddInvoice();

        var result = await ListHandler().Handle(new ListSupplierInvoicesQuery(GridRequest.Parse([new("grid_values", ["payment_status"])])), CancellationToken.None);

        Assert.True(result.IsValues);
    }

    [Fact]
    public async Task List_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => ListHandler().Handle(null!, CancellationToken.None));

    [Theory]
    [InlineData("id")]
    [InlineData("tenant_id")]
    [InlineData("supplier_id")]
    [InlineData("invoice_number")]
    [InlineData("date")]
    [InlineData("due_date")]
    [InlineData("total_amount")]
    [InlineData("currency")]
    [InlineData("is_reconciled")]
    [InlineData("document_type")]
    [InlineData("total_net")]
    [InlineData("total_tax")]
    [InlineData("payment_status")]
    [InlineData("total_paid")]
    [InlineData("sdi_file_name")]
    [InlineData("cost_account_id")]
    [InlineData("approval_status")]
    [InlineData("purchase_order_id")]
    [InlineData("match_status")]
    [InlineData("created_at")]
    [InlineData("updated_at")]
    public async Task List_EveryColumnCanBeSorted(string column)
    {
        _ = _harness.AddInvoice(number: "F-1");
        _ = _harness.AddInvoice(number: "F-2");

        var result = await ListHandler().Handle(new ListSupplierInvoicesQuery(new GridRequest(page: 1, perPage: 10) { SortBy = column }), CancellationToken.None);

        Assert.Equal(2, result.Page!.Total);
    }

    private ListSupplierInvoiceLinesQueryHandler LinesHandler() => new(_harness.Invoices, _harness.Lines, _harness.Mapper);

    private ListSupplierInvoicesQueryHandler ListHandler() => new(_harness.Invoices, _harness.Contacts, new GridQuery(new FakeQueryExecutor()), _harness.Mapper);
}
