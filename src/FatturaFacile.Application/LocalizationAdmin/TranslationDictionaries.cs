// <copyright file="TranslationDictionaries.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Flat dictionaries built from <see cref="ITranslationDictionaryReader"/>.</summary>
/// <param name="reader">The reader.</param>
public sealed class TranslationDictionaries(ITranslationDictionaryReader reader)
{
    /// <summary>Gets the effective texts of a locale for the active company.</summary>
    /// <param name="locale">The locale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The texts by key.</returns>
    public async Task<IReadOnlyDictionary<string, string>> EffectiveAsync(LocaleCode locale, CancellationToken cancellationToken)
    {
        var rows = await reader.ReadAsync(locale, cancellationToken).ConfigureAwait(false);
        return rows.Where(r => r.Value.Length > 0).ToDictionary(r => r.Key, r => r.Value, StringComparer.Ordinal);
    }

    /// <summary>Gets the system texts of a locale.</summary>
    /// <param name="locale">The locale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The texts by key.</returns>
    public Task<IReadOnlyDictionary<string, string>> SystemAsync(LocaleCode locale, CancellationToken cancellationToken) =>
        reader.ReadSystemAsync(locale, cancellationToken);

    /// <summary>Gets the keys whose system row is locked.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The keys.</returns>
    public async Task<IReadOnlySet<string>> LockedKeysAsync(CancellationToken cancellationToken)
    {
        var rows = await reader.ReadAsync(LocaleCode.English, cancellationToken).ConfigureAwait(false);
        return rows.Where(r => r.IsLocked).Select(r => r.Key).ToHashSet(StringComparer.Ordinal);
    }
}
