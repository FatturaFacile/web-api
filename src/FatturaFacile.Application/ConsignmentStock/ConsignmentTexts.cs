// <copyright file="ConsignmentTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The seeded "CONSIGNMENT." texts printed on documents, warehouses and notifications.
/// </summary>
/// <param name="translator">The translator.</param>
public sealed class ConsignmentTexts(ITranslator translator)
{
    /// <summary>A text in the request language.</summary>
    /// <param name="key">The key below "CONSIGNMENT.".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="values">The placeholder values.</param>
    /// <returns>The text, or the key when it is not seeded.</returns>
    public Task<string> TextAsync(string key, CancellationToken cancellationToken, params (string Name, object? Value)[] values)
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(values);
        return TranslateAsync(key, cancellationToken, values);
    }

    private async Task<string> TranslateAsync(string key, CancellationToken cancellationToken, params (string Name, object? Value)[] values)
    {
        var qualified = "CONSIGNMENT." + key;
        var parameters = values.ToDictionary(v => v.Name, v => v.Value, StringComparer.Ordinal);
        return await translator.TranslateAsync(qualified, locale: null, parameters, cancellationToken).ConfigureAwait(false) ?? qualified;
    }
}
