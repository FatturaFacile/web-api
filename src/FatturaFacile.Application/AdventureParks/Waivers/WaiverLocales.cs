// <copyright file="WaiverLocales.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.Application.AdventureParks.Waivers;

/// <summary>
/// The languages of the waiver.
/// </summary>
public static class WaiverLocales
{
    /// <summary>The language used when nothing else fits.</summary>
    public const string Fallback = "it";

    /// <summary>Gets the language of a request: the one asked for, else the one of the request, and Italian when it is not offered.</summary>
    /// <param name="requested">The language asked for, if any.</param>
    /// <returns>One of <see cref="AdventureParksDefaults.WaiverLocales"/>.</returns>
    public static string Resolve(string? requested)
    {
        var locale = (requested ?? CultureInfo.CurrentUICulture.TwoLetterISOLanguageName).ToLowerInvariant();
        return AdventureParksDefaults.WaiverLocales.Contains(locale, StringComparer.Ordinal) ? locale : Fallback;
    }
}
