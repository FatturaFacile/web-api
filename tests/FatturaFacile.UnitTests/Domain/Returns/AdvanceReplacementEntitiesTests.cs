// <copyright file="AdvanceReplacementEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Returns;

namespace FatturaFacile.UnitTests.Domain.Returns;

public sealed class AdvanceReplacementEntitiesTests
{
    private static readonly DateTime At = new(2026, 3, 2, 10, 0, 0, DateTimeKind.Utc);

    private static readonly DateOnly Shipped = new(2026, 3, 2);

    [Fact]
    public void AdvanceReplacementStatuses_AreKnown()
    {
        Assert.Equal(4, AdvanceReplacementStatuses.All.Count);
        Assert.True(AdvanceReplacementStatuses.IsValid("pending_defective_return"));
        Assert.True(AdvanceReplacementStatuses.IsValid(AdvanceReplacementStatuses.Cancelled));
        Assert.False(AdvanceReplacementStatuses.IsValid("lost"));
        Assert.False(AdvanceReplacementStatuses.IsValid(null));
        Assert.Equal(["new", "refurbished"], ReplacementUnitTypes.All);
    }

    [Fact]
    public void AdvanceReplacement_ComputesItsDueDateAndFollowsItsWorkflow()
    {
        var contact = Guid.NewGuid();
        var faulty = Guid.NewGuid();
        var replacementProduct = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        var warehouse = Guid.NewGuid();
        var movement = Guid.NewGuid();
        var replacement = new AdvanceReplacement(contact, "XSHP-2026-0001", faulty, replacementProduct, Shipped, 15);
        replacement.AssignTenant(tenant);

        Assert.Equal((AdvanceReplacementStatuses.PendingDefectiveReturn, new DateOnly(2026, 3, 17), 15, 1m, "EUR", ReplacementUnitTypes.New, tenant), (replacement.Status, replacement.ReturnDueOn, replacement.SlaDays, replacement.Quantity, replacement.Currency, replacement.ReplacementUnitType, replacement.TenantId));
        Assert.Equal((contact, faulty, replacementProduct, Shipped), (replacement.ContactId, replacement.FaultyProductId, replacement.ReplacementProductId, replacement.ShippedOn));

        var customerReturn = Guid.NewGuid();
        var rma = Guid.NewGuid();
        var invoice = Guid.NewGuid();
        var item = Guid.NewGuid();
        replacement.SetSources(customerReturn, rma, invoice);
        replacement.Describe(" F-1 ", " R-1 ", ReplacementUnitTypes.Refurbished, item, 2m);
        replacement.SetPenalty(120m, "chf", " Rush ");
        replacement.RecordShipment(warehouse, movement);
        Assert.Equal((customerReturn, rma, invoice, "F-1", "R-1", item, 2m, 120m, "CHF", "Rush", warehouse, movement), (replacement.CustomerReturnId, replacement.RmaId, replacement.OriginalInvoiceId, replacement.FaultySerialNumber, replacement.ReplacementSerialNumber, replacement.RefurbishedItemId, replacement.Quantity, replacement.PenaltyAmount, replacement.Currency, replacement.Notes, replacement.WarehouseId, replacement.OutboundStockMovementId));

        Assert.False(replacement.IsOverdue(Shipped.AddDays(15)));
        Assert.True(replacement.IsOverdue(Shipped.AddDays(16)));

        replacement.ReceiveDefective(At, null);
        Assert.Equal((AdvanceReplacementStatuses.DefectiveReceived, At, "Rush"), (replacement.Status, replacement.DefectiveReceivedAt, replacement.Notes));
        Assert.False(replacement.IsOverdue(Shipped.AddDays(40)));
        replacement.ReceiveDefective(At, " Back ");
        Assert.Equal("Back", replacement.Notes);
    }

    [Fact]
    public void AdvanceReplacement_RecordsTheOverdueBilling()
    {
        var replacement = new AdvanceReplacement(Guid.NewGuid(), "XSHP-2026-0002", Guid.NewGuid(), Guid.NewGuid(), Shipped, 1);
        var invoice = Guid.NewGuid();

        replacement.BillOverdue(At, invoice, "INV-9");

        Assert.Equal((AdvanceReplacementStatuses.OverdueBilled, invoice, "INV-9", At), (replacement.Status, replacement.PenaltyInvoiceId, replacement.PenaltyInvoiceNumber, replacement.BilledAt));
    }

    [Fact]
    public void AdvanceReplacement_RefusesInvalidValues()
    {
        var replacement = new AdvanceReplacement(Guid.NewGuid(), "XSHP-2026-0003", Guid.NewGuid(), Guid.NewGuid(), Shipped, AdvanceReplacement.MaxSlaDays);

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new AdvanceReplacement(Guid.NewGuid(), "X", Guid.NewGuid(), Guid.NewGuid(), Shipped, 0));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new AdvanceReplacement(Guid.NewGuid(), "X", Guid.NewGuid(), Guid.NewGuid(), Shipped, AdvanceReplacement.MaxSlaDays + 1));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => replacement.Describe(null, null, "other", null, 1m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => replacement.Describe(null, null, ReplacementUnitTypes.New, null, 0m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => replacement.SetPenalty(-1m, "EUR", null));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => replacement.SetPenalty(AdvanceReplacement.MaxPenalty + 1m, "EUR", null));
        _ = Assert.Throws<ArgumentException>(() => replacement.SetPenalty(1m, " ", null));
    }
}
