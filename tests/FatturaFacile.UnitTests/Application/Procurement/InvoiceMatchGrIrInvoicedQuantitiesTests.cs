// <copyright file="InvoiceMatchGrIrInvoicedQuantitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InvoiceMatchGrIrInvoicedQuantitiesTests : IDisposable
{
    private static readonly DateOnly AsOf = new(2026, 12, 31);
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;

    public InvoiceMatchGrIrInvoicedQuantitiesTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Read_SumsTheInvoicedQuantityOfTheCurrentClearingRunsPerOrderLine()
    {
        var (supplier, order, line) = _data.AddOrder();
        _ = _harness.AddMatchLine(_harness.AddMatchRun(_data.AddInvoice(supplier).Invoice, order, InvoiceMatchStatuses.Matched), line, 3m);
        _ = _harness.AddMatchLine(_harness.AddMatchRun(_data.AddInvoice(supplier).Invoice, order, InvoiceMatchStatuses.WithinTolerance), line, 1.5m);

        var read = await Reader().ReadAsync(_harness.Tenant, AsOf, [line.Id], CancellationToken.None);

        Assert.Equal(4.5m, read[line.Id]);
    }

    [Fact]
    public async Task Read_IgnoresBlockedSupersededAndFutureRunsCreditNotesAndOtherLines()
    {
        var (supplier, order, line) = _data.AddOrder();
        var (_, _, otherLine) = _data.AddOrder();
        _ = _harness.AddMatchLine(_harness.AddMatchRun(_data.AddInvoice(supplier).Invoice, order, InvoiceMatchStatuses.BlockedDiscrepancy), line, 1m);
        _ = _harness.AddMatchLine(_harness.AddMatchRun(_data.AddInvoice(supplier).Invoice, order, InvoiceMatchStatuses.Matched, current: false), line, 2m);
        _ = _harness.AddMatchLine(_harness.AddMatchRun(_data.AddInvoice(supplier, documentType: "TD04").Invoice, order, InvoiceMatchStatuses.Matched), line, 4m);
        _ = _harness.AddMatchLine(_harness.AddMatchRun(_data.AddInvoice(supplier).Invoice, order, InvoiceMatchStatuses.Matched), otherLine, 8m);

        var before = await Reader().ReadAsync(_harness.Tenant, new DateOnly(2026, 12, 2), [line.Id], CancellationToken.None);
        var read = await Reader().ReadAsync(_harness.Tenant, AsOf, [line.Id], CancellationToken.None);
        var foreign = await Reader().ReadAsync(Guid.NewGuid(), AsOf, [line.Id], CancellationToken.None);

        Assert.Empty(before);
        Assert.Empty(read);
        Assert.Empty(foreign);
    }

    [Fact]
    public async Task Read_AnInvoiceDatedAfterTheCutOffIsLeftOut()
    {
        var (supplier, order, line) = _data.AddOrder();
        _ = _harness.AddMatchLine(_harness.AddMatchRun(_data.AddInvoice(supplier).Invoice, order, InvoiceMatchStatuses.Matched), line, 3m);

        var early = await Reader().ReadAsync(_harness.Tenant, new DateOnly(2026, 12, 2), [line.Id], CancellationToken.None);
        var onTheDay = await Reader().ReadAsync(_harness.Tenant, new DateOnly(2026, 12, 3), [line.Id], CancellationToken.None);

        Assert.Empty(early);
        Assert.Equal(3m, onTheDay[line.Id]);
    }

    [Fact]
    public Task Read_RejectsMissingOrderLines() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Reader().ReadAsync(_harness.Tenant, AsOf, null!, CancellationToken.None));

    private IGrIrInvoicedQuantityReader Reader() => _harness.Service<IGrIrInvoicedQuantityReader>();
}
