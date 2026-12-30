// <copyright file="CustomsQuoteLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>A line of a quote ("customs_quote_lines").</summary>
public sealed class CustomsQuoteLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the quote.</summary>
    public Guid QuoteId { get; set; }

    /// <summary>Gets or sets the position, from 1.</summary>
    public int LineNumber { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; } = 1m;

    /// <summary>Gets or sets the price of one unit.</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Gets or sets the amount of the line.</summary>
    public decimal LineTotal { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
