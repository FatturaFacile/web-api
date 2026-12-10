// <copyright file="ReportLanguages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Reports;

/// <summary>
/// The languages a scheduled report can be written in and the defaults of a company.
/// </summary>
public static class ReportLanguages
{
    /// <summary>The default language of a Swiss company.</summary>
    public const string ItalianSwiss = "it-CH";

    /// <summary>The default language of an Italian company.</summary>
    public const string ItalianItaly = "it-IT";

    /// <summary>Gets every supported language.</summary>
    public static IReadOnlyList<string> Supported { get; } = [ItalianSwiss, "de-CH", "fr-CH", "en", ItalianItaly];

    /// <summary>Gets the default language of a company.</summary>
    /// <param name="country">The country of the company.</param>
    /// <returns>"it-IT" for Italy, "it-CH" otherwise.</returns>
    public static string DefaultFor(string? country) =>
        string.Equals(country, "IT", StringComparison.OrdinalIgnoreCase) ? ItalianItaly : ItalianSwiss;

    /// <summary>Gets the default time zone of a company.</summary>
    /// <param name="country">The country of the company.</param>
    /// <returns>"Europe/Rome" for Italy, "Europe/Zurich" otherwise.</returns>
    public static string DefaultTimeZoneFor(string? country) =>
        string.Equals(country, "IT", StringComparison.OrdinalIgnoreCase) ? "Europe/Rome" : "Europe/Zurich";
}
