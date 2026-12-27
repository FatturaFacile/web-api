// <copyright file="EfTranslationDictionaryReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LocalizationAdmin;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Translations;

/// <summary>
/// <see cref="ITranslationDictionaryReader"/> with the precedence of <see cref="EfTranslator"/>: per locale of the fallback chain
/// the company override, the system row, then the built-in dictionary.
/// </summary>
/// <param name="context">The context.</param>
public sealed class EfTranslationDictionaryReader(ApplicationDbContext context) : ITranslationDictionaryReader
{
    private const string Tenant = "tenant";

    /// <inheritdoc/>
    public Task<IReadOnlyList<TranslationRowDto>> ReadAsync(LocaleCode locale, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(locale);
        return ReadCoreAsync(locale, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, string>> ReadSystemAsync(LocaleCode locale, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(locale);
        return ReadSystemCoreAsync(locale, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, string>> ReadSystemCoreAsync(LocaleCode locale, CancellationToken cancellationToken)
    {
        var chain = EfTranslator.FallbackChain(locale);
        var codes = chain.Select(l => l.Value).ToList();
        var stored = await context.Translations.AsNoTracking()
            .Where(t => t.TenantId == null && codes.Contains(t.Locale))
            .Select(t => new { t.Locale, t.Group, t.Key, t.Value })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var byLocale = stored.ToLookup(r => r.Locale, StringComparer.Ordinal);
        var system = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var chained in chain)
        {
            foreach (var row in byLocale[chained.Value])
            {
                _ = system.TryAdd(row.Group + "." + row.Key, row.Value);
            }

            foreach (var (key, value) in FrontendTranslationCatalog.Entries(chained))
            {
                _ = system.TryAdd(key, value);
            }
        }

        return system;
    }

    private async Task<IReadOnlyList<TranslationRowDto>> ReadCoreAsync(LocaleCode locale, CancellationToken cancellationToken)
    {
        var stored = await context.Translations.AsNoTracking()
            .Select(t => new { t.Locale, t.Group, t.Key, t.Value, t.IsLocked, t.IsDeprecated, IsGlobal = t.TenantId == null })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var byLocale = stored.ToLookup(r => r.Locale, StringComparer.Ordinal);
        var locked = stored.Where(r => r.IsGlobal && r.IsLocked).Select(r => r.Group + "." + r.Key).ToHashSet(StringComparer.Ordinal);
        var deprecated = stored.Where(r => r.IsGlobal && r.IsDeprecated).Select(r => r.Group + "." + r.Key).ToHashSet(StringComparer.Ordinal);

        var effective = new Dictionary<string, (string Value, string Origin, string Language)>(StringComparer.Ordinal);
        foreach (var chained in EfTranslator.FallbackChain(locale))
        {
            foreach (var row in byLocale[chained.Value].OrderBy(r => r.IsGlobal))
            {
                _ = effective.TryAdd(row.Group + "." + row.Key, (row.Value, row.IsGlobal ? "system" : Tenant, chained.Language));
            }

            foreach (var (key, value) in FrontendTranslationCatalog.Entries(chained))
            {
                _ = effective.TryAdd(key, (value, "builtin", chained.Language));
            }
        }

        // Keys that exist only outside the chain are listed as missing.
        foreach (var row in stored)
        {
            _ = effective.TryAdd(row.Group + "." + row.Key, (string.Empty, "system", string.Empty));
        }

        var overridden = byLocale[locale.Value].Where(r => !r.IsGlobal).Select(r => r.Group + "." + r.Key).ToHashSet(StringComparer.Ordinal);
        return
        [
            .. effective.OrderBy(e => e.Key, StringComparer.Ordinal).Select(e =>
            {
                var separator = e.Key.IndexOf('.', StringComparison.Ordinal);
                return new TranslationRowDto(
                    e.Key,
                    separator > 0 ? e.Key[..separator] : string.Empty,
                    e.Value.Value,
                    e.Value.Origin,
                    !string.Equals(e.Value.Language, locale.Language, StringComparison.Ordinal),
                    overridden.Contains(e.Key),
                    locked.Contains(e.Key),
                    deprecated.Contains(e.Key));
            }),
        ];
    }
}
