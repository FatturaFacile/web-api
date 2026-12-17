// <copyright file="LedgerBudgetTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class LedgerBudgetTests
{
    [Fact]
    public void New_IsAnUnapprovedDraft()
    {
        var year = Guid.NewGuid();

        var budget = new LedgerBudget(year, "Plan", 1);

        Assert.Equal((year, "Plan", 1, BudgetStatuses.Draft), (budget.FiscalYearId, budget.Name, budget.Version, budget.Status));
        Assert.False(budget.IsApproved);
        Assert.Null(budget.ApprovedAt);
        Assert.Null(budget.ApprovedBy);
        Assert.Null(budget.Notes);
    }

    [Fact]
    public void New_RejectsAVersionBelowOne() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new LedgerBudget(Guid.NewGuid(), "Plan", 0));

    [Fact]
    public void New_RequiresANameWithinTheLimit()
    {
        Assert.ThrowsAny<ArgumentException>(() => new LedgerBudget(Guid.NewGuid(), " ", 1));
        Assert.ThrowsAny<ArgumentException>(() => new LedgerBudget(Guid.NewGuid(), new string('x', LedgerBudget.NameMaxLength + 1), 1));
    }

    [Fact]
    public void Annotate_SetsAndClearsTheNotes()
    {
        var budget = new LedgerBudget(Guid.NewGuid(), "Plan", 1);

        budget.Annotate("Hello");
        Assert.Equal("Hello", budget.Notes);
        budget.Annotate(null);
        Assert.Null(budget.Notes);
        Assert.ThrowsAny<ArgumentException>(() => budget.Annotate(new string('x', LedgerBudget.NotesMaxLength + 1)));
    }

    [Fact]
    public void Approve_LocksTheBudgetOnce()
    {
        var budget = new LedgerBudget(Guid.NewGuid(), "Plan", 1);
        var first = Guid.NewGuid();
        var at = new DateTime(2026, 5, 1, 10, 0, 0, DateTimeKind.Utc);

        budget.Approve(at, first);
        budget.Approve(at.AddDays(1), Guid.NewGuid());

        Assert.True(budget.IsApproved);
        Assert.Equal((BudgetStatuses.Approved, first, at), (budget.Status, budget.ApprovedBy, budget.ApprovedAt));
    }

    [Fact]
    public void Assign_SetsTheTenantAndTheCompany()
    {
        var budget = new LedgerBudget(Guid.NewGuid(), "Plan", 1);
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        budget.AssignTenant(tenant);
        budget.AssignCompany(company);

        Assert.Equal((tenant, company), (budget.TenantId, budget.CompanyId));
    }
}
