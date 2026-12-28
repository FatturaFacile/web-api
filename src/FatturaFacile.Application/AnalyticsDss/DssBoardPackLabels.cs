// <copyright file="DssBoardPackLabels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The translated labels of a board pack; a missing key is shown as its name.</summary>
public sealed class DssBoardPackLabels
{
    private const string Prefix = "analyticsDss.boardPack.";

    private readonly IReadOnlyDictionary<string, string> _labels;

    private DssBoardPackLabels(IReadOnlyDictionary<string, string> labels)
    {
        _labels = labels;
    }

    /// <summary>Gets the label of a key.</summary>
    /// <param name="key">The key without prefix.</param>
    public string this[string key] => _labels.GetValueOrDefault(key, key);

    /// <summary>Loads the labels of a locale.</summary>
    /// <param name="translator">The translator.</param>
    /// <param name="locale">The locale.</param>
    /// <param name="keys">The keys without prefix.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The labels.</returns>
    internal static async Task<DssBoardPackLabels> LoadAsync(ITranslator translator, LocaleCode locale, IEnumerable<string> keys, CancellationToken cancellationToken)
    {
        var labels = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var key in keys.Distinct(StringComparer.Ordinal))
        {
            if (await translator.TranslateAsync(Prefix + key, locale, parameters: null, cancellationToken).ConfigureAwait(false) is { } label)
            {
                labels[key] = label;
            }
        }

        return new DssBoardPackLabels(labels);
    }
}
