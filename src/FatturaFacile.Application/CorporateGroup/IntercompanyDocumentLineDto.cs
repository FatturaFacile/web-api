// <copyright file="IntercompanyDocumentLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>A line of an intercompany document.</summary>
public sealed record IntercompanyDocumentLineDto
{
    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the unit price.</summary>
    public decimal UnitPrice { get; init; }
}
