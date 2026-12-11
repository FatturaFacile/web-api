// <copyright file="InventoryRepairErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Repairs;
using FatturaFacile.Application.Inventory.Replenishment;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class InventoryRepairErrorsTests
{
    [Fact]
    public void RepairErrors_CarryTheirCodesMessagesAndParameters()
    {
        var noCustomer = InventoryRepairErrors.WithoutCustomer();
        var transition = InventoryRepairErrors.TransitionNotAllowed("received", "ready");
        var closed = InventoryRepairErrors.NoMoreParts("ready");
        var unlocated = InventoryRepairErrors.BinUnlocated();

        Assert.Equal(InventoryRepairErrors.NoCustomer, noCustomer.Code);
        Assert.Equal(InventoryRepairErrors.InvalidTransition, transition.Code);
        Assert.Equal("A repair in status [received] cannot become [ready].", transition.Message);
        Assert.Equal("received", transition.Parameters["from"]);
        Assert.Equal("ready", transition.Parameters["to"]);
        Assert.Equal(InventoryRepairErrors.ClosedForParts, closed.Code);
        Assert.Equal("A repair in status [ready] takes no more parts.", closed.Message);
        Assert.Equal("ready", closed.Parameters["status"]);
        Assert.Equal(InventoryRepairErrors.BinWithoutWarehouse, unlocated.Code);
        Assert.Equal("source_bin_id", unlocated.Field);
    }

    [Fact]
    public void ReplenishmentErrors_CarryTheirCodesAndFields()
    {
        var below = InventoryReplenishmentErrors.PointBelowMinimum();
        var above = InventoryReplenishmentErrors.MaximumBelowPoint();
        var taken = InventoryReplenishmentErrors.AlreadyRuled();

        Assert.Equal((InventoryReplenishmentErrors.ReorderPointBelowMinimum, "reorder_point"), (below.Code, below.Field));
        Assert.Equal((InventoryReplenishmentErrors.MaximumBelowReorderPoint, "max_stock_level"), (above.Code, above.Field));
        Assert.Equal((InventoryReplenishmentErrors.RuleTaken, "stock_item_id"), (taken.Code, taken.Field));
    }

    [Theory]
    [InlineData(1, 2, 3, true)]
    [InlineData(2, 2, 2, true)]
    [InlineData(3, 2, 5, false)]
    [InlineData(1, 6, 5, false)]
    public void Levels_MustNotDecrease(int minimum, int point, int maximum, bool consistent)
    {
        if (consistent)
        {
            ReorderRuleLevels.Ensure(minimum, point, maximum);
            return;
        }

        _ = Assert.Throws<FieldRuleViolationException>(() => ReorderRuleLevels.Ensure(minimum, point, maximum));
    }

    [Fact]
    public void Warranty_IsNone_WithoutAnEndDate()
    {
        var serial = new StockSerialNumber(Guid.CreateVersion7(), "SN-1");

        var status = RepairWarranty.StatusOf(serial, new DateOnly(2026, 6, 1));

        Assert.Equal(RepairWarranty.None, status.Status);
        Assert.Null(status.DaysLeft);
    }

    [Theory]
    [InlineData(2026, 5, 31, "not_started", null)]
    [InlineData(2026, 6, 1, "active", 30)]
    [InlineData(2026, 7, 1, "active", 0)]
    [InlineData(2026, 7, 2, "expired", 0)]
    public void Warranty_FollowsTheDatesOnTheSerial(int year, int month, int day, string expected, int? daysLeft)
    {
        var serial = new StockSerialNumber(Guid.CreateVersion7(), "SN-1");
        serial.SetWarranty(new DateOnly(2026, 6, 1), new DateOnly(2026, 7, 1));

        var status = RepairWarranty.StatusOf(serial, new DateOnly(year, month, day));

        Assert.Equal((expected, daysLeft), (status.Status, status.DaysLeft));
    }

    [Fact]
    public void Warranty_WithoutAStartDate_CoversUntilTheEnd()
    {
        var serial = new StockSerialNumber(Guid.CreateVersion7(), "SN-1");
        serial.SetWarranty(null, new DateOnly(2026, 7, 1));

        Assert.Equal(RepairWarranty.Active, RepairWarranty.StatusOf(serial, new DateOnly(2020, 1, 1)).Status);
    }
}
