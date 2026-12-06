// <copyright file="TaxRegimes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// The "RegimeFiscale" codes of the Italian e-invoice schema (RF01..RF20, there is no RF03), stored in the tenant
/// settings as "regime_fiscale".
/// </summary>
public static class TaxRegimes
{
    /// <summary>
    /// Gets the supported codes.
    /// </summary>
    public static IReadOnlyList<string> All { get; } =
    [
        "RF01", "RF02", "RF04", "RF05", "RF06", "RF07", "RF08", "RF09", "RF10", "RF11",
        "RF12", "RF13", "RF14", "RF15", "RF16", "RF17", "RF18", "RF19", "RF20",
    ];

    /// <summary>
    /// Determines whether a code is supported (case-sensitive).
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns><see langword="true"/> for a code of <see cref="All"/>.</returns>
    public static bool IsValid(string? code) => code is not null && All.Contains(code, StringComparer.Ordinal);
}
