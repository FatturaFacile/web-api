// <copyright file="RfqSupplierInviterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class RfqSupplierInviterTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Resolve_ReturnsTheNamedSuppliersOnceEachInOrder()
    {
        var first = _harness.AddOrderableSupplier("SUP-1");
        var second = _harness.AddOrderableSupplier("SUP-2");

        var invited = await Inviter().ResolveAsync([second.Id, first.Id, second.Id], CancellationToken.None);

        Assert.Equal([second.Id, first.Id], invited.Select(s => s.Id));
    }

    [Fact]
    public async Task Resolve_AnUnknownSupplierIsRefusedOnItsPosition()
    {
        var known = _harness.AddOrderableSupplier("SUP-1");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Inviter().ResolveAsync([known.Id, Guid.NewGuid()], CancellationToken.None));

        Assert.Equal(["supplier_ids.1"], error.Errors.Keys);
    }

    [Fact]
    public async Task Resolve_ASupplierThatCannotReceiveOrdersIsRefused()
    {
        var locked = _harness.AddOrderableSupplier("SUP-1", s => s.SetLocked(true));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Inviter().ResolveAsync([locked.Id], CancellationToken.None));

        Assert.Equal(["supplier_id"], error.Errors.Keys);
    }

    [Fact]
    public async Task Resolve_WithoutASupplierTheFirstActiveOneByNameIsInvited()
    {
        _ = _harness.AddOrderableSupplier("A-LOCKED", s => s.SetLocked(true));
        _ = _harness.AddOrderableSupplier("C-LAST");
        var expected = _harness.AddOrderableSupplier("B-FIRST");

        var invited = await Inviter().ResolveAsync([], CancellationToken.None);

        Assert.Equal(expected.Id, Assert.Single(invited).Id);
    }

    [Fact]
    public async Task Resolve_WithoutAnyActiveSupplierIsRefused()
    {
        _ = _harness.AddOrderableSupplier("A-LOCKED", s => s.SetLocked(true));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Inviter().ResolveAsync([], CancellationToken.None));

        Assert.Equal(["supplier_ids"], error.Errors.Keys);
    }

    [Fact]
    public async Task Invite_AddsOnePendingInvitationPerSupplier()
    {
        var (first, second) = (_harness.AddOrderableSupplier("SUP-1"), _harness.AddOrderableSupplier("SUP-2"));
        var rfq = new Rfq("RFQ-1", "Title");

        await Inviter().InviteAsync(rfq, [first, second], CancellationToken.None);

        var invitations = _harness.Repository<RfqInvitation>().Items;
        Assert.Equal([first.Id, second.Id], invitations.Select(i => i.SupplierId));
        Assert.All(invitations, i => Assert.Equal((rfq.Id, InvitationStatuses.Pending, _harness.Tenant), (i.RfqId, i.Status, i.TenantId)));
    }

    [Fact]
    public async Task NullArguments_Throw()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Inviter().ResolveAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Inviter().InviteAsync(null!, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Inviter().InviteAsync(new Rfq("RFQ-1", "T"), null!, CancellationToken.None));
    }

    private RfqSupplierInviter Inviter() => _harness.Service<RfqSupplierInviter>();
}
