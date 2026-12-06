// <copyright file="PayablePaymentRunEditingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;

namespace FatturaFacile.UnitTests.Domain.Payables;

public sealed class PayablePaymentRunEditingTests
{
    private static readonly DateTime Now = new(2026, 6, 1, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Recall_TakesTheRunBackToADraftWithoutASubmitter()
    {
        var run = new PayablePaymentRun("PR-1", "EUR", new DateOnly(2026, 6, 30), new DateOnly(2026, 6, 1));
        run.Submit(Guid.NewGuid(), Now);

        run.Recall();

        Assert.Equal((PaymentRunStatuses.Draft, null, null), (run.Status, run.SubmittedBy, run.SubmittedAt));
    }

    [Fact]
    public void Empty_CancelsTheRunAndZeroesTheTotals()
    {
        var run = new PayablePaymentRun("PR-1", "EUR", new DateOnly(2026, 6, 30), new DateOnly(2026, 6, 1));
        run.ApplyTotals(new PlanTotals(100m, 10m, 2m, 88m, 3, 1), "[]");

        run.Empty("[{}]");

        Assert.Equal((PaymentRunStatuses.Cancelled, 0m, 0m, 0m, 0m, 0, 0, "[{}]"), (run.Status, run.DebitTotal, run.CreditNettedTotal, run.SkontoTotal, run.NetTotal, run.ItemsCount, run.TransfersCount, run.Excluded));
    }
}
