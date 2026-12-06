// <copyright file="BreachRisks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The risk to the rights and freedoms of the data subjects caused by a breach.
/// </summary>
public static class BreachRisks
{
    /// <summary>
    /// A risk is unlikely.
    /// </summary>
    public const string Unlikely = "unlikely";

    /// <summary>
    /// A risk is possible.
    /// </summary>
    public const string Possible = "possible";

    /// <summary>
    /// A risk is likely.
    /// </summary>
    public const string Likely = "likely";

    /// <summary>
    /// A high risk.
    /// </summary>
    public const string HighRisk = "high_risk";

    /// <summary>
    /// Gets every value.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Unlikely, Possible, Likely, HighRisk];

    /// <summary>
    /// Determines whether a value is one of the known values.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is known.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
