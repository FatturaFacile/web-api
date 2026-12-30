// <copyright file="GeographicPriceListItemOverride.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MultiBranch;

/// <summary>A specific price of a product in a geographic price list (table "geographic_price_list_item_overrides").</summary>
public sealed class GeographicPriceListItemOverride : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the price list.</summary>
    public Guid GeoPriceListId { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the unit price, in the currency of the list.</summary>
    public decimal OverrideUnitPrice { get; set; }

    /// <summary>Gets or sets the quantity the price applies from.</summary>
    public decimal MinQuantity { get; set; } = 1m;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
