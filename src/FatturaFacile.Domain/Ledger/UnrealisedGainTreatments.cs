// <copyright file="UnrealisedGainTreatments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// How unrealised exchange gains are treated at a revaluation (Laravel "unrealised_gain_treatment").
/// </summary>
public static class UnrealisedGainTreatments
{
    /// <summary>
    /// The gain is booked against a provision (Swiss imparity principle).
    /// </summary>
    public const string Provision = "provision";

    /// <summary>
    /// The gain is not booked.
    /// </summary>
    public const string Suppress = "suppress";

    /// <summary>
    /// The gain is recognised in the result.
    /// </summary>
    public const string Recognise = "recognise";

    /// <summary>
    /// Gets every treatment.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Provision, Suppress, Recognise];

    /// <summary>
    /// Determines whether a value is a treatment.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the treatment exists.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
