// <copyright file="PublicLocale.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Reads the language a public careers request asks for.</summary>
public static class PublicLocale
{
    /// <summary>Keeps a locale the module publishes in.</summary>
    /// <param name="locale">The locale asked for.</param>
    /// <returns>The locale, or <see langword="null"/> when it is empty or not one of <see cref="RecruitingLocales"/>.</returns>
    public static string? Of(string? locale) => locale is not null && RecruitingLocales.All.Contains(locale, StringComparer.Ordinal) ? locale : null;
}
