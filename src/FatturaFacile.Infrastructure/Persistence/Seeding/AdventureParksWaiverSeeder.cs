// <copyright file="AdventureParksWaiverSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds the standard (global) legal text of the liability waiver in it, en, de and fr for the default version. Running it again
/// restores the text by its version and language and leaves the texts a company published untouched.
/// </summary>
/// <param name="context">The context.</param>
public sealed class AdventureParksWaiverSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <inheritdoc/>
    public int Order => 76;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<WaiverTemplate>()
            .IgnoreQueryFilters()
            .Where(t => t.TenantId == null && t.DeletedAt == null && t.VersionId == AdventureParksDefaults.WaiverVersionId)
            .ToDictionaryAsync(t => t.Locale, StringComparer.Ordinal, cancellationToken)
            .ConfigureAwait(false);

        foreach (var (locale, title, paragraphs, rules) in AdventureParksWaiverTexts.All)
        {
            if (!existing.TryGetValue(locale, out var template))
            {
                template = new WaiverTemplate(AdventureParksDefaults.WaiverVersionId, locale);
                _ = context.Set<WaiverTemplate>().Add(template);
            }

            template.Title = title;
            template.Paragraphs = paragraphs;
            template.Rules = rules;
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
