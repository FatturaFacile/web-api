// <copyright file="InvoicingDocumentTransitionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class InvoicingDocumentTransitionsTests
{
    private static readonly DateOnly Day = new(2026, 3, 1);

    private static readonly DateTime Moment = new(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Quote_SubmitApproveAndReject_FollowTheStateMachine()
    {
        var approved = NewQuote();
        var approver = Guid.NewGuid();
        approved.SubmitForApproval();
        approved.Approve(approver, Moment);
        var rejected = NewQuote();
        rejected.SubmitForApproval();
        rejected.Reject("Too expensive");

        Assert.Equal((QuoteStatus.Approved, approver, Moment), (approved.Status, approved.ApprovedBy, approved.ApprovedAt));
        Assert.Equal(QuoteStatus.Rejected, rejected.Status);
        Assert.Equal("Rejection reason: Too expensive", rejected.Notes);
        Assert.Null(approved.WorkflowInstanceId);
    }

    [Fact]
    public void Quote_Reject_AppendsToExistingNotesAndIgnoresAnEmptyReason()
    {
        var withNotes = NewQuote();
        withNotes.SetTexts("Thanks", null);
        withNotes.Reject("No budget");
        var withoutReason = NewQuote();
        withoutReason.Reject(null);
        var emptyReason = NewQuote();
        emptyReason.Reject(string.Empty);

        Assert.Equal("Thanks\nRejection reason: No budget", withNotes.Notes);
        Assert.Null(withoutReason.Notes);
        Assert.Null(emptyReason.Notes);
    }

    [Fact]
    public void Quote_Accept_SetsTheSignatureTimeOnlyOnce()
    {
        var quote = NewQuote();
        quote.Accept(Moment);
        quote.Accept(Moment.AddDays(1));

        Assert.Equal((QuoteStatus.Accepted, Moment), (quote.Status, quote.SignedAt));
    }

    [Fact]
    public void Quote_Transitions_RefuseMovesTheMachineForbids()
    {
        var accepted = NewQuote();
        accepted.Accept(Moment);
        var rejected = NewQuote();
        rejected.Reject(null);

        Assert.Throws<BusinessRuleViolationException>(accepted.SubmitForApproval);
        Assert.Throws<BusinessRuleViolationException>(() => accepted.Approve(null, Moment));
        Assert.Throws<BusinessRuleViolationException>(() => rejected.Accept(Moment));
        Assert.Throws<BusinessRuleViolationException>(() => accepted.Reject("late"));
    }

    [Fact]
    public void SalesOrder_Approve_StoresTheApproverAndTheTime()
    {
        var order = new SalesOrder(Guid.NewGuid(), "SO-1", Day, "EUR");
        var approver = Guid.NewGuid();

        order.Approve(approver, Moment);

        Assert.Equal((SalesOrderStatus.Approved, approver, Moment), (order.Status, order.ApprovedBy, order.ApprovedAt));
    }

    [Fact]
    public void SalesOrder_Approve_IsRefusedForAnOrderOnHoldOrCancelled()
    {
        var onHold = new SalesOrder(Guid.NewGuid(), "SO-1", Day, "EUR");
        onHold.PlaceOnCreditHold("Over the limit");
        var cancelled = new SalesOrder(Guid.NewGuid(), "SO-2", Day, "EUR");
        cancelled.Cancel("No longer needed");

        Assert.Throws<BusinessRuleViolationException>(() => onHold.Approve(null, Moment));
        Assert.Throws<BusinessRuleViolationException>(() => cancelled.Approve(null, Moment));
    }

    [Fact]
    public void DeliveryNote_ConfirmDelivery_MarksADispatchedNoteDeliveredAndKeepsTheFirstTime()
    {
        var note = new DeliveryNote(Guid.NewGuid(), "DDT-1", Day);
        note.Issue(Moment, Moment);

        note.ConfirmDelivery(Moment.AddDays(1));
        note.ConfirmDelivery(Moment.AddDays(2));

        Assert.Equal((DeliveryShippingStatus.Delivered, Moment.AddDays(1)), (note.ShippingStatus, note.DeliveredAt));
        Assert.Equal(DeliveryNoteStatus.Issued, note.Status);
    }

    [Fact]
    public void DeliveryNote_ConfirmDelivery_IsRefusedForADraft()
    {
        var note = new DeliveryNote(Guid.NewGuid(), "DDT-1", Day);

        var error = Assert.Throws<BusinessRuleViolationException>(() => note.ConfirmDelivery(Moment));

        Assert.Equal(DeliveryNote.NotDispatchedCode, error.Code);
        Assert.Null(note.DeliveredAt);
    }

    private static Quote NewQuote() => new(Guid.NewGuid(), "QT-1", Day, "EUR");
}
