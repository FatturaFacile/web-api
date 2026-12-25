// <copyright file="IntercompanyTransactionSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Totals over every transaction of a group.
/// </summary>
public sealed record IntercompanyTransactionSummaryDto
{
    /// <summary>Gets the number of transactions.</summary>
    public int Total { get; init; }

    /// <summary>Gets the number of draft mirrors.</summary>
    public int Drafted { get; init; }

    /// <summary>Gets the number of posted mirrors.</summary>
    public int Confirmed { get; init; }

    /// <summary>Gets the number of reversed links.</summary>
    public int Reversed { get; init; }

    /// <summary>Gets the number of failed links.</summary>
    public int Failed { get; init; }

    /// <summary>Gets the number of unpaid links.</summary>
    public int Unpaid { get; init; }

    /// <summary>Gets the gross amount by currency.</summary>
    public IReadOnlyDictionary<string, string> AmountByCurrency { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);
}
