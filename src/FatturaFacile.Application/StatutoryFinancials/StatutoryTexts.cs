// <copyright file="StatutoryTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The line labels and wordings of one language of a dossier, from the seeded dictionary (group "sfs").</summary>
public sealed class StatutoryTexts
{
    private readonly IReadOnlyDictionary<string, string> _entries;

    private StatutoryTexts(IReadOnlyDictionary<string, string> entries)
    {
        _entries = entries;
    }

    /// <summary>Reads the texts of a language.</summary>
    /// <param name="translator">The dictionary.</param>
    /// <param name="language">it, en, de or fr.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The texts.</returns>
    public static Task<StatutoryTexts> LoadAsync(ITranslator translator, string language, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(translator);
        return LoadCoreAsync(translator, language, cancellationToken);
    }

    /// <summary>Gets the label of a statement line.</summary>
    /// <param name="code">The line code.</param>
    /// <returns>The label, or the code.</returns>
    public string Line(string code) => Find("sfs.line." + code) ?? code;

    /// <summary>Gets a text.</summary>
    /// <param name="key">The key after "sfs.".</param>
    /// <returns>The text, or <see langword="null"/>.</returns>
    public string? Find(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        var qualified = key.StartsWith("sfs.", StringComparison.Ordinal) ? key : "sfs." + key;
        return _entries.GetValueOrDefault(qualified);
    }

    /// <summary>Renders a wording.</summary>
    /// <param name="key">The template key.</param>
    /// <param name="parameters">The placeholder values.</param>
    /// <returns>The title and body with the placeholders filled.</returns>
    public WordingDto Render(string key, IReadOnlyDictionary<string, string>? parameters = null) =>
        new(Fill(Find($"template.{key}.title") ?? key, parameters), Fill(Find($"template.{key}.body") ?? string.Empty, parameters));

    private static async Task<StatutoryTexts> LoadCoreAsync(ITranslator translator, string language, CancellationToken cancellationToken)
    {
        var locale = LocaleCode.Parse(language switch { "de" => "de-CH", "fr" => "fr-CH", "en" => "en", _ => "it-CH" });
        return new StatutoryTexts(await translator.GetBundleAsync(locale, "sfs", cancellationToken).ConfigureAwait(false));
    }

    private static string Fill(string text, IReadOnlyDictionary<string, string>? parameters) =>
        (parameters ?? new Dictionary<string, string>(StringComparer.Ordinal))
            .Aggregate(text, (current, pair) => current.Replace("{{" + pair.Key + "}}", pair.Value, StringComparison.Ordinal));
}
