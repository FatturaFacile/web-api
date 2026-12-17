// <copyright file="ThreeWayMatchHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.ThreeWayMatching;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;

using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ThreeWayMatchHandlersTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;

    public ThreeWayMatchHandlersTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Execute_WithTheValueOfTheGoodsReceived_IsMatched()
    {
        var (supplier, order, line) = _data.AddOrder();
        var receipt = _data.AddReceipt(order, line, 10m);
        var (invoice, _) = _data.AddInvoice(supplier);

        var dto = await _harness.Send(new ExecuteThreeWayMatchCommand(order.Id, receipt.Id, invoice.Id, 50m));

        Assert.Equal(ThreeWayMatchStatuses.Matched, dto.MatchStatus);
        Assert.Equal(receipt.Id, dto.PurchaseReceiptId);
        Assert.Single(_harness.Repository<ThreeWayMatchLog>().Items);
    }

    [Fact]
    public async Task Execute_BeyondTheOrder_ReportsAVarianceAndApprovalOverridesIt()
    {
        var (supplier, order, line) = _data.AddOrder();
        var receipt = _data.AddReceipt(order, line, 10m);
        var (invoice, _) = _data.AddInvoice(supplier, quantity: 16m, unitPrice: 5m);

        var dto = await _harness.Send(new ExecuteThreeWayMatchCommand(order.Id, receipt.Id, invoice.Id, 80m));
        var approved = await _harness.Send(new ApproveThreeWayVarianceCommand(dto.Id, "Freight surcharge"));

        Assert.NotEqual(ThreeWayMatchStatuses.Matched, dto.MatchStatus);
        Assert.Equal(ThreeWayMatchStatuses.OverrideApproved, approved.MatchStatus);
    }

    [Fact]
    public async Task Execute_WithInvalidReferences_IsRefused()
    {
        var (supplier, order, line) = _data.AddOrder();
        var receipt = _data.AddReceipt(order, line, 10m);
        var (otherSupplier, _, _) = _data.AddOrder();
        var (foreignInvoice, _) = _data.AddInvoice(otherSupplier);
        var (invoice, _) = _data.AddInvoice(supplier);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ExecuteThreeWayMatchCommand(Guid.NewGuid(), receipt.Id, invoice.Id, 50m)));
        _ = await Assert.ThrowsAnyAsync<Exception>(() => _harness.Send(new ExecuteThreeWayMatchCommand(order.Id, Guid.NewGuid(), invoice.Id, 50m)));
        _ = await Assert.ThrowsAnyAsync<Exception>(() => _harness.Send(new ExecuteThreeWayMatchCommand(order.Id, receipt.Id, Guid.NewGuid(), 50m)));
        _ = await Assert.ThrowsAnyAsync<Exception>(() => _harness.Send(new ExecuteThreeWayMatchCommand(order.Id, receipt.Id, foreignInvoice.Id, 50m)));
    }

    [Fact]
    public async Task ApproveVariance_OfAMatchedLogOrAnUnknownOneIsRefused()
    {
        var (supplier, order, line) = _data.AddOrder();
        var receipt = _data.AddReceipt(order, line, 10m);
        var (invoice, _) = _data.AddInvoice(supplier);
        var dto = await _harness.Send(new ExecuteThreeWayMatchCommand(order.Id, receipt.Id, invoice.Id, 50m));

        _ = await Assert.ThrowsAnyAsync<Exception>(() => _harness.Send(new ApproveThreeWayVarianceCommand(dto.Id, "Not needed")));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ApproveThreeWayVarianceCommand(Guid.NewGuid(), "Whatever")));
    }

    [Fact]
    public async Task List_FiltersByStatus()
    {
        var (supplier, order, line) = _data.AddOrder();
        var receipt = _data.AddReceipt(order, line, 10m);
        var (invoice, _) = _data.AddInvoice(supplier);
        var (overBilled, _) = _data.AddInvoice(supplier, quantity: 18m, unitPrice: 5m);
        _ = await _harness.Send(new ExecuteThreeWayMatchCommand(order.Id, receipt.Id, invoice.Id, 50m));
        _ = await _harness.Send(new ExecuteThreeWayMatchCommand(order.Id, receipt.Id, overBilled.Id, 90m));

        var all = await _harness.Send(new ListThreeWayMatchesQuery(new FatturaFacile.Application.Grid.GridRequest()));
        var matched = await _harness.Send(new ListThreeWayMatchesQuery(new FatturaFacile.Application.Grid.GridRequest(), ThreeWayMatchStatuses.Matched));

        Assert.Equal(2, all.Page!.Items.Count);
        Assert.Single(matched.Page!.Items);
    }

    [Fact]
    public async Task Validators_CheckTheRequests()
    {
        var id = Guid.NewGuid();

        Assert.Empty(await _harness.ValidateAsync(new ExecuteThreeWayMatchCommand(id, id, id, 1m)));
        var empty = await _harness.ValidateAsync(new ExecuteThreeWayMatchCommand(null, null, null, null));
        Assert.Equal(4, empty.Count);
        Assert.Contains("invoice_total_amount", (await _harness.ValidateAsync(new ExecuteThreeWayMatchCommand(id, id, id, 0m))).Keys);
        Assert.Empty(await _harness.ValidateAsync(new ApproveThreeWayVarianceCommand(id, "Approved")));
        Assert.Contains("reason", (await _harness.ValidateAsync(new ApproveThreeWayVarianceCommand(id, null))).Keys);
        Assert.Contains("reason", (await _harness.ValidateAsync(new ApproveThreeWayVarianceCommand(id, new string('a', 2001)))).Keys);
    }
}
