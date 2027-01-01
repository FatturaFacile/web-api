// <copyright file="RtiTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The seeded "RTI." texts of documents, statements and notifications.</summary>
/// <param name="translator">The translator.</param>
public sealed class RtiTexts(ITranslator translator)
{
    /// <summary>The text of a key below "RTI.", or the key when it is not seeded.</summary>
    /// <param name="key">Key of the text.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="values">Values to apply.</param>
    /// <returns>A task with the text in the current language.</returns>
    public async Task<string> TextAsync(string key, CancellationToken cancellationToken, params (string Name, object? Value)[] values)
    {
        var qualified = "RTI." + key;
        var parameters = (values ?? []).ToDictionary(v => v.Name, v => v.Value, StringComparer.Ordinal);
        return await translator.TranslateAsync(qualified, locale: null, parameters, cancellationToken).ConfigureAwait(false) ?? qualified;
    }

    /// <summary>The texts of the portal in a locale.</summary>
    /// <param name="locale">Language of the texts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the portal texts by key.</returns>
    public async Task<IReadOnlyDictionary<string, string>> PortalAsync(string? locale, CancellationToken cancellationToken)
    {
        var code = LocaleCode.TryParse(locale, out var parsed) && parsed is not null ? parsed : LocaleCode.Default;
        var bundle = await translator.GetBundleAsync(code, "RTI", cancellationToken).ConfigureAwait(false);
        return bundle.Where(t => t.Key.StartsWith("RTI.PORTAL.", StringComparison.Ordinal)).ToDictionary(t => t.Key, t => t.Value, StringComparer.Ordinal);
    }
}
