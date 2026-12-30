// <copyright file="IntercompanyScanResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The outcome of a scan.
/// </summary>
public sealed record IntercompanyScanResultDto
{
    /// <summary>Gets the number of mirrors made.</summary>
    public int Created { get; init; }

    /// <summary>Gets the number of documents already linked.</summary>
    public int Skipped { get; init; }

    /// <summary>Gets the number of failed mirrors.</summary>
    public int Failed { get; init; }

    /// <summary>Gets the new links.</summary>
    public IReadOnlyList<IntercompanyTransactionDto> Transactions { get; init; } = [];
}
