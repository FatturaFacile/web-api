// <copyright file="IntercompanyBatchTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The counts and differences of a batch.
/// </summary>
public sealed record IntercompanyBatchTotalsDto
{
    /// <summary>Gets the number of items.</summary>
    public int Items { get; init; }

    /// <summary>Gets the matched items.</summary>
    public int Matched { get; init; }

    /// <summary>Gets the unmatched items.</summary>
    public int Unmatched { get; init; }

    /// <summary>Gets the disputed items.</summary>
    public int Disputed { get; init; }

    /// <summary>Gets the written off items.</summary>
    public int WrittenOff { get; init; }

    /// <summary>Gets the adjusted items.</summary>
    public int Adjusted { get; init; }

    /// <summary>Gets the open difference in group currency, by anomaly type.</summary>
    public IReadOnlyDictionary<string, string> DifferenceByAnomaly { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);
}
