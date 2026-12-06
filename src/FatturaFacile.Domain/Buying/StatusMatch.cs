// <copyright file="StatusMatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Buying;

/// <summary>
/// Ordinal comparison helpers for the status codes of the requisitions and the RFQs.
/// </summary>
public static class StatusMatch
{
    /// <summary>
    /// Compares two status codes.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <param name="expected">The expected code.</param>
    /// <returns><see langword="true"/> when they are equal.</returns>
    public static bool Is(string? status, string expected) => string.Equals(status, expected, StringComparison.Ordinal);

    /// <summary>
    /// Determines whether a status is one of the codes.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <param name="codes">The codes.</param>
    /// <returns><see langword="true"/> when the status is one of them.</returns>
    public static bool In(string? status, params string[] codes) => status is not null && codes.Contains(status, StringComparer.Ordinal);
}
