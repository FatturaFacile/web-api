// <copyright file="CrmLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>A line of a new deal.</summary>
public sealed class CrmLineInput
{
    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the unit price.</summary>
    public decimal UnitPrice { get; init; }

    /// <summary>Gets the discount percentage.</summary>
    public decimal DiscountPercent { get; init; }
}
