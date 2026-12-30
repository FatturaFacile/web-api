// <copyright file="EfUnitOfWorkConcurrencyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class EfUnitOfWorkConcurrencyTests
{
    private static readonly DateOnly Start = new(2026, 1, 1);

    [Fact]
    public async Task SaveChanges_TwoStepsOnTheSameAgreement_OnlyTheFirstIsSaved()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenant = Guid.Empty;
        var id = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenant = (await TestData.AddTenantAsync(ctx)).Id;
            var agreement = new RebateAgreement("C-1", "Concurrent", new RebateAgreementTerms { ContactId = Guid.CreateVersion7(), StartsOn = Start, EndsOn = Start.AddDays(30) });
            agreement.AssignTenant(tenant);
            _ = ctx.Set<RebateAgreement>().Add(agreement);
            _ = await ctx.SaveChangesAsync();
            id = agreement.Id;
        });

        var (code, tracked, lockVersion) = await db.InTenantAsync(tenant, async (ctx, sp) =>
        {
            var mine = (await sp.GetRequiredService<IRepository<RebateAgreement>>().GetByIdAsync(id))!;
            _ = await db.InTenantAsync(tenant, async (theirContext, _) =>
            {
                var theirs = await theirContext.Set<RebateAgreement>().SingleAsync(a => a.Id == id);
                theirs.TakeLock();
                return await theirContext.SaveChangesAsync();
            });
            mine.TakeLock();

            var error = await Assert.ThrowsAsync<ConflictException>(() => sp.GetRequiredService<IUnitOfWork>().SaveChangesAsync());

            return (error.Code, ctx.ChangeTracker.Entries().Count(), mine.LockVersion);
        });

        Assert.Equal("concurrent_update", code);
        Assert.Equal(0, tracked);
        Assert.Equal(1, lockVersion);
    }

    [Fact]
    public async Task SaveChanges_TwoStepsOnTheSameProposal_OnlyTheFirstIsSaved()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenant = Guid.Empty;
        var id = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenant = (await TestData.AddTenantAsync(ctx)).Id;
            var agreement = new RebateAgreement("C-2", "Proposed", new RebateAgreementTerms { ContactId = Guid.CreateVersion7(), StartsOn = Start, EndsOn = Start.AddDays(30) });
            agreement.AssignTenant(tenant);
            _ = ctx.Set<RebateAgreement>().Add(agreement);
            var proposal = RebateSettlement.Propose(agreement.Id, new RebateProposalTerms(10m, null, 0m, "EUR", RebateExecutionModes.CreditNoteRequest, PassiveInvoiceId: null, Start), notes: null);
            proposal.AssignTenant(tenant);
            _ = ctx.Set<RebateSettlement>().Add(proposal);
            _ = await ctx.SaveChangesAsync();
            id = proposal.Id;
        });

        var (code, stored, _) = await db.InTenantAsync(tenant, async (ctx, sp) =>
        {
            var mine = (await sp.GetRequiredService<IRepository<RebateSettlement>>().GetByIdAsync(id))!;
            _ = await db.InTenantAsync(tenant, async (theirContext, _) =>
            {
                var theirs = await theirContext.Set<RebateSettlement>().SingleAsync(s => s.Id == id);
                theirs.Submit(DateTime.UtcNow);
                return await theirContext.SaveChangesAsync();
            });
            mine.Cancel(DateTime.UtcNow);

            var error = await Assert.ThrowsAsync<ConflictException>(() => sp.GetRequiredService<IUnitOfWork>().SaveChangesAsync());
            var reloaded = (await sp.GetRequiredService<IRepository<RebateSettlement>>().GetByIdAsync(id))!;

            return (error.Code, reloaded.Status, ctx.ChangeTracker.Entries().Count());
        });

        Assert.Equal("concurrent_update", code);
        Assert.Equal(RebateSettlementStatuses.PendingApproval, stored);
    }
}
