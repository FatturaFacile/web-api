// <copyright file="AccountingPeriodPersistenceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Infrastructure;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>
/// The stored side of the period calendar: the lock wins over a concurrent posting, and the seeders are complete and idempotent.
/// </summary>
public sealed class AccountingPeriodPersistenceTests
{
    private static readonly string[] Locales = ["it-CH", "de-CH", "fr-CH", "en", "it-IT"];

    private static readonly string[] Keys =
    [
        "period.locked",
        "period.reopen.reasonRequired",
        "period.reopen.reasonLength",
        "period.reopen.nextYearPosted",
        "period.yearEnd.reversalBlocked",
        "period.close.subledgerOpen",
        "period.close.revaluationRequired",
        "period.transition.invalid",
        "period.year.overlap",
        "period.overlap",
        "period.calendar.notFound",
        "period.calendar.template.calendar_year",
        "period.calendar.template.four_four_five",
        "period.subledger.unknown",
        "period.close.checklist.no_drafts",
        "period.close.checklist.no_pending_approvals",
        "period.close.checklist.recurring_journals_posted",
        "period.close.checklist.automatic_reversals_posted",
        "period.close.checklist.entries_balanced",
        "period.close.checklist.subledgers_reconciled",
        "period.close.checklist.close_tasks",
        "period.close.checklist.subledger_ar",
        "period.close.checklist.subledger_ap",
        "period.close.checklist.subledger_inventory",
        "period.close.checklist.subledger_fixed_assets",
        "period.close.checklist.fx_revaluation",
        "general_ledger.messages.period_soft_closed",
        "general_ledger.messages.period_locked",
        "general_ledger.messages.fiscal_year_opened",
        "general_ledger.messages.fiscal_calendar_created",
    ];

    [Fact]
    public void EveryMessageKey_IsTranslatedInTheFiveLocales()
    {
        var translations = SeedData.ReadCoreTranslations();

        var missing = Locales
            .SelectMany(locale => Keys
                .Where(key => !translations[locale].TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value))
                .Select(key => locale + ":" + key))
            .ToList();

        Assert.Empty(missing);
    }

    [Fact]
    public async Task Seeders_AddTheTemplatesAndOneOpenYearPerCompanyOnce()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenant, company) = await AddCompanyAsync(db);

        await db.Services.InitializeDatabaseAsync();
        await db.Services.InitializeDatabaseAsync();

        await db.InGlobalScopeAsync(async ctx =>
        {
            var years = await ctx.Set<FiscalYear>().IgnoreQueryFilters().Where(y => y.CompanyId == company).ToListAsync();
            var year = Assert.Single(years);
            Assert.Equal((tenant, FiscalYearStatuses.Open), (year.TenantId, year.Status));
            var periods = await ctx.Set<FiscalPeriod>().IgnoreQueryFilters().Where(p => p.FiscalYearId == year.Id).ToListAsync();
            Assert.Equal(12, periods.Count);
            Assert.All(periods, p => Assert.Equal((company, FiscalPeriodStatuses.Open), (p.CompanyId, p.Status)));
            var templates = await ctx.Set<FiscalCalendar>().IgnoreQueryFilters().Where(c => c.TenantId == null).Select(c => c.Code).ToListAsync();
            Assert.Equal([FiscalCalendarTypes.CalendarYear, FiscalCalendarTypes.FourFourFive], templates.Order(StringComparer.Ordinal));
        });
    }

    [Fact]
    public async Task ALockCommittedBeforeThePosting_MakesThePostingLose()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (tenant, _) = await AddCompanyAsync(db);
        var id = await db.InTenantAsync(tenant, async (ctx, _) =>
        {
            var year = new FiscalYear("FY2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
            var period = new FiscalPeriod(year.Id, 1, "January", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));
            ctx.AddRange(year, period);
            Assert.NotEqual(0, await ctx.SaveChangesAsync());
            return period.Id;
        });

        _ = await db.InTenantAsync(tenant, async (posting, services) =>
        {
            var read = await posting.Set<FiscalPeriod>().SingleAsync(p => p.Id == id);
            _ = await db.InTenantAsync(tenant, async (locking, _) =>
            {
                var period = await locking.Set<FiscalPeriod>().SingleAsync(p => p.Id == id);
                period.Close();
                return await locking.SaveChangesAsync();
            });
            read.RecordPosting();

            _ = await Assert.ThrowsAsync<PeriodLockedException>(() => services.GetRequiredService<IUnitOfWork>().SaveChangesAsync());
            return true;
        });
    }

    private static async Task<(Guid Tenant, Guid Company)> AddCompanyAsync(SqliteTestDatabase db)
    {
        var ids = (Tenant: Guid.Empty, Company: Guid.Empty);
        await db.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx);
            var company = await TestData.AddCompanyAsync(ctx, tenant.Id, "PERIOD");
            ids = (tenant.Id, company.Id);
        });
        return ids;
    }
}
