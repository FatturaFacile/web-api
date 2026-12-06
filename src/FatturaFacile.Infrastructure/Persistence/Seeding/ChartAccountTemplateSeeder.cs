// <copyright file="ChartAccountTemplateSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds the standard charts of accounts (Laravel "ChartOfAccountTemplateSeeder"): the Swiss SME chart, the Italian chart, the
/// French PCG, the Spanish PGC and the German SKR03 and SKR04, as global rows of "gl_coa_templates". A row that exists is
/// refreshed, so a new release of the seed file reaches every database.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class ChartAccountTemplateSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <inheritdoc/>
    public int Order => 40;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<ChartAccountTemplate>()
            .IgnoreQueryFilters()
            .Where(t => t.TenantId == null && t.DeletedAt == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (var (key, seed) in SeedData.ReadChartTemplates())
        {
            var template = existing.Find(t => string.Equals(t.Key, key, StringComparison.Ordinal));
            if (template is null)
            {
                template = new ChartAccountTemplate(key);
                _ = context.Set<ChartAccountTemplate>().Add(template);
            }

            template.Refresh(
                seed.Standard,
                seed.Country,
                seed.Currency,
                seed.Texts.GetRawText(),
                seed.Nodes.GetRawText(),
                seed.DefaultMappings.ValueKind == JsonValueKind.Array ? seed.DefaultMappings.GetRawText() : null,
                isActive: true);
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
