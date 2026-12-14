// <copyright file="StockPickListTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class StockPickListTests
{
    private static readonly DateTime Now = new(2026, 12, 11, 9, 30, 0, DateTimeKind.Utc);

    [Fact]
    public void Generate_StartsADraftWithoutAPicker_AndAssignedWithOne()
    {
        var draft = new StockPickList(Guid.NewGuid(), "PICK-1");
        var picker = Guid.NewGuid();
        var assigned = new StockPickList(Guid.NewGuid(), "PICK-2");
        var origin = Guid.NewGuid();

        draft.Generate(null, null, null, null);
        assigned.Generate(picker, "sales_orders", origin, /*lang=json,strict*/ "[{\"short\":\"1.0000\"}]");

        Assert.Equal(StockPickList.Draft, draft.Status);
        Assert.Equal((StockPickList.Assigned, picker, "sales_orders", origin), (assigned.Status, assigned.AssignedPickerUserId, assigned.OriginDocumentType, assigned.OriginDocumentId));
        Assert.Equal(/*lang=json,strict*/ "[{\"short\":\"1.0000\"}]", assigned.Shortages);
    }

    [Fact]
    public void AssignTenantAndCompany_StoreTheScope()
    {
        var list = new StockPickList(Guid.NewGuid(), "PICK-1");
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        list.AssignTenant(tenant);
        list.AssignCompany(company);

        Assert.Equal((tenant, company), (list.TenantId, list.CompanyId));
    }

    [Fact]
    public void Advance_MovesToPickingWhileStopsArePending_AndCompletesOnce()
    {
        var list = new StockPickList(Guid.NewGuid(), "PICK-1");

        list.Advance(hasPending: true, Now);
        Assert.Equal(StockPickList.Picking, list.Status);
        Assert.Null(list.CompletedAt);

        list.Advance(hasPending: false, Now);
        Assert.Equal((StockPickList.Completed, Now), (list.Status, list.CompletedAt));
    }

    [Fact]
    public void CancelWaveAndShip_UpdateTheList()
    {
        var list = new StockPickList(Guid.NewGuid(), "PICK-1");
        var wave = Guid.NewGuid();
        var note = Guid.NewGuid();

        list.AssignWave(wave);
        list.MarkShipped(note, Now);
        Assert.Equal((wave, StockPickList.Shipped, note, (DateTime?)Now), (list.PickWaveId, list.Status, list.DeliveryNoteId, list.ShippedAt));

        list.Cancel();
        Assert.Equal(StockPickList.Cancelled, list.Status);
    }

    [Fact]
    public void Line_ConfirmsInFullOrShort_AndKeepsTheDestinationOnlyWhenSomethingMoved()
    {
        var user = Guid.NewGuid();
        var destination = Guid.NewGuid();
        var full = Line(5m);
        var partial = Line(5m);
        var nothing = Line(5m);

        full.Confirm(5m, destination, user, Now);
        partial.Confirm(2m, destination, user, Now);
        nothing.Confirm(0m, destination, user, Now);

        Assert.Equal((StockPickLine.Picked, 5m, destination, user, (DateTime?)Now), (full.Status, full.QuantityPicked, full.DestinationBinId, full.PickedByUserId, full.PickedAt));
        Assert.Equal((StockPickLine.Shorted, 2m, destination), (partial.Status, partial.QuantityPicked, partial.DestinationBinId));
        Assert.Equal((StockPickLine.Shorted, 0m), (nothing.Status, nothing.QuantityPicked));
        Assert.Null(nothing.DestinationBinId);
    }

    [Fact]
    public void Line_TracesAndCancels_AndStartsPending()
    {
        var line = Line(1m);
        var reservation = Guid.NewGuid();
        var kit = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        line.AssignTenant(tenant);
        Assert.Equal(StockPickLine.Pending, line.Status);
        line.Trace(reservation, kit);
        line.Cancel();

        Assert.Equal((reservation, kit, StockPickLine.Cancelled, tenant), (line.StockReservationId, line.KitProductId, line.Status, line.TenantId));
    }

    private static StockPickLine Line(decimal quantity) => new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), null, quantity, 1);
}
