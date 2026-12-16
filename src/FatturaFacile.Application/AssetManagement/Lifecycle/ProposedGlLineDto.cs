// <copyright file="ProposedGlLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>A line of the journal entry a disposal would post.</summary>
public sealed record ProposedGlLineDto
{
    /// <summary>Gets the ledger account code.</summary>
    public string AccountCode { get; init; } = string.Empty;

    /// <summary>Gets the side: debit or credit.</summary>
    public string Side { get; init; } = string.Empty;

    /// <summary>Gets the amount (decimal string).</summary>
    public string Amount { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;
}
