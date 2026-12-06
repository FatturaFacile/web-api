// <copyright file="SrmComplianceReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Srm;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SrmComplianceReaderTests : IDisposable
{
    private static readonly DateOnly Today = new(2026, 12, 1);
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task BlockedInvoices_ListsTheCurrentBlockingRunsNewestFirstWithNames()
    {
        var supplier = _harness.AddSupplier("A", "Alpha");
        var order = _harness.AddCommittedOrder(supplier.Id, "PO-1", "2026-11-01", 50m);
        var older = _harness.AddInvoiceDocument(supplier.Id, "INV-1");
        var newer = _harness.AddInvoiceDocument(supplier.Id, "INV-2");
        var fine = _harness.AddInvoiceDocument(supplier.Id, "INV-3");
        var oldRun = _harness.AddMatchRun(older, order, InvoiceMatchStatuses.BlockedDiscrepancy, variance: -5m, at: new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc));
        var newRun = _harness.AddMatchRun(newer, order, InvoiceMatchStatuses.PendingCreditNote, variance: 2.5m, at: new DateTime(2026, 11, 20, 0, 0, 0, DateTimeKind.Utc));
        _ = _harness.AddMatchRun(fine, order, InvoiceMatchStatuses.Matched);
        _ = _harness.AddMatchRun(older, order, InvoiceMatchStatuses.BlockedDiscrepancy, current: false, variance: 100m);

        var result = await Reader().BlockedInvoicesAsync(CancellationToken.None);

        Assert.Equal((2, "7.50"), (result.Count, result.VarianceTotal));
        Assert.Equal([newRun.Id, oldRun.Id], result.Items.Select(i => i.RunId));
        Assert.Equal(("INV-2", "Alpha", "2.50", InvoiceMatchStatuses.PendingCreditNote), (result.Items[0].InvoiceNumber, result.Items[0].SupplierName, result.Items[0].VarianceAmount, result.Items[0].Status));
        Assert.Equal("-5.00", result.Items[1].VarianceAmount);
    }

    [Fact]
    public async Task BlockedInvoices_ListOnlyTheFiveNewestButCountThemAll()
    {
        var supplier = _harness.AddSupplier();
        for (var index = 0; index < 7; index++)
        {
            var invoice = _harness.AddInvoiceDocument(supplier.Id, "INV-" + index.ToString(System.Globalization.CultureInfo.InvariantCulture));
            _ = _harness.AddMatchRun(invoice, null, InvoiceMatchStatuses.BlockedDiscrepancy, variance: 1m, at: new DateTime(2026, 11, 1 + index, 0, 0, 0, DateTimeKind.Utc));
        }

        var result = await Reader().BlockedInvoicesAsync(CancellationToken.None);

        Assert.Equal((7, 5, "7.00"), (result.Count, result.Items.Count, result.VarianceTotal));
    }

    [Fact]
    public async Task BlockedInvoices_WithoutRunsAreEmpty()
    {
        var result = await Reader().BlockedInvoicesAsync(CancellationToken.None);

        Assert.Equal((0, "0.00"), (result.Count, result.VarianceTotal));
        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task Suppliers_CountsTheQualificationsAndTheDatedDocuments()
    {
        var approved = _harness.AddSupplier("A", "Alpha");
        approved.Qualify(SupplierQualificationStatuses.Qualified, null, Today);
        _harness.AddSupplier("B", "Beta").Qualify(SupplierQualificationStatuses.Prospect, null, Today);
        _ = _harness.AddDocument(approved.Id, "DURC", "2026-12-15");
        _ = _harness.AddDocument(approved.Id, "ISO", "2026-12-31");
        _ = _harness.AddDocument(approved.Id, "OLD", "2026-11-30");
        _ = _harness.AddDocument(approved.Id, "FAR", "2027-06-01");
        _ = _harness.AddDocument(approved.Id, "UNDATED");

        var result = await Reader().SuppliersAsync(Today, CancellationToken.None);

        Assert.Equal((2, 1), (result.ExpiringDocuments, result.ExpiredDocuments));
        Assert.Equal(1, result.ByQualification[SupplierQualificationStatuses.Qualified]);
        Assert.Equal(2, result.ByQualification.Values.Sum());
    }

    private SrmComplianceReader Reader() => _harness.Service<SrmComplianceReader>();
}
