// <copyright file="DockDictionary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>
/// The texts of the public pages and of the driver notifications in the six driver languages: the four platform languages come from the
/// translation seeders, Polish and Romanian from an embedded resource (they are not platform locales).
/// </summary>
/// <param name="translator">The translator.</param>
public sealed class DockDictionary(ITranslator translator)
{
    private const string Resource = "FatturaFacile.Application.DockScheduling.Public.dock-public-pl-ro.json";

    private static readonly Lazy<Dictionary<string, Dictionary<string, string>>> Extra = new(() =>
    {
        using var stream = typeof(DockDictionary).Assembly.GetManifestResourceStream(Resource)!;
        return JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(stream)!;
    });

    /// <summary>Maps a locale to one of the driver languages, English by default.</summary>
    /// <param name="locale">The locale.</param>
    /// <returns>The result.</returns>
    public static string Language(string? locale)
    {
        var language = (locale is { Length: >= 2 } ? locale[..2] : string.Empty).ToUpperInvariant();
        return DockStatuses.Languages.FirstOrDefault(l => string.Equals(l, language, StringComparison.OrdinalIgnoreCase)) ?? "en";
    }

    /// <summary>Returns the dock scheduling texts of a driver language.</summary>
    /// <param name="locale">The locale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IReadOnlyDictionary<string, string>> TextsAsync(string? locale, CancellationToken cancellationToken)
    {
        var language = Language(locale);
        var platform = language switch
        {
            "it" => LocaleCode.ItalianSwitzerland,
            "de" => LocaleCode.GermanSwitzerland,
            "fr" => LocaleCode.FrenchSwitzerland,
            _ => LocaleCode.English,
        };
        var texts = new Dictionary<string, string>(await translator.GetBundleAsync(platform, "DOCK_SCHEDULING", cancellationToken).ConfigureAwait(false), StringComparer.Ordinal);
        if (Extra.Value.TryGetValue(language, out var own))
        {
            foreach (var (key, value) in own)
            {
                texts[key] = value;
            }
        }

        return texts;
    }

    /// <summary>Returns one text of the driver language with its placeholders replaced.</summary>
    /// <param name="locale">The locale.</param>
    /// <param name="key">The key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="replace">The replace.</param>
    /// <returns>The result.</returns>
    public Task<string> TextAsync(string? locale, string key, CancellationToken cancellationToken, params (string Name, string? Value)[] replace)
    {
        ArgumentNullException.ThrowIfNull(key);
        return TextCoreAsync(locale, key, replace, cancellationToken);
    }

    private async Task<string> TextCoreAsync(string? locale, string key, (string Name, string? Value)[]? replace, CancellationToken cancellationToken)
    {
        var texts = await TextsAsync(locale, cancellationToken).ConfigureAwait(false);
        var text = texts.GetValueOrDefault("DOCK_SCHEDULING." + key) ?? key;
        foreach (var (name, value) in replace ?? [])
        {
            text = text.Replace("{" + name + "}", value, StringComparison.Ordinal);
        }

        return text;
    }
}
