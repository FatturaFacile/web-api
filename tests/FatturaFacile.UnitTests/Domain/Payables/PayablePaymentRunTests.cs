// <copyright file="PayablePaymentRunTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;

namespace FatturaFacile.UnitTests.Domain.Payables;

public sealed class PayablePaymentRunTests
{
    private static readonly DateTime Now = new(2026, 6, 1, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void New_IsADraftWithDefaults()
    {
        var run = new PayablePaymentRun("PR-1", "EUR", new DateOnly(2026, 6, 30), new DateOnly(2026, 6, 1));

        Assert.Equal(("PR-1", "EUR", PaymentRunStatuses.Draft), (run.RunNumber, run.Currency, run.Status));
        Assert.Equal((new DateOnly(2026, 6, 30), new DateOnly(2026, 6, 1)), (run.CutoffDate, run.ExecutionDate));
        Assert.True(run.IncludeSkonto);
        Assert.True(run.NetCreditNotes);
        Assert.Null(run.TenantId);
    }

    [Fact]
    public void Configure_AndApplyTotals_StoreThePlan()
    {
        var run = new PayablePaymentRun("PR-1", "EUR", new DateOnly(2026, 6, 30), new DateOnly(2026, 6, 1));
        var bank = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        run.AssignTenant(tenant);
        run.Configure(includeSkonto: false, netCreditNotes: false, "[\"a\"]", bank, "Notes");
        run.ApplyTotals(new PlanTotals(100m, 10m, 2m, 88m, 3, 1), "[]");

        Assert.Equal((false, false, "[\"a\"]", bank, "Notes"), (run.IncludeSkonto, run.NetCreditNotes, run.SupplierIds, run.BankAccountId, run.Notes));
        Assert.Equal((100m, 10m, 2m, 88m, 3, 1), (run.DebitTotal, run.CreditNettedTotal, run.SkontoTotal, run.NetTotal, run.ItemsCount, run.TransfersCount));
        Assert.Equal(("[]", tenant), (run.Excluded, run.TenantId));
    }

    [Fact]
    public void ApplyTotals_RejectsNullTotals()
    {
        var run = new PayablePaymentRun("PR-1", "EUR", new DateOnly(2026, 6, 30), new DateOnly(2026, 6, 1));

        Assert.Throws<ArgumentNullException>(() => run.ApplyTotals(null!, null));
    }

    [Fact]
    public void Lifecycle_RecordsWhoDidWhat()
    {
        var run = new PayablePaymentRun("PR-1", "EUR", new DateOnly(2026, 6, 30), new DateOnly(2026, 6, 1));
        var submitter = Guid.NewGuid();
        var approver = Guid.NewGuid();
        var executor = Guid.NewGuid();

        run.Submit(submitter, Now);
        Assert.Equal((PaymentRunStatuses.PendingCfoApproval, submitter, Now), (run.Status, run.SubmittedBy, run.SubmittedAt));

        run.Approve(approver, Now.AddHours(1));
        Assert.Equal((PaymentRunStatuses.Authorized, approver, Now.AddHours(1)), (run.Status, run.ApprovedBy, run.ApprovedAt));

        run.Execute(executor, Now.AddHours(2));
        Assert.Equal((PaymentRunStatuses.Executed, executor, Now.AddHours(2)), (run.Status, run.ExecutedBy, run.ExecutedAt));
    }

    [Fact]
    public void Reject_KeepsTheReason()
    {
        var run = new PayablePaymentRun("PR-1", "EUR", new DateOnly(2026, 6, 30), new DateOnly(2026, 6, 1));
        var cfo = Guid.NewGuid();

        run.Reject(cfo, Now, "Cash flow");

        Assert.Equal((PaymentRunStatuses.Rejected, cfo, Now, "Cash flow"), (run.Status, run.RejectedBy, run.RejectedAt, run.RejectionReason));
    }

    [Fact]
    public void Cancel_AppendsTheReasonToTheNotes()
    {
        var run = new PayablePaymentRun("PR-1", "EUR", new DateOnly(2026, 6, 30), new DateOnly(2026, 6, 1));

        run.Cancel(reason: null);
        Assert.Equal(PaymentRunStatuses.Cancelled, run.Status);
        Assert.Null(run.Notes);

        run.Cancel("First");
        run.Cancel("Second");

        Assert.Equal("First\nSecond", run.Notes);
    }
}
