// <copyright file="IntercompanyNettingItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// An open item of a netting.
/// </summary>
public sealed record IntercompanyNettingItemDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the transaction link.</summary>
    public Guid? TransactionId { get; init; }

    /// <summary>Gets the side: "a" or "b".</summary>
    public string Side { get; init; } = string.Empty;

    /// <summary>Gets the number of the document.</summary>
    public string DocumentNumber { get; init; } = string.Empty;

    /// <summary>Gets the currency of the document.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the open amount.</summary>
    public string OpenAmount { get; init; } = string.Empty;

    /// <summary>Gets the offset amount.</summary>
    public string AppliedAmount { get; init; } = string.Empty;

    /// <summary>Gets the rate into the netting currency.</summary>
    public string FxRate { get; init; } = string.Empty;

    /// <summary>Gets the conversion difference.</summary>
    public string Variance { get; init; } = string.Empty;
}
