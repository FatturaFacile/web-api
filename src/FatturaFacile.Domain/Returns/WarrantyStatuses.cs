// <copyright file="WarrantyStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// The statuses of a warranty of the registry.
/// </summary>
public static class WarrantyStatuses
{
    /// <summary>The warranty covers the unit or batch.</summary>
    public const string Active = "active";

    /// <summary>The warranty was voided and covers nothing.</summary>
    public const string Void = "void";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Active, Void];

    /// <summary>
    /// Determines whether a value is a status.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for a known status.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
