// <copyright file="RfqInvitationSyncTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqInvitationSyncTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task SyncAsync_InvitesTheNewSuppliersAndDropsTheOnesThatLeft()
    {
        var kept = _harness.AddOrderableSupplier("SUP-1");
        var dropped = _harness.AddOrderableSupplier("SUP-2");
        var added = _harness.AddOrderableSupplier("SUP-3");
        var rfq = await DraftAsync(kept, dropped);
        var keptInvitation = _harness.InvitationOf(kept);

        await Sync().SyncAsync(rfq, [kept.Id, added.Id, added.Id], CancellationToken.None);

        var invitations = _harness.Repository<RfqInvitation>().Items;
        Assert.Equal(2, invitations.Count);
        Assert.Same(keptInvitation, _harness.InvitationOf(kept));
        Assert.DoesNotContain(invitations, i => i.SupplierId == dropped.Id);
        var created = _harness.InvitationOf(added);
        Assert.Equal((rfq.Id, _harness.Tenant, InvitationStatuses.Pending), (created.RfqId, created.TenantId, created.Status));
    }

    [Fact]
    public async Task SyncAsync_ChangesNothingWhenTheSuppliersAreTheSame()
    {
        var first = _harness.AddOrderableSupplier("SUP-1");
        var second = _harness.AddOrderableSupplier("SUP-2");
        var rfq = await DraftAsync(first, second);
        var before = _harness.Repository<RfqInvitation>().Items.ToList();

        await Sync().SyncAsync(rfq, [second.Id, first.Id], CancellationToken.None);

        Assert.Equal(before, _harness.Repository<RfqInvitation>().Items);
    }

    [Fact]
    public async Task SyncAsync_RejectsAnEmptyList()
    {
        var supplier = _harness.AddOrderableSupplier();
        var rfq = await DraftAsync(supplier);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Sync().SyncAsync(rfq, [], CancellationToken.None));

        Assert.Equal(["supplier_ids"], error.Errors.Keys);
        Assert.Single(_harness.Repository<RfqInvitation>().Items);
    }

    [Fact]
    public async Task SyncAsync_RejectsAnUnknownSupplier()
    {
        var supplier = _harness.AddOrderableSupplier();
        var rfq = await DraftAsync(supplier);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Sync().SyncAsync(rfq, [supplier.Id, Guid.NewGuid()], CancellationToken.None));

        Assert.Equal(["supplier_ids.0"], error.Errors.Keys);
    }

    [Fact]
    public async Task SyncAsync_RejectsASupplierThatCannotReceiveOrders()
    {
        var supplier = _harness.AddOrderableSupplier();
        var blocked = _harness.AddOrderableSupplier("SUP-2");
        _ = _harness.AddDocument(blocked.Id, expires: "2026-11-01", mandatory: true);
        var rfq = await DraftAsync(supplier);

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Sync().SyncAsync(rfq, [supplier.Id, blocked.Id], CancellationToken.None));
    }

    [Fact]
    public async Task SyncAsync_RejectsMissingArguments()
    {
        var supplier = _harness.AddOrderableSupplier();
        var rfq = await DraftAsync(supplier);

        await Assert.ThrowsAsync<ArgumentNullException>(() => Sync().SyncAsync(null!, [supplier.Id], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Sync().SyncAsync(rfq, null!, CancellationToken.None));
    }

    private RfqInvitationSync Sync() => _harness.Service<RfqInvitationSync>();

    private async Task<Rfq> DraftAsync(params Supplier[] suppliers)
    {
        _ = await _harness.CreateDraftAsync([.. suppliers.Select(s => s.Id)]);
        return _harness.TheRfq();
    }
}
