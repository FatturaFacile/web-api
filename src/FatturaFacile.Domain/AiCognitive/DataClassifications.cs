// <copyright file="DataClassifications.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiCognitive;

/// <summary>
/// How sensitive the data of a request is, from the least to the most (Laravel "DataClassification"). A provider accepts data
/// up to the classification the tenant configured for it.
/// </summary>
public static class DataClassifications
{
    /// <summary>The longest classification code.</summary>
    public const int MaxLength = 24;

    /// <summary>Data that may be published.</summary>
    public const string Public = "public";

    /// <summary>Internal business data.</summary>
    public const string Internal = "internal";

    /// <summary>Confidential data with personal information.</summary>
    public const string ConfidentialPii = "confidential_pii";

    /// <summary>Gets every classification from the least to the most sensitive.</summary>
    public static IReadOnlyList<string> All { get; } = [Public, Internal, ConfidentialPii];

    /// <summary>Determines whether a value is a classification.</summary>
    /// <param name="value">The value.</param>
    /// <returns>True for a classification.</returns>
    public static bool IsKnown(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);

    /// <summary>Gets the sensitivity rank of a classification: 0 public, 1 internal, 2 confidential.</summary>
    /// <param name="value">The classification.</param>
    /// <returns>The rank; an unknown value ranks as the most sensitive.</returns>
    public static int Rank(string? value) => value switch
    {
        Public => 0,
        Internal => 1,
        _ => 2,
    };

    /// <summary>Determines whether a classification does not exceed a limit.</summary>
    /// <param name="value">The classification of the data.</param>
    /// <param name="limit">The highest classification accepted.</param>
    /// <returns>True when the data may be sent.</returns>
    public static bool AtMost(string? value, string? limit) => Rank(value) <= Rank(limit);
}
