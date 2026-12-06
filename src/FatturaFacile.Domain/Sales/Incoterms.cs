// <copyright file="Incoterms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The Incoterms 2020 codes a sales document accepts (Laravel "Incoterm" enum).
/// </summary>
public static class Incoterms
{
    /// <summary>
    /// Gets the accepted codes.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = ["EXW", "FCA", "CPT", "CIP", "DAP", "DPU", "DDP", "FAS", "FOB", "CFR", "CIF"];

    /// <summary>
    /// Determines whether a code is an accepted Incoterm (case-sensitive, like the Laravel enum).
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns><see langword="true"/> for an accepted code.</returns>
    public static bool IsValid(string? code) => code is not null && All.Contains(code, StringComparer.Ordinal);
}
