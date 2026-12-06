// <copyright file="BreachJurisdictions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The authorities a data breach is notified to (GDPR art. 33, nLPD art. 24).
/// </summary>
public static class BreachJurisdictions
{
    /// <summary>
    /// The Italian Garante under the GDPR.
    /// </summary>
    public const string ItGdprGarante = "it_gdpr_garante";

    /// <summary>
    /// The Swiss FDPIC under the nLPD.
    /// </summary>
    public const string ChNlpdFdpic = "ch_nlpd_fdpic";

    /// <summary>
    /// Both authorities.
    /// </summary>
    public const string BothChIt = "both_ch_it";

    /// <summary>
    /// Gets every value.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [ItGdprGarante, ChNlpdFdpic, BothChIt];

    /// <summary>
    /// Determines whether a value is one of the known values.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is known.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
