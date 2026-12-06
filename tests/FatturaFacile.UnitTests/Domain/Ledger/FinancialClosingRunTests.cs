// <copyright file="FinancialClosingRunTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class FinancialClosingRunTests
{
    private static readonly DateTime Instant = new(2027, 2, 1, 9, 30, 0, DateTimeKind.Utc);

    [Fact]
    public void NewRun_IsACompletedYearEndRun()
    {
        var periodId = Guid.NewGuid();
        var journalId = Guid.NewGuid();
        var user = Guid.NewGuid();

        var run = new FinancialClosingRun(periodId, journalId, -12.5m, user, Instant);

        Assert.Equal((periodId, FinancialClosingRun.YearEndType, FinancialClosingRun.CompletedStatus), (run.FiscalPeriodId, run.ClosingType, run.Status));
        Assert.Equal((journalId, -12.5m, user, Instant), (run.ClosingJournalId, run.NetIncomeAmount, run.ExecutedBy, run.ExecutedAt));
    }

    [Fact]
    public void NewRun_AcceptsARunWithoutAJournal()
    {
        var run = new FinancialClosingRun(Guid.NewGuid(), closingJournalId: null, 0m, Guid.NewGuid(), Instant);

        Assert.Null(run.ClosingJournalId);
    }

    [Fact]
    public void LinkRetainedEarnings_StoresAndClearsTheJournal()
    {
        var run = new FinancialClosingRun(Guid.NewGuid(), Guid.NewGuid(), 10m, Guid.NewGuid(), Instant);
        var journal = Guid.NewGuid();

        run.LinkRetainedEarnings(journal);
        Assert.Equal(journal, run.RetainedEarningsJournalId);
        run.LinkRetainedEarnings(null);

        Assert.Null(run.RetainedEarningsJournalId);
    }

    [Fact]
    public void MarkReversed_ChangesTheStatus()
    {
        var run = new FinancialClosingRun(Guid.NewGuid(), closingJournalId: null, 0m, Guid.NewGuid(), Instant);

        run.MarkReversed();

        Assert.Equal(FinancialClosingRun.ReversedStatus, run.Status);
    }

    [Fact]
    public void AssignTenantAndCompany_StoreThem()
    {
        var run = new FinancialClosingRun(Guid.NewGuid(), closingJournalId: null, 0m, Guid.NewGuid(), Instant);
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        run.AssignTenant(tenant);
        run.AssignCompany(company);

        Assert.Equal((tenant, company), (run.TenantId, run.CompanyId));
    }
}
