// <copyright file="FiscalYearBackfillSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Gives every company that has no fiscal year (of its own or of its whole tenant) one open calendar year with twelve periods, so
/// that companies created before the period calendar can post. It is a seeder rather than migration SQL so that it behaves the same
/// on SQLite and PostgreSQL, and running it again changes nothing.
/// </summary>
/// <param name="context">The database context.</param>
/// <param name="clock">The clock.</param>
public sealed class FiscalYearBackfillSeeder(ApplicationDbContext context, IDateTimeProvider clock) : IDataSeeder
{
    /// <inheritdoc/>
    public int Order => 110;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var companies = await context.Set<Company>()
            .IgnoreQueryFilters()
            .Where(c => c.DeletedAt == null && c.TenantId != null)
            .Select(c => new { c.Id, c.TenantId })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var years = await context.Set<FiscalYear>()
            .IgnoreQueryFilters()
            .Where(y => y.DeletedAt == null)
            .Select(y => new { y.TenantId, y.CompanyId })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var covered = years.Where(y => y.CompanyId != null).Select(y => y.CompanyId!.Value).ToHashSet();
        var tenantWide = years.Where(y => y.CompanyId == null).Select(y => y.TenantId).ToHashSet();

        var plan = FiscalCalendarGenerator.Generate(new FiscalCalendar(), clock.UtcNow.Year);
        var code = string.Create(CultureInfo.InvariantCulture, $"FY{plan.FiscalYear}");
        foreach (var company in companies.Where(c => !covered.Contains(c.Id) && !tenantWide.Contains(c.TenantId)))
        {
            var year = new FiscalYear(code, plan.StartDate, plan.EndDate);
            year.AssignTenant(company.TenantId);
            year.AssignCompany(company.Id);
            _ = context.Set<FiscalYear>().Add(year);
            foreach (var span in plan.Periods)
            {
                var period = new FiscalPeriod(year.Id, span.Number, span.Name, span.StartDate, span.EndDate);
                period.AssignTenant(company.TenantId);
                period.AssignCompany(company.Id);
                _ = context.Set<FiscalPeriod>().Add(period);
            }
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
