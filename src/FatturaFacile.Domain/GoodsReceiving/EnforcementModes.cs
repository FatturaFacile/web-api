// <copyright file="EnforcementModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.GoodsReceiving;

/// <summary>
/// What an out-of-tolerance delivery does.
/// </summary>
public static class EnforcementModes
{
    /// <summary>Only warn.</summary>
    public const string Warn = "warn";

    /// <summary>Hold the posting until a buyer authorises it.</summary>
    public const string BlockRequireBuyerApproval = "block_require_buyer_approval";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Warn, BlockRequireBuyerApproval];

    /// <summary>
    /// Determines whether a value is known.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when known.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
