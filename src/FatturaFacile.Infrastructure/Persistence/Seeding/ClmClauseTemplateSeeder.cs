// <copyright file="ClmClauseTemplateSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Clm;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds the global contract clause templates in four languages (Laravel "ClmClauseTemplateSeeder"). Only codes that never
/// existed as global templates are added; the templates of the companies are not touched.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class ClmClauseTemplateSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <summary>The embedded resource of the templates.</summary>
    public const string Resource = "FatturaFacile.Infrastructure.Seeding.clm-clause-templates.json";

    /// <inheritdoc/>
    public int Order => 92;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var codes = await context.Set<ClmClauseTemplate>()
            .IgnoreQueryFilters()
            .Where(t => t.TenantId == null)
            .Select(t => t.Code)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var existing = codes.ToHashSet(StringComparer.Ordinal);

        foreach (var seed in SeedData.Read<List<ClmClauseTemplateSeed>>(Resource).Where(s => !existing.Contains(s.Code)))
        {
            _ = context.Set<ClmClauseTemplate>().Add(new ClmClauseTemplate(new ClmClauseTemplateValues(
                seed.Code,
                seed.Category,
                seed.Title,
                ClmJson.SerializeMap(seed.TitleTranslations),
                seed.Body,
                ClmJson.SerializeMap(seed.BodyTranslations),
                seed.IsOnerousArt1341,
                seed.GoverningLaw,
                IsActive: true,
                seed.SortOrder)));
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
