// <copyright file="SdiPaymentTermsCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// The SDI payment-terms codes (FatturaPA "CondizioniPagamento").
/// </summary>
public static class SdiPaymentTermsCodes
{
    /// <summary>
    /// Payment in installments.
    /// </summary>
    public const string Installments = "TP01";

    /// <summary>
    /// Payment in full.
    /// </summary>
    public const string Full = "TP02";

    /// <summary>
    /// Advance payment.
    /// </summary>
    public const string Advance = "TP03";

    /// <summary>
    /// Gets every supported code.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Installments, Full, Advance];

    /// <summary>
    /// Determines whether a code is supported.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns><see langword="true"/> when supported.</returns>
    public static bool IsValid(string? code) => code is not null && All.Contains(code, StringComparer.Ordinal);
}
