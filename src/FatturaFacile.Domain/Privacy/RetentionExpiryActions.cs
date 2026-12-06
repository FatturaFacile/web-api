// <copyright file="RetentionExpiryActions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// What happens to the data when their retention period expires.
/// </summary>
public static class RetentionExpiryActions
{
    /// <summary>
    /// The rows are deleted.
    /// </summary>
    public const string HardDelete = "hard_delete";

    /// <summary>
    /// The personal data are anonymized.
    /// </summary>
    public const string CryptographicAnonymize = "cryptographic_anonymize";

    /// <summary>
    /// The rows are archived and locked.
    /// </summary>
    public const string ArchiveLock = "archive_lock";

    /// <summary>
    /// Gets every value.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [HardDelete, CryptographicAnonymize, ArchiveLock];

    /// <summary>
    /// Determines whether a value is one of the known values.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is known.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
