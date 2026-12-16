// <copyright file="DunningTemplateCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>The codes of the notice texts.</summary>
public static class DunningTemplateCodes
{
    /// <summary>The text of the messa in mora.</summary>
    public const string MessaInMora = "messa_in_mora";

    /// <summary>The captions of the notice documents (a JSON map in the body).</summary>
    public const string Labels = "labels";

    /// <summary>The captions of the enforcement request (a JSON map in the body).</summary>
    public const string Betreibung = "betreibung";

    /// <summary>The fallback language of the texts.</summary>
    public const string DefaultLocale = "it";

    /// <summary>Gets the languages the texts are written in.</summary>
    public static IReadOnlyList<string> Locales { get; } = ["it", "en", "de", "fr"];

    /// <summary>Gets the code of the text of a dunning level.</summary>
    /// <param name="level">The level.</param>
    /// <returns>The code.</returns>
    public static string ForLevel(int level) => "level_" + level.ToString(CultureInfo.InvariantCulture);
}
