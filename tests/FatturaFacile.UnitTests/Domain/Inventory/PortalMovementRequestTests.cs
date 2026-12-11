// <copyright file="PortalMovementRequestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class PortalMovementRequestTests
{
    private static readonly DateTime Now = new(2026, 12, 11, 9, 30, 0, DateTimeKind.Utc);

    [Fact]
    public void NewRequest_IsPending_AndKeepsItsDetails()
    {
        var lot = Guid.CreateVersion7();
        var request = new PortalMovementRequest(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), "withdrawal", 12.5m);

        request.Detail(lot, new DateOnly(2026, 12, 24), "Call before");
        request.AssignTenant(Guid.Empty);

        Assert.True(request.IsPending);
        Assert.Equal(PortalMovementRequest.Pending, request.Status);
        Assert.Equal((lot, new DateOnly(2026, 12, 24), "Call before", 12.5m), (request.LotId, request.RequestedDate, request.Notes, request.Quantity));
    }

    [Fact]
    public void Approve_RecordsTheDecisionAndTheReservation()
    {
        var user = Guid.CreateVersion7();
        var reservation = Guid.CreateVersion7();
        var request = new PortalMovementRequest(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), "transfer", 1m);

        request.Approve(user, Now, "Fine", reservation);

        Assert.False(request.IsPending);
        Assert.Equal((PortalMovementRequest.Approved, user, Now, "Fine", reservation), (request.Status, request.DecidedBy, request.DecidedAt, request.DecisionNote, request.StockReservationId));
    }

    [Fact]
    public void Reject_RecordsTheDecisionWithoutAReservation()
    {
        var user = Guid.CreateVersion7();
        var request = new PortalMovementRequest(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), PortalMovementRequest.Return, 1m);

        request.Reject(user, Now, note: null);

        Assert.Equal((PortalMovementRequest.Rejected, user, Now), (request.Status, request.DecidedBy, request.DecidedAt));
        Assert.Null(request.DecisionNote);
        Assert.Null(request.StockReservationId);
        Assert.Contains(request.Status, PortalMovementRequest.Statuses);
    }
}
