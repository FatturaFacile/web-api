// <copyright file="RetailReturnLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>One returned line.</summary>
public sealed record RetailReturnLineDto
{
    /// <summary>Gets the record.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the line of the sale.</summary>
    public Guid PosSaleItemId { get; init; }

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the tax rate.</summary>
    public decimal TaxRate { get; init; }

    /// <summary>Gets the net amount.</summary>
    public decimal NetAmount { get; init; }

    /// <summary>Gets the tax amount.</summary>
    public decimal TaxAmount { get; init; }

    /// <summary>Gets the gross amount.</summary>
    public decimal GrossAmount { get; init; }
}
