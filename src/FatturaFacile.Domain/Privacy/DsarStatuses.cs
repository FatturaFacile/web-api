// <copyright file="DsarStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The lifecycle states of a data subject access request.
/// </summary>
public static class DsarStatuses
{
    /// <summary>
    /// The request is open.
    /// </summary>
    public const string Open = "open";

    /// <summary>
    /// The identity of the requester is verified.
    /// </summary>
    public const string IdentityVerified = "identity_verified";

    /// <summary>
    /// The request is being handled.
    /// </summary>
    public const string InProgress = "in_progress";

    /// <summary>
    /// The request is completed.
    /// </summary>
    public const string Completed = "completed";

    /// <summary>
    /// The request is completed but the data under a fiscal retention duty were kept.
    /// </summary>
    public const string PartiallyRefusedFiscalRetention = "partially_refused_fiscal_retention";

    /// <summary>
    /// The request is rejected.
    /// </summary>
    public const string Rejected = "rejected";

    /// <summary>
    /// Gets every value.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Open, IdentityVerified, InProgress, Completed, PartiallyRefusedFiscalRetention, Rejected];

    /// <summary>
    /// Determines whether a value is one of the known values.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is known.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether a status closes the request.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> for completed, partially refused and rejected requests.</returns>
    public static bool IsClosed(string? status) => string.Equals(status, Completed, StringComparison.Ordinal) || string.Equals(status, PartiallyRefusedFiscalRetention, StringComparison.Ordinal) || string.Equals(status, Rejected, StringComparison.Ordinal);
}
