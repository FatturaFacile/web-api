// <copyright file="CrmOpportunityLineItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A product or service line of an opportunity (table "crm_opportunity_line_items").</summary>
public sealed class CrmOpportunityLineItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the opportunity id.</summary>
    public Guid OpportunityId { get; set; }

    /// <summary>Gets or sets the product id.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; } = 1m;

    /// <summary>Gets or sets the unit price.</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Gets or sets the total price.</summary>
    public decimal TotalPrice { get; set; }

    /// <summary>Gets or sets the discount percent.</summary>
    public decimal DiscountPercent { get; set; }

    /// <summary>Gets or sets the sort order.</summary>
    public int SortOrder { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
