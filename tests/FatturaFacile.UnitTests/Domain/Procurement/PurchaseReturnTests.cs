// <copyright file="PurchaseReturnTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class PurchaseReturnTests
{
    private static readonly DateOnly Day = new(2026, 12, 2);
    private static readonly DateTime At = new(2026, 12, 3, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_StartsAsADraft()
    {
        var order = Guid.NewGuid();
        var supplier = Guid.NewGuid();
        var user = Guid.NewGuid();

        var purchaseReturn = new PurchaseReturn(order, supplier, " RTV-1 ", Day, user);

        Assert.Equal((order, supplier, "RTV-1", Day, user, PurchaseReturnStatuses.Draft), (purchaseReturn.PurchaseOrderId, purchaseReturn.SupplierId, purchaseReturn.ReturnNumber, purchaseReturn.ReturnDate, purchaseReturn.ReturnedByUserId, purchaseReturn.Status));
        Assert.Equal(0m, purchaseReturn.TotalAmount);
        _ = Assert.Throws<ArgumentException>(() => new PurchaseReturn(order, supplier, " ", Day, user));
    }

    [Fact]
    public void AssignTenantAndCompany_StoreTheScope()
    {
        var purchaseReturn = new PurchaseReturn(Guid.NewGuid(), Guid.NewGuid(), "RTV-1", Day, Guid.NewGuid());
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        purchaseReturn.AssignTenant(tenant);
        purchaseReturn.AssignCompany(company);

        Assert.Equal((tenant, company), (purchaseReturn.TenantId, purchaseReturn.CompanyId));
    }

    [Fact]
    public void Open_ACreditReturnRequestsACreditNote()
    {
        var purchaseReturn = new PurchaseReturn(Guid.NewGuid(), Guid.NewGuid(), "RTV-1", Day, Guid.NewGuid());
        var receipt = Guid.NewGuid();

        purchaseReturn.Open(credit: true, receipt, " Damaged ", " Pick up on Monday ", At);

        Assert.Equal((PurchaseReturnStatuses.CreditRequested, receipt, At, "Damaged", "Pick up on Monday"), (purchaseReturn.Status, purchaseReturn.PurchaseReceiptId, purchaseReturn.CreditNoteRequestedAt, purchaseReturn.Reason, purchaseReturn.Notes));
    }

    [Fact]
    public void Open_AReplacementReturnRequestsNewGoods()
    {
        var purchaseReturn = new PurchaseReturn(Guid.NewGuid(), Guid.NewGuid(), "RTV-1", Day, Guid.NewGuid());

        purchaseReturn.Open(credit: false, receiptId: null, reason: null, notes: null, At);

        Assert.Equal((PurchaseReturnStatuses.ReplacementRequested, null, null), (purchaseReturn.Status, purchaseReturn.PurchaseReceiptId, purchaseReturn.CreditNoteRequestedAt));
    }

    [Fact]
    public void SetTotal_StoresTheValueOfTheReturnedGoods()
    {
        var purchaseReturn = new PurchaseReturn(Guid.NewGuid(), Guid.NewGuid(), "RTV-1", Day, Guid.NewGuid());

        purchaseReturn.SetTotal(42.5m);

        Assert.Equal(42.5m, purchaseReturn.TotalAmount);
    }

    [Fact]
    public void Types_ListTheCreditAndTheReplacementType() => Assert.Equal(["credit", "replacement"], PurchaseReturnStatuses.Types);

    [Fact]
    public void LinkJournalEntry_KeepsTheEntryThatBookedTheCreditNote()
    {
        var purchaseReturn = new PurchaseReturn(Guid.NewGuid(), Guid.NewGuid(), "RET-1", Day, Guid.NewGuid());
        var entry = Guid.NewGuid();

        purchaseReturn.LinkJournalEntry(entry);

        Assert.Equal(entry, purchaseReturn.JournalEntryId);
    }
}
