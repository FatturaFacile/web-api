// <copyright file="CreditInsuranceCoverStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>The statuses of a credit insurance cover.</summary>
public static class CreditInsuranceCoverStatuses
{
    /// <summary>The cover was asked of the insurer.</summary>
    public const string Requested = "requested";

    /// <summary>The insurer granted the cover.</summary>
    public const string Granted = "granted";

    /// <summary>The insurer refused the cover.</summary>
    public const string Refused = "refused";

    /// <summary>The cover was withdrawn.</summary>
    public const string Withdrawn = "withdrawn";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Requested, Granted, Refused, Withdrawn];

    /// <summary>Tells whether a status keeps the cover alive: requested or granted.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> for a requested or granted cover.</returns>
    public static bool IsLive(string? status) =>
        string.Equals(status, Requested, StringComparison.Ordinal) || string.Equals(status, Granted, StringComparison.Ordinal);
}
