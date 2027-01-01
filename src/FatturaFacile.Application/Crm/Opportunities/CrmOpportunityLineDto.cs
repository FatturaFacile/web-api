// <copyright file="CrmOpportunityLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>A line of a deal.</summary>
public sealed class CrmOpportunityLineDto
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the product id.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the unit price.</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Gets or sets the total price.</summary>
    public decimal TotalPrice { get; set; }

    /// <summary>Gets or sets the discount percent.</summary>
    public decimal DiscountPercent { get; set; }

    /// <summary>Gets or sets the sort order.</summary>
    public int SortOrder { get; set; }
}
