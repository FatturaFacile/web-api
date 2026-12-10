// <copyright file="PriceListHistory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Pricing;

/// <summary>
/// An immutable audit row of a price or discount change (table "price_list_histories"): it is created, never changed or
/// deleted. It is written for the items of a price list and for the customer special prices.
/// </summary>
public sealed class PriceListHistory : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the reason.
    /// </summary>
    public const int ReasonMaxLength = 255;

    /// <summary>The reason recorded when a row is deleted without one.</summary>
    public const string DeletedReason = "deleted";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the price list of the changed item.</summary>
    public Guid? PriceListId { get; init; }

    /// <summary>Gets the changed price list item.</summary>
    public Guid? PriceListItemId { get; init; }

    /// <summary>Gets the changed customer special price.</summary>
    public Guid? CustomerSpecialPriceId { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the price before the change, when there was one.</summary>
    public decimal? OldPrice { get; init; }

    /// <summary>Gets the price after the change, when there is one.</summary>
    public decimal? NewPrice { get; init; }

    /// <summary>Gets the discount cascade before the change.</summary>
    public string? OldDiscountCascade { get; init; }

    /// <summary>Gets the discount cascade after the change.</summary>
    public string? NewDiscountCascade { get; init; }

    /// <summary>Gets when the change took effect.</summary>
    public DateTime EffectiveAt { get; init; }

    /// <summary>Gets the user who made the change.</summary>
    public Guid? ChangedByUserId { get; init; }

    /// <summary>Gets the reason of the change.</summary>
    public string? Reason { get; init; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
