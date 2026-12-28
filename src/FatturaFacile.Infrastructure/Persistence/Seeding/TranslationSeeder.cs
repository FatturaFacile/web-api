// <copyright file="TranslationSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds the global core translations in the five supported locales ("it-CH", "de-CH", "fr-CH", "en", "it-IT").
/// Missing keys are added, and a corrected seed text replaces the stored one. Entries that are locked or were edited by a
/// user are left untouched, so changes made by administrators survive.
/// </summary>
/// <param name="context">The context.</param>
public sealed class TranslationSeeder(ApplicationDbContext context) : IDataSeeder
{
    private const int UpdateBatchSize = 500;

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
            .Select(t => new { t.Id, t.Locale, t.Group, t.Key, t.Value, Kept = t.IsLocked || t.UpdatedBy != null })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var known = existing
            .GroupBy(t => $"{t.Locale}|{t.Group}|{t.Key}", StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        var added = new HashSet<string>(StringComparer.Ordinal);
        var changed = new Dictionary<Guid, string>();

        foreach (var (localeCode, entries) in seed)
        {
            var locale = LocaleCode.Parse(localeCode);
            foreach (var (qualifiedKey, value) in entries)
            {
                var (group, key) = Split(qualifiedKey);
                var identity = $"{locale.Value}|{group}|{key}";
                if (known.TryGetValue(identity, out var row))
                {
                    if (!row.Kept && !string.Equals(row.Value, value, StringComparison.Ordinal))
                    {
                        changed[row.Id] = value;
                    }
                }
                else if (added.Add(identity))
                {
                    _ = context.Translations.Add(new TranslationEntry(locale, group, key, value));
                }
            }
        }

        foreach (var batch in changed.Keys.Chunk(UpdateBatchSize))
        {
            var rows = await context.Translations
                .IgnoreQueryFilters()
                .Where(t => batch.Contains(t.Id))
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);
            foreach (var row in rows)
            {
                row.ChangeValue(changed[row.Id]);
            }
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
