// <copyright file="TranslationSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds the global core translations in the five supported locales ("it-CH", "de-CH", "fr-CH", "en", "it-IT").
/// Missing keys are added; existing entries are left untouched so edits made by administrators survive.
/// </summary>
/// <param name="context">The context.</param>
public sealed class TranslationSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <inheritdoc/>
    public int Order => 30;

    /// <summary>
    /// Splits a qualified key "group.key" at the first dot.
    /// </summary>
    /// <param name="qualifiedKey">The qualified key.</param>
    /// <returns>The group and the key; a key without dot belongs to the default group.</returns>
    public static (string Group, string Key) Split(string qualifiedKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(qualifiedKey);
        var separator = qualifiedKey.IndexOf('.', StringComparison.Ordinal);
        return separator > 0
            ? (qualifiedKey[..separator], qualifiedKey[(separator + 1)..])
            : (TranslationEntry.DefaultGroup, qualifiedKey);
    }

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var seed = SeedData.ReadCoreTranslations();
        var existing = await context.Translations
            .IgnoreQueryFilters()
            .Where(t => t.TenantId == null && t.DeletedAt == null)
            .Select(t => new { t.Locale, t.Group, t.Key })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var known = existing.Select(t => $"{t.Locale}|{t.Group}|{t.Key}").ToHashSet(StringComparer.Ordinal);

        foreach (var (localeCode, entries) in seed)
        {
            var locale = LocaleCode.Parse(localeCode);
            foreach (var (qualifiedKey, value) in entries)
            {
                var (group, key) = Split(qualifiedKey);
                if (known.Add($"{locale.Value}|{group}|{key}"))
                {
                    _ = context.Translations.Add(new TranslationEntry(locale, group, key, value));
                }
            }
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
