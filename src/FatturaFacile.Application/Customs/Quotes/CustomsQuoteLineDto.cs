// <copyright file="CustomsQuoteLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Quotes;

/// <summary>A line of a quote.</summary>
public sealed record CustomsQuoteLineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the position.</summary>
    public int LineNumber { get; init; }

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the price of one unit.</summary>
    public decimal UnitPrice { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal LineTotal { get; init; }
}
