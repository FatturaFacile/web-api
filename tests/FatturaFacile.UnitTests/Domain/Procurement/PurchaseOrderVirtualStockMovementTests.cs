// <copyright file="PurchaseOrderVirtualStockMovementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class PurchaseOrderVirtualStockMovementTests
{
    private static readonly DateTime Moment = new(2026, 12, 2, 9, 30, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_StoresTheDropshipmentLineDirectionAndMoment()
    {
        var dropship = Guid.NewGuid();
        var line = Guid.NewGuid();

        var movement = new PurchaseOrderVirtualStockMovement(dropship, line, PurchaseOrderVirtualStockMovement.In, Moment);

        Assert.Equal((dropship, line, "in", Moment, 0m), (movement.DropshipId, movement.PurchaseOrderLineId, movement.Direction, movement.MovedAt, movement.ValuedAmount));
    }

    [Fact]
    public void Value_StoresTheQuantityAndTheValue()
    {
        var movement = new PurchaseOrderVirtualStockMovement(Guid.NewGuid(), Guid.NewGuid(), PurchaseOrderVirtualStockMovement.Out, Moment);

        movement.Value(12.5m, " KG ", 2.5m, 31.25m);

        Assert.Equal(("out", 12.5m, "KG", 2.5m, 31.25m), (movement.Direction, movement.QuantityBase, movement.BaseUom, movement.UnitCostBase, movement.ValuedAmount));
    }

    [Fact]
    public void Value_AnEmptyBaseUnitIsCleared()
    {
        var movement = new PurchaseOrderVirtualStockMovement(Guid.NewGuid(), Guid.NewGuid(), PurchaseOrderVirtualStockMovement.In, Moment);

        movement.Value(1m, " ", 1m, 1m);

        Assert.Null(movement.BaseUom);
    }

    [Fact]
    public void Constructor_RefusesAnEmptyDirection() =>
        Assert.ThrowsAny<ArgumentException>(() => new PurchaseOrderVirtualStockMovement(Guid.NewGuid(), Guid.NewGuid(), " ", Moment));

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var movement = new PurchaseOrderVirtualStockMovement(Guid.NewGuid(), Guid.NewGuid(), PurchaseOrderVirtualStockMovement.In, Moment);
        var tenant = Guid.NewGuid();

        movement.AssignTenant(tenant);

        Assert.Equal(tenant, movement.TenantId);
    }
}
