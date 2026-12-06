// <copyright file="SalesReturnTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class SalesReturnTests
{
    private static readonly DateOnly Day = new(2026, 3, 1);
    private static readonly DateTime At = new(2026, 3, 2, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void New_StartsRequested()
    {
        var contact = Guid.NewGuid();

        var salesReturn = new SalesReturn(contact, " RMA-2026-0001 ", Day, " Broken ");

        Assert.Equal((contact, "RMA-2026-0001", Day, "Broken"), (salesReturn.ContactId, salesReturn.ReturnNumber, salesReturn.Date, salesReturn.Reason));
        Assert.Equal(SalesReturnStatus.Requested, salesReturn.Status);
        Assert.Null(salesReturn.TenantId);
        Assert.Null(salesReturn.CreditNoteId);
    }

    [Theory]
    [InlineData("", "reason")]
    [InlineData("RMA-1", " ")]
    public void New_RequiresANumberAndAReason(string number, string reason) =>
        Assert.Throws<ArgumentException>(() => new SalesReturn(Guid.NewGuid(), number, Day, reason));

    [Fact]
    public void AssignTenant_SetSourcesAndSetNotes_StoreTheirValues()
    {
        var tenant = Guid.NewGuid();
        var (order, note, invoice, warehouse) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var salesReturn = Created();

        salesReturn.AssignTenant(tenant);
        salesReturn.SetSources(order, note, invoice, warehouse);
        salesReturn.SetNotes(" n ");

        Assert.Equal(tenant, salesReturn.TenantId);
        Assert.Equal((order, note, invoice, warehouse), (salesReturn.SalesOrderId, salesReturn.DeliveryNoteId, salesReturn.InvoiceId, salesReturn.WarehouseId));
        Assert.Equal("n", salesReturn.Notes);
    }

    [Fact]
    public void Approve_RecordsTheApprovalAndAllowsReceiving()
    {
        var by = Guid.NewGuid();
        var salesReturn = Created();

        salesReturn.Approve(At, by);

        Assert.Equal(SalesReturnStatus.Approved, salesReturn.Status);
        Assert.Equal((At, by), (salesReturn.ApprovedAt, salesReturn.ApprovedBy));
    }

    [Fact]
    public void Reject_KeepsTheReason()
    {
        var salesReturn = Created();

        salesReturn.Reject(" Too late ");

        Assert.Equal((SalesReturnStatus.Rejected, "Too late"), (salesReturn.Status, salesReturn.RejectionReason));
    }

    [Fact]
    public void Reject_RequiresAReason() =>
        Assert.Throws<ArgumentException>(() => Created().Reject(" "));

    [Fact]
    public void Cancel_MovesARequestedOrApprovedReturnToCancelled()
    {
        var requested = Created();
        var approved = Created();
        approved.Approve(At, by: null);

        requested.Cancel();
        approved.Cancel();

        Assert.Equal(SalesReturnStatus.Cancelled, requested.Status);
        Assert.Equal(SalesReturnStatus.Cancelled, approved.Status);
    }

    [Fact]
    public void Receive_RecordsTheReceiptAndKeepsAKnownWarehouse()
    {
        var warehouse = Guid.NewGuid();
        var salesReturn = Created();
        salesReturn.SetSources(null, null, null, warehouse);
        salesReturn.Approve(At, by: null);

        salesReturn.Receive(At.AddDays(1), warehouseId: null);

        Assert.Equal((SalesReturnStatus.Received, At.AddDays(1), warehouse), (salesReturn.Status, salesReturn.ReceivedAt, salesReturn.WarehouseId));
    }

    [Fact]
    public void Receive_TakesTheWarehouseGiven()
    {
        var warehouse = Guid.NewGuid();
        var salesReturn = Created();
        salesReturn.Approve(At, by: null);

        salesReturn.Receive(At, warehouse);

        Assert.Equal(warehouse, salesReturn.WarehouseId);
    }

    [Fact]
    public void Credit_RecordsTheCreditNoteAndTheInvoice()
    {
        var (creditNote, invoice) = (Guid.NewGuid(), Guid.NewGuid());
        var salesReturn = Created();
        salesReturn.Approve(At, by: null);
        salesReturn.Receive(At, warehouseId: null);

        salesReturn.Credit(At.AddDays(2), creditNote, invoice);

        Assert.Equal((SalesReturnStatus.Credited, At.AddDays(2), creditNote, invoice), (salesReturn.Status, salesReturn.CreditedAt, salesReturn.CreditNoteId, salesReturn.InvoiceId));
    }

    [Fact]
    public void ChangeStatus_AllowsStayingInTheSameStatus()
    {
        var salesReturn = Created();

        salesReturn.ChangeStatus(SalesReturnStatus.Requested);

        Assert.Equal(SalesReturnStatus.Requested, salesReturn.Status);
    }

    [Theory]
    [InlineData(SalesReturnStatus.Received)]
    [InlineData(SalesReturnStatus.Credited)]
    public void ChangeStatus_RefusesAMoveTheMachineDoesNotAllow(string target)
    {
        var salesReturn = Created();

        var error = Assert.Throws<BusinessRuleViolationException>(() => salesReturn.ChangeStatus(target));

        Assert.Equal(SalesReturn.InvalidStatusTransitionCode, error.Code);
    }

    [Fact]
    public void ChangeStatus_RequiresAStatus() =>
        Assert.Throws<ArgumentNullException>(() => Created().ChangeStatus(null!));

    [Theory]
    [InlineData(SalesReturnStatus.Requested, SalesReturnStatus.Approved, true)]
    [InlineData(SalesReturnStatus.Requested, SalesReturnStatus.Rejected, true)]
    [InlineData(SalesReturnStatus.Approved, SalesReturnStatus.Received, true)]
    [InlineData(SalesReturnStatus.Received, SalesReturnStatus.Credited, true)]
    [InlineData(SalesReturnStatus.Received, SalesReturnStatus.Cancelled, false)]
    [InlineData(SalesReturnStatus.Credited, SalesReturnStatus.Requested, false)]
    public void Machine_FollowsTheLifecycle(string from, string to, bool allowed) =>
        Assert.Equal(allowed, SalesReturnStatus.Machine.Allows(from, to));

    [Fact]
    public void Active_ListsTheStatusesThatCountAgainstWhatCanBeReturned() =>
        Assert.Equal(
            [SalesReturnStatus.Requested, SalesReturnStatus.Approved, SalesReturnStatus.Received, SalesReturnStatus.Credited],
            SalesReturnStatus.Active);

    [Theory]
    [InlineData("resellable", true)]
    [InlineData("damaged", true)]
    [InlineData("lost", false)]
    [InlineData(null, false)]
    public void Conditions_RecognizeTheValidValues(string? value, bool expected) =>
        Assert.Equal(expected, SalesReturnConditions.IsValid(value));

    private static SalesReturn Created() => new(Guid.NewGuid(), "RMA-1", Day, "Broken");
}
