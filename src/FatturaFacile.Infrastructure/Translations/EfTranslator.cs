// <copyright file="EfTranslator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Translations;

/// <summary>
/// <see cref="ITranslator"/> over the "translations" table. The tenant query filter adds the overrides of the active
/// tenant to the global entries; tenant entries win over global ones and the requested locale wins over its fallbacks. The built-in
/// <see cref="FrontendTranslationCatalog"/> (Angular dictionaries) completes every bundle below the rows of the table.
/// Bundles are cached for the lifetime of the instance (one request).
/// </summary>
/// <param name="context">The context.</param>
public sealed class EfTranslator(ApplicationDbContext context) : ITranslator
{
    private readonly Dictionary<string, IReadOnlyDictionary<string, string>> _cache = [with(StringComparer.Ordinal)];

    /// <summary>
    /// Gets the fallback chain of a locale: the locale, the other supported locales of the same language, then "en".
    /// </summary>
    /// <param name="locale">The requested locale.</param>
    /// <returns>The locales in priority order.</returns>
    public static IReadOnlyList<LocaleCode> FallbackChain(LocaleCode locale)
    {
        ArgumentNullException.ThrowIfNull(locale);
        List<LocaleCode> chain =
        [
            locale,
            ..LocaleCode.Supported.Where(l => !Equals(l, locale) && string.Equals(
                l.Language,
                locale.Language,
                StringComparison.Ordinal)),
        ];

        if (!chain.Contains(LocaleCode.English))
        {
            chain.Add(LocaleCode.English);
        }

        return chain.AsReadOnly();
    }

    /// <summary>
    /// Replaces the ":name" and "{name}" placeholders of a text (longest names first, so ":code" does not break ":codes").
    /// A "{{name}}" placeholder belongs to the caller or to the client and is left as it is.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="parameters">The placeholder values.</param>
    /// <returns>The text with the values.</returns>
    public static string ReplacePlaceholders(string text, IReadOnlyDictionary<string, object?>? parameters)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (parameters is null || parameters.Count == 0)
        {
            return text;
        }

        var result = text;
        foreach (var (name, value) in parameters.OrderByDescending(p => p.Key.Length))
        {
            var replacement = GridValueText.Format(value) ?? string.Empty;
            if (!result.Contains("{{" + name + "}}", StringComparison.Ordinal))
            {
                result = result.Replace("{" + name + "}", replacement, StringComparison.Ordinal);
            }

            result = result.Replace(":" + name, replacement, StringComparison.Ordinal);
        }

        return result;
    }

    /// <inheritdoc/>
    public Task<string?> TranslateAsync(
        string qualifiedKey,
        LocaleCode? locale = null,
        IReadOnlyDictionary<string, object?>? parameters = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(qualifiedKey);
        return TranslateCoreAsync(qualifiedKey, locale, parameters, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, string>> GetBundleAsync(LocaleCode locale, string? group = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(locale);
        return GetBundleCoreAsync(locale, group, cancellationToken);
    }

    private async Task<string?> TranslateCoreAsync(
        string qualifiedKey,
        LocaleCode? locale,
        IReadOnlyDictionary<string, object?>? parameters,
        CancellationToken cancellationToken)
    {
        var separator = qualifiedKey.IndexOf('.', StringComparison.Ordinal);
        var group = separator > 0 ? qualifiedKey[..separator] : null;
        var effective = locale ?? LocaleCode.ResolveBestMatch(CultureInfo.CurrentUICulture.Name) ?? LocaleCode.Default;

        var bundle = await GetBundleAsync(effective, group, cancellationToken).ConfigureAwait(false);
        return bundle.TryGetValue(qualifiedKey, out var text) ? ReplacePlaceholders(text, parameters) : null;
    }

    private async Task<IReadOnlyDictionary<string, string>> GetBundleCoreAsync(LocaleCode locale, string? group, CancellationToken cancellationToken)
    {
        var cacheKey = locale.Value + "|" + (group ?? "*");
        if (_cache.TryGetValue(cacheKey, out var cached))
        {
            return cached;
        }

        var chain = FallbackChain(locale);
        var codes = chain.Select(l => l.Value).ToList();
        var query = context.Translations.AsNoTracking().Where(t => codes.Contains(t.Locale));
        if (group is not null)
        {
            query = query.Where(t => t.Group == group);
        }

        var rows = await query
            .Select(t => new { t.Locale, t.Group, t.Key, t.Value, IsGlobal = t.TenantId == null })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        // Per locale of the chain: the tenant overrides, the global rows, then the built-in frontend dictionary as the lowest layer.
        var bundle = new Dictionary<string, string>(StringComparer.Ordinal);
        var rowsByLocale = rows.ToLookup(r => r.Locale, StringComparer.Ordinal);
        foreach (var chained in chain)
        {
            foreach (var row in rowsByLocale[chained.Value].OrderBy(r => r.IsGlobal))
            {
                _ = bundle.TryAdd(row.Group + "." + row.Key, row.Value);
            }

            foreach (var (key, value) in FrontendTranslationCatalog.Entries(chained, group))
            {
                _ = bundle.TryAdd(key, value);
            }
        }

        var result = bundle.AsReadOnly();
        _cache[cacheKey] = result;
        return result;
    }
}
