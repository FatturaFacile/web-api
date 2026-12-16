// <copyright file="DunningTemplateSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>Seeds the global (read-only) notice texts of the dunning module; a company overrides them with texts of its own.</summary>
/// <param name="context">The database context.</param>
public sealed class DunningTemplateSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <inheritdoc/>
    public int Order => 79;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<DunningTemplate>()
            .IgnoreQueryFilters()
            .Where(t => t.TenantId == null && t.DeletedAt == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        foreach (var text in DunningTemplateTexts.All)
        {
            var row = existing.Find(t => string.Equals(t.Code, text.Code, StringComparison.Ordinal)
                && string.Equals(t.Locale, text.Locale, StringComparison.Ordinal)
                && string.Equals(t.Jurisdiction, text.Jurisdiction, StringComparison.Ordinal));
            if (row is null)
            {
                row = new DunningTemplate { Code = text.Code, Locale = text.Locale, Jurisdiction = text.Jurisdiction };
                _ = context.Set<DunningTemplate>().Add(row);
            }

            row.Subject = text.Subject;
            row.Body = text.Body;
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
