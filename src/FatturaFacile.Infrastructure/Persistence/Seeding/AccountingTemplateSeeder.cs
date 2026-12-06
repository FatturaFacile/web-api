// <copyright file="AccountingTemplateSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds the global system accounting templates (Laravel "AccountingTemplateSeeder") as rows without a tenant. A template that
/// exists is refreshed, so a new release of the definitions reaches every database; the templates of the tenants are not touched.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class AccountingTemplateSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <inheritdoc/>
    public int Order => 45;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<AccountingTemplate>()
            .IgnoreQueryFilters()
            .Where(t => t.TenantId == null && t.DeletedAt == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (var values in SystemAccountingTemplates.All)
        {
            var template = existing.Find(t => string.Equals(t.Code, values.Code, StringComparison.Ordinal));
            if (template is null)
            {
                template = new AccountingTemplate(values.Code);
                _ = context.Set<AccountingTemplate>().Add(template);
            }

            template.Apply(values);
            template.MarkSystem();
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
