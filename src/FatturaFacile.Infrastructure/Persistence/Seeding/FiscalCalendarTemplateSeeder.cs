// <copyright file="FiscalCalendarTemplateSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Adds the shared fiscal calendar templates (calendar year and 4-4-5) that are missing.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class FiscalCalendarTemplateSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <inheritdoc/>
    public int Order => 35;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<FiscalCalendar>()
            .IgnoreQueryFilters()
            .Where(c => c.TenantId == null && c.DeletedAt == null)
            .Select(c => c.Code)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var known = new HashSet<string>(existing, StringComparer.Ordinal);

        foreach (var template in Templates().Where(t => !known.Contains(t.Code)))
        {
            _ = context.Set<FiscalCalendar>().Add(template);
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static IEnumerable<FiscalCalendar> Templates() =>
    [
        new FiscalCalendar { Code = FiscalCalendarTypes.CalendarYear, Name = "Calendar year", CalendarType = FiscalCalendarTypes.CalendarYear },
        new FiscalCalendar { Code = FiscalCalendarTypes.FourFourFive, Name = "4-4-5 weeks", CalendarType = FiscalCalendarTypes.FourFourFive },
    ];
}
