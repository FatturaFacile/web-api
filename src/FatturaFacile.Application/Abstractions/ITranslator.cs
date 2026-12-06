// <copyright file="ITranslator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.Abstractions;

/// <summary>
/// Backend-driven translations: resolves keys against the "translations" table with the fallback chain
/// requested locale, then the other locales of the same language, then "en".
/// </summary>
public interface ITranslator
{
    /// <summary>
    /// Translates a key, substituting ":name" placeholders with the parameters.
    /// </summary>
    /// <param name="qualifiedKey">The key, "group.key".</param>
    /// <param name="locale">The locale, or <see langword="null"/> for the locale of the current UI culture.</param>
    /// <param name="parameters">The placeholder values, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The translated text, or <see langword="null"/> when no locale of the chain has the key.</returns>
    public Task<string?> TranslateAsync(
        string qualifiedKey,
        LocaleCode? locale = null,
        IReadOnlyDictionary<string, object?>? parameters = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets every translation of a locale, optionally limited to one group, merged along the fallback chain.
    /// </summary>
    /// <param name="locale">The locale.</param>
    /// <param name="group">The group, or <see langword="null"/> for every group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The translations keyed by "group.key".</returns>
    public Task<IReadOnlyDictionary<string, string>> GetBundleAsync(
        LocaleCode locale,
        string? group = null,
        CancellationToken cancellationToken = default);
}
