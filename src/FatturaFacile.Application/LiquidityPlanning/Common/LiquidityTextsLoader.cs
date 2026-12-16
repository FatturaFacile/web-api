// <copyright file="LiquidityTextsLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.LiquidityPlanning.Common;

/// <summary>Loads the texts of the liquidity planning API in a locale.</summary>
/// <param name="translator">The translator.</param>
public sealed class LiquidityTextsLoader(ITranslator translator)
{
    /// <summary>The group of the texts in the dictionary.</summary>
    public const string Group = "lpApi";

    /// <summary>Resolves the locale of a request: the supported locale of the language asked for, else the one of the current culture.</summary>
    /// <param name="requested">The language asked for ("it", "de", "fr", "en" or a full code), if any.</param>
    /// <returns>The locale.</returns>
    public static LocaleCode Resolve(string? requested) =>
        LocaleCode.ResolveBestMatch(requested) ?? LocaleCode.ResolveBestMatch(CultureInfo.CurrentUICulture.Name) ?? LocaleCode.Default;

    /// <summary>Loads the texts.</summary>
    /// <param name="locale">The locale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The texts.</returns>
    public Task<LiquidityTexts> LoadAsync(LocaleCode locale, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(locale);
        return LoadCoreAsync(locale, cancellationToken);
    }

    private async Task<LiquidityTexts> LoadCoreAsync(LocaleCode locale, CancellationToken cancellationToken)
    {
        var bundle = await translator.GetBundleAsync(locale, Group, cancellationToken).ConfigureAwait(false);
        return new LiquidityTexts(bundle);
    }
}
