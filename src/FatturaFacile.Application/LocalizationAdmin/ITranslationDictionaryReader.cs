// <copyright file="ITranslationDictionaryReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Reads the whole dictionary of the active company: its overrides, the system rows and the built-in texts.</summary>
public interface ITranslationDictionaryReader
{
    /// <summary>Reads every key of the dictionary as seen in a locale, ordered by key.</summary>
    /// <param name="locale">The locale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows.</returns>
    public Task<IReadOnlyList<TranslationRowDto>> ReadAsync(LocaleCode locale, CancellationToken cancellationToken);

    /// <summary>Reads the system dictionary of a locale: the texts without any company override.</summary>
    /// <param name="locale">The locale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The texts by "group.key".</returns>
    public Task<IReadOnlyDictionary<string, string>> ReadSystemAsync(LocaleCode locale, CancellationToken cancellationToken);
}
