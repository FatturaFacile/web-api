// <copyright file="TreasuryCashAndProposalEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.UnitTests.Domain.Treasury;

public sealed class TreasuryCashAndProposalEntitiesTests
{
    private static readonly DateOnly Day = new(2026, 3, 10);

    [Fact]
    public void CashRegister_StartsActiveWithItsOpeningCash_AndMovesWithMovements()
    {
        var register = new CashRegister("CASH-1", " Front desk ", "eur", Guid.NewGuid(), 100m);

        register.ApplyMovement(25.5m);
        register.ApplyMovement(-10m);

        Assert.Equal(("CASH-1", "Front desk", "EUR", 100m, 115.5m, true), (register.Code, register.Name, register.Currency, register.OpeningBalance, register.CurrentBalance, register.IsActive));
        Assert.Null(register.LastClosedDate);
        Assert.False(register.IsClosedOn(Day));
    }

    [Fact]
    public void CashRegister_CloseDay_SetsTheCountedCash_AndClosesTheDaysUpToIt()
    {
        var register = new CashRegister("CASH-2", "Till", "CHF", Guid.NewGuid(), 0m);

        register.CloseDay(Day, 42m);

        Assert.Equal((42m, Day), (register.CurrentBalance, register.LastClosedDate));
        Assert.True(register.IsClosedOn(Day));
        Assert.True(register.IsClosedOn(Day.AddDays(-1)));
        Assert.False(register.IsClosedOn(Day.AddDays(1)));
        _ = Assert.Throws<ArgumentException>(() => new CashRegister(" ", "Till", "CHF", Guid.NewGuid(), 0m));
    }

    [Fact]
    public void CashMovement_KeepsItsFields_AndLinksItsJournal()
    {
        var counter = Guid.NewGuid();
        var movement = new CashMovement(Guid.NewGuid(), Day, CashMovementDirections.In, CashPaymentMethods.Cheque, 12m, counter, "Sale", null, "key-1");
        var entry = Guid.NewGuid();

        movement.LinkJournal(entry);
        movement.AssignTenant(Guid.NewGuid());

        Assert.Equal(("in", "cheque", 12m, counter, "Sale", null, "key-1", entry), (movement.Direction, movement.PaymentMethod, movement.Amount, movement.CounterAccountId, movement.Description, movement.Reference, movement.IdempotencyKey, movement.JournalEntryId));
        Assert.NotNull(movement.TenantId);
        Assert.Equal(["in", "out"], CashMovementDirections.All);
        Assert.Equal(["cash", "cheque"], CashPaymentMethods.All);
        _ = Assert.Throws<ArgumentException>(() => new CashMovement(Guid.NewGuid(), Day, "in", "cash", 1m, counter, " ", null, "k"));
    }

    [Fact]
    public void CashClosing_ComputesTheDifference_AndLinksTheJournal()
    {
        var closing = new CashClosing(Guid.NewGuid(), Day, 70m, 50m, 0m, 120m, 110m, "Short");
        var entry = Guid.NewGuid();

        closing.LinkDifferenceJournal(entry);
        closing.AssignTenant(Guid.NewGuid());

        Assert.Equal((-10m, "Short", entry), (closing.Difference, closing.Notes, closing.DifferenceJournalEntryId));
        Assert.Equal((70m, 50m, 0m, 120m, 110m), (closing.OpeningBalance, closing.TotalIn, closing.TotalOut, closing.ExpectedBalance, closing.CountedBalance));
        Assert.NotNull(closing.TenantId);
    }

    [Fact]
    public void PaymentProposal_IsDecidedOnce_ApprovedOrRejected()
    {
        var proposal = new PaymentProposal("PP-1", Guid.NewGuid(), PaymentProposalFormats.SepaPain001It, Day, Day.AddDays(30), true, "eur", 100m, 2m, 3);
        var approved = new PaymentProposal("PP-2", Guid.NewGuid(), PaymentProposalFormats.IsoPain001Ch, Day, Day, false, "CHF", 1m, 0m, 1);
        var approver = Guid.NewGuid();
        var at = new DateTime(2026, 3, 10, 8, 0, 0, DateTimeKind.Utc);

        Assert.True(proposal.IsDraft);
        proposal.Reject("Not now");
        approved.Approve(approver, at, null);
        approved.AssignTenant(Guid.NewGuid());

        Assert.Equal((PaymentProposalStatuses.Rejected, "Not now", false, "EUR"), (proposal.Status, proposal.RejectionReason, proposal.IsDraft, proposal.Currency));
        Assert.Equal((PaymentProposalStatuses.Converted, approver, at, null), (approved.Status, approved.ApprovedBy, approved.ApprovedAt, approved.PaymentBatchId));
        Assert.NotNull(approved.TenantId);
        Assert.Equal(3, PaymentProposalStatuses.All.Count);
        Assert.Equal(["sepa_pain_001_it", "iso_pain_001_ch"], PaymentProposalFormats.All);
        _ = Assert.Throws<ArgumentException>(() => proposal.Reject(" "));
    }

    [Fact]
    public void PaymentProposalLine_KeepsTheSelection()
    {
        var line = new PaymentProposalLine(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), PaymentProposalReasons.Discount, Day, Day.AddDays(-2), 122m, 2.44m, 119.56m);

        line.AssignTenant(Guid.NewGuid());

        Assert.Equal(("discount", Day, Day.AddDays(-2), 122m, 2.44m, 119.56m), (line.SelectionReason, line.DueDate, line.DiscountDeadline, line.OpenAmount, line.DiscountAmount, line.Amount));
        Assert.NotNull(line.TenantId);
        Assert.Equal("due", PaymentProposalReasons.Due);
    }
}
