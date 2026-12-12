// <copyright file="ForecastPatterns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// The formats the forecast forms check.
/// </summary>
public static partial class ForecastPatterns
{
    [GeneratedRegex(@"^[A-Z0-9_]+\z", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ScenarioCodePattern { get; }

    /// <summary>Tells whether a value is a scenario code: capital letters, digits and underscores.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool IsScenarioCode(string value) => ScenarioCodePattern.IsMatch(value ?? string.Empty);
}
