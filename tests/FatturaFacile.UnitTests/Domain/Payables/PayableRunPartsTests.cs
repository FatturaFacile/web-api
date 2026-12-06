// <copyright file="PayableRunPartsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;

namespace FatturaFacile.UnitTests.Domain.Payables;

public sealed class PayableRunPartsTests
{
    [Fact]
    public void RunItem_TakesTheFiguresOfThePlannedRow()
    {
        var run = Guid.NewGuid();
        var item = Guid.NewGuid();
        var supplier = Guid.NewGuid();
        var transfer = Guid.NewGuid();
        var row = new PayablePaymentRunItem(run, item, supplier, PayableKinds.Invoice, PayableSelectionReasons.Skonto);
        var planned = new PlannedItem(item, supplier, PayableKinds.Invoice, "A-1", new DateOnly(2026, 4, 1), PayableSelectionReasons.Skonto, 100m, 2m, new DateOnly(2026, 3, 10), 2m, 10m, 88m, 0m, "CH93");

        row.AssignTenant(Guid.NewGuid());
        row.Apply(planned, transfer);

        Assert.Equal((run, item, supplier, PayableKinds.Invoice), (row.PaymentRunId, row.OpenItemId, row.SupplierId, row.Kind));
        Assert.Equal((transfer, 100m, 2m, 2m), (row.TransferId, row.OpenAmount, row.SkontoPercentage, row.SkontoAmount));
        Assert.Equal((10m, 88m, 0m, new DateOnly(2026, 3, 10)), (row.CreditAppliedAmount, row.CashAmount, row.CreditUsedAmount, row.SkontoDeadline));
        Assert.NotNull(row.TenantId);
    }

    [Fact]
    public void RunItem_RejectsANullRow()
    {
        var row = new PayablePaymentRunItem(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), PayableKinds.Invoice, PayableSelectionReasons.Due);

        Assert.Throws<ArgumentNullException>(() => row.Apply(null!, null));
    }

    [Fact]
    public void Transfer_IsPendingUntilPaidAndNettedWhenNothingIsDue()
    {
        var supplier = Guid.NewGuid();
        var pending = new PayablePaymentRunTransfer(Guid.NewGuid(), supplier, "EUR");
        var netted = new PayablePaymentRunTransfer(Guid.NewGuid(), supplier, "EUR");

        pending.AssignTenant(Guid.NewGuid());
        pending.Apply(new PlannedTransfer(supplier, "CH93", "EUR", 100m, 2m, 10m, 88m, [Guid.NewGuid(), Guid.NewGuid()], ["A", "B"]), "Run PR-1");
        netted.Apply(new PlannedTransfer(supplier, null, "EUR", 10m, 0m, 10m, 0m, [Guid.NewGuid()], ["C"]), "Run PR-1");

        Assert.Equal((PayablePaymentRunTransfer.StatusPending, "CH93", 2, 88m), (pending.Status, pending.CreditorIban, pending.ItemsCount, pending.Amount));
        Assert.Equal((100m, 2m, 10m, "Run PR-1"), (pending.GrossAmount, pending.SkontoAmount, pending.CreditNettedAmount, pending.Reference));
        Assert.Equal(PayablePaymentRunTransfer.StatusNetted, netted.Status);
        Assert.NotNull(pending.TenantId);

        pending.MarkPaid();
        netted.MarkPaid();

        Assert.Equal(PayablePaymentRunTransfer.StatusPaid, pending.Status);
        Assert.Equal(PayablePaymentRunTransfer.StatusNetted, netted.Status);
    }

    [Fact]
    public void Transfer_RejectsANullPlan()
    {
        var transfer = new PayablePaymentRunTransfer(Guid.NewGuid(), Guid.NewGuid(), "EUR");

        Assert.Throws<ArgumentNullException>(() => transfer.Apply(null!, "x"));
    }

    [Fact]
    public void Offset_KeepsItsSides()
    {
        var run = Guid.NewGuid();
        var debit = Guid.NewGuid();
        var credit = Guid.NewGuid();

        var offset = new PayablePaymentRunOffset(run, debit, credit, 12.5m);
        offset.AssignTenant(Guid.NewGuid());

        Assert.Equal((run, debit, credit, 12.5m), (offset.PaymentRunId, offset.DebitItemId, offset.CreditItemId, offset.Amount));
        Assert.NotNull(offset.TenantId);
    }

    [Fact]
    public void Event_DescribesTheChange()
    {
        var item = Guid.NewGuid();
        var at = new DateTime(2026, 6, 1, 8, 0, 0, DateTimeKind.Utc);
        var actor = Guid.NewGuid();

        var entry = new PayableOpenItemEvent(item, PayableOpenItemEvent.Blocked, at);
        entry.AssignTenant(Guid.NewGuid());
        entry.Describe("open", "blocked", "Check", actor, "{}");

        Assert.Equal((item, PayableOpenItemEvent.Blocked, at), (entry.OpenItemId, entry.EventName, entry.OccurredAt));
        Assert.Equal(("open", "blocked", "Check", actor, "{}"), (entry.FromStatus, entry.ToStatus, entry.Reason, entry.ActorId, entry.Context));
        Assert.NotNull(entry.TenantId);
    }
}
