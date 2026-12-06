// <copyright file="InvoiceMatchRunListingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InvoiceMatchRunListingTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;

    public InvoiceMatchRunListingTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Columns_FilterAndSortTheRunsThroughTheGrid()
    {
        var (supplier, order, _) = _data.AddOrder();
        var blocked = _harness.AddMatchRun(_data.AddInvoice(supplier).Invoice, order, InvoiceMatchStatuses.BlockedDiscrepancy);
        _ = _harness.AddMatchRun(_data.AddInvoice(supplier).Invoice, order, InvoiceMatchStatuses.Matched);
        var request = GridRequest.Default with { Filters = new Dictionary<string, IReadOnlyList<string>> { ["status"] = [InvoiceMatchStatuses.BlockedDiscrepancy] } };

        var page = await _harness.Service<IGridQuery>().ExecuteAsync(_harness.Repository<InvoiceMatchingRun>().Query().OrderBy(r => r.Id), InvoiceMatchRunListing.Columns, request, rows => rows, CancellationToken.None);

        Assert.Equal(blocked.Id, Assert.Single(page.Page!.Items).Id);
    }

    [Fact]
    public void Columns_ExposeTheDocumentedFields()
    {
        Assert.True(InvoiceMatchRunListing.Columns.Columns.Select(c => c.Name).SequenceEqual(
        [
            "id",
            "passive_invoice_id",
            "purchase_order_id",
            "supplier_id",
            "match_type",
            "status",
            "trigger",
            "reference_source",
            "currency",
            "line_count",
            "discrepancy_count",
            "evaluated_at",
            "blocked_at",
            "released_at",
        ]));
    }
}
