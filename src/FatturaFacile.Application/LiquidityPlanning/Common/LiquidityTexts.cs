// <copyright file="LiquidityTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Common;

/// <summary>
/// The texts the API itself produces (alerts, notification mails, report and export labels) in one locale (Laravel "LiquidityTexts").
/// They are not language files: they come from the seeded dictionary of the "lpApi" group, the same one the web client reads, so a
/// text is written once in every locale. A key the dictionary lacks is written as the key.
/// </summary>
/// <param name="bundle">The translations of the "lpApi" group, keyed "lpApi.name".</param>
public sealed class LiquidityTexts(IReadOnlyDictionary<string, string> bundle)
{
    /// <summary>Gets the text of a key with its ":name" placeholders replaced.</summary>
    /// <param name="key">The key.</param>
    /// <param name="values">The placeholder values, if any.</param>
    /// <returns>The text.</returns>
    public string Get(string key, IReadOnlyDictionary<string, string>? values = null)
    {
        ArgumentNullException.ThrowIfNull(key);
        var text = bundle.TryGetValue(key, out var found) ? found : key;
        if (values is null)
        {
            return text;
        }

        foreach (var (name, value) in values.OrderByDescending(pair => pair.Key.Length))
        {
            text = text.Replace(":" + name, value, StringComparison.Ordinal);
        }

        return text;
    }
}
