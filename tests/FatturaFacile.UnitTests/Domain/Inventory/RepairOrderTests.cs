// <copyright file="RepairOrderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class RepairOrderTests
{
    private static readonly DateTime Now = new(2026, 12, 11, 9, 0, 0, DateTimeKind.Utc);

    private static RepairOrder NewRepair() => new("REP-1", Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), "Does not start", Now);

    [Fact]
    public void NewRepair_IsReceived_WithNoAmounts()
    {
        var repair = NewRepair();

        Assert.Equal((RepairOrder.Received, 0m, 0m, false), (repair.Status, repair.LabourAmount, repair.PartsAmount, repair.IsUnderWarranty));
        Assert.Equal(("REP-1", "Does not start", Now), (repair.RepairNumber, repair.FaultDescription, repair.ReceivedAt));
    }

    [Theory]
    [InlineData("received", "diagnosing", true)]
    [InlineData("received", "cancelled", true)]
    [InlineData("received", "ready", false)]
    [InlineData("diagnosing", "waiting_parts", true)]
    [InlineData("diagnosing", "repairing", true)]
    [InlineData("diagnosing", "ready", true)]
    [InlineData("waiting_parts", "repairing", true)]
    [InlineData("waiting_parts", "ready", false)]
    [InlineData("repairing", "waiting_parts", true)]
    [InlineData("repairing", "ready", true)]
    [InlineData("ready", "delivered", true)]
    [InlineData("ready", "cancelled", false)]
    [InlineData("delivered", "cancelled", false)]
    [InlineData("cancelled", "diagnosing", false)]
    public void CanMoveTo_FollowsTheRepairSteps(string from, string to, bool allowed)
    {
        var repair = NewRepair();
        repair.Advance(from, null, null, null, Now);

        Assert.Equal(allowed, repair.CanMoveTo(to));
    }

    [Fact]
    public void Advance_KeepsTheNotesThatAreNotSent_AndStampsTheDelivery()
    {
        var repair = NewRepair();
        repair.Advance(RepairOrder.Diagnosing, "Burnt fuse", "Replace", 40m, Now);

        repair.Advance(RepairOrder.Delivered, null, null, null, Now.AddDays(2));

        Assert.Equal(("Burnt fuse", "Replace", 40m, RepairOrder.Delivered), (repair.Diagnosis, repair.Resolution, repair.LabourAmount, repair.Status));
        Assert.Equal(Now.AddDays(2), repair.DeliveredAt);
    }

    [Fact]
    public void Advance_NeedsAStatus()
    {
        var repair = NewRepair();

        Assert.Throws<ArgumentException>(() => repair.Advance(" ", null, null, null, Now));
    }

    [Fact]
    public void IntakeInvoiceAndParts_StoreTheirValues()
    {
        var repair = NewRepair();
        var invoice = Guid.CreateVersion7();
        var tenant = Guid.CreateVersion7();

        repair.Intake(199.5m, "CHF", isUnderWarranty: true);
        repair.AddPartsAmount(10m);
        repair.AddPartsAmount(2.5m);
        repair.MarkInvoiced(invoice, Now);
        repair.AssignTenant(tenant);

        Assert.Equal((199.5m, "CHF", true, 12.5m), (repair.PurchaseValue, repair.PurchaseCurrency, repair.IsUnderWarranty, repair.PartsAmount));
        Assert.Equal((invoice, Now, tenant), (repair.InvoiceId, repair.InvoicedAt, repair.TenantId));
    }

    [Fact]
    public void Line_KeepsItsValues()
    {
        var repair = Guid.CreateVersion7();
        var item = Guid.CreateVersion7();
        var lot = Guid.CreateVersion7();
        var movement = Guid.CreateVersion7();

        var line = new RepairOrderLine(repair, item, lot, 2m, 1.5m, 3m, movement);
        line.AssignTenant(repair);

        Assert.Equal((repair, item, lot, 2m, 1.5m, 3m, movement), (line.RepairOrderId, line.StockItemId, line.LotId, line.Quantity, line.UnitCost, line.LineTotal, line.StockMovementId));
        Assert.Equal(repair, line.TenantId);
    }
}
