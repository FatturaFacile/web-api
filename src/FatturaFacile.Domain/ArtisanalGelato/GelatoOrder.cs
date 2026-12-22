// <copyright file="GelatoOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ArtisanalGelato;

/// <summary>
/// A pre-order for an assorted praline box, custom gelato cake or take-away tub ("gelato_assorted_box_and_cake_orders").
/// </summary>
public sealed class GelatoOrder : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the order number.</summary>
    public string OrderNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the order kind, see <see cref="GelatoOrderKinds"/>.</summary>
    public string Kind { get; set; } = string.Empty;

    /// <summary>Gets or sets the customer name.</summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>Gets or sets the customer phone number.</summary>
    public string? CustomerPhone { get; set; }

    /// <summary>Gets or sets the order components as JSON.</summary>
    public string ComponentsJson { get; set; } = "[]";

    /// <summary>Gets or sets the total selling price.</summary>
    public decimal TotalPrice { get; set; }

    /// <summary>Gets or sets the computed component cost.</summary>
    public decimal ComponentCost { get; set; }

    /// <summary>Gets or sets the order status, see <see cref="GelatoOrderStatuses"/>.</summary>
    public string Status { get; set; } = GelatoOrderStatuses.PreOrder;

    /// <summary>Gets or sets the scheduled pickup timestamp.</summary>
    public DateTime? PickupAt { get; set; }

    /// <summary>Gets or sets optional order notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
