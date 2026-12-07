// <copyright file="ReconciliationAndPayrollEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class ReconciliationAndPayrollEntitiesTests
{
    [Fact]
    public void ReconciliationRun_KeepsWhatItWasGiven_AndTakesTenantCompanyAndUser()
    {
        var period = Guid.NewGuid();
        var account = Guid.NewGuid();
        var at = new DateTime(2026, 3, 31, 10, 0, 0, DateTimeKind.Utc);
        var run = new ReconciliationRun(ReconciliationTypes.SubledgerAr, period, account, ReconciliationTypes.Discrepancy, 100m, 90m, 10m, at, "notes");
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();
        var user = Guid.NewGuid();

        run.AssignTenant(tenant);
        run.AssignCompany(company);
        run.RecordUser(user);

        Assert.Equal((ReconciliationTypes.SubledgerAr, period, account, ReconciliationTypes.Discrepancy), (run.ReconciliationType, run.PeriodId, run.AccountId, run.Status));
        Assert.Equal((100m, 90m, 10m, at, "notes"), (run.GlBalance, run.SubledgerBalance, run.VarianceAmount, run.ReconciledAt, run.Notes));
        Assert.Equal((tenant, company, user), (run.TenantId, run.CompanyId, run.ReconciledBy));
    }

    [Fact]
    public void ReconciliationItem_KeepsWhatItWasGiven_AndTakesTheTenant()
    {
        var run = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        var item = new ReconciliationItem(run, "SUMMARY-SUBLEDGER_AR", 100m, 0m, isMatched: true, ReconciliationTypes.Automatic);

        item.AssignTenant(tenant);

        Assert.Equal((run, "SUMMARY-SUBLEDGER_AR", 100m, 0m, true, ReconciliationTypes.Automatic, tenant), (item.ReconciliationRunId, item.ItemReference, item.ItemAmount, item.VarianceAmount, item.IsMatched, item.MatchType, item.TenantId));
    }

    [Fact]
    public void JournalLineLettering_KeepsTheLineTheAccountTheCodeAndTheDate()
    {
        var line = Guid.NewGuid();
        var account = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        var lettering = new JournalLineLettering(line, account, "AA", new DateOnly(2026, 3, 31));

        lettering.AssignTenant(tenant);

        Assert.Equal((line, account, "AA", new DateOnly(2026, 3, 31), tenant), (lettering.JournalLineId, lettering.AccountId, lettering.LetteringCode, lettering.LetteredOn, lettering.TenantId));
    }

    [Fact]
    public void PayrollLedgerPosting_StartsPending_AndIsPostedThenReversed()
    {
        var run = Guid.NewGuid();
        var posting = new PayrollLedgerPosting(run, new DateOnly(2026, 3, 31), "EUR", "{}");
        var entry = Guid.NewGuid();

        Assert.Equal((PayrollPostingStatuses.Pending, run, "EUR", "{}", null), (posting.Status, posting.PayrollRunId, posting.Currency, posting.Payload, posting.JournalEntryId));

        posting.Remember("waiting for the period");
        posting.MarkPosted(entry);
        Assert.Equal((PayrollPostingStatuses.Posted, entry, null), (posting.Status, posting.JournalEntryId, posting.LastError));

        posting.Remember("again");
        posting.MarkReversed();
        Assert.Equal((PayrollPostingStatuses.Reversed, entry, null), (posting.Status, posting.JournalEntryId, posting.LastError));
    }

    [Fact]
    public void PayrollLedgerPosting_Remember_KeepsTheReason()
    {
        var posting = new PayrollLedgerPosting(Guid.NewGuid(), new DateOnly(2026, 3, 31), "EUR", "{}");

        posting.Remember("configure the salary cost account");

        Assert.Equal("configure the salary cost account", posting.LastError);
        Assert.Equal(PayrollPostingStatuses.Pending, posting.Status);
    }
}
