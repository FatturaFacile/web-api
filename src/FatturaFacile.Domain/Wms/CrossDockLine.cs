// <copyright file="CrossDockLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A stock item of a cross-dock order with its quantities, table "wms_cross_dock_lines" (Laravel "WmsCrossDockLine").
/// </summary>
public sealed class CrossDockLine : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CrossDockLine"/> class.
    /// </summary>
    /// <param name="crossDockOrderId">The order.</param>
    /// <param name="stockItemId">The stock item.</param>
    /// <param name="inboundQuantity">The quantity expected.</param>
    /// <param name="outboundQuantity">The quantity matched to the outbound side.</param>
    public CrossDockLine(Guid crossDockOrderId, Guid stockItemId, decimal inboundQuantity, decimal outboundQuantity)
    {
        CrossDockOrderId = crossDockOrderId;
        StockItemId = stockItemId;
        InboundQuantity = inboundQuantity;
        OutboundQuantity = outboundQuantity;
    }

    /// <summary>Initializes a new instance of the <see cref="CrossDockLine"/> class for the persistence layer.</summary>
    private CrossDockLine()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the order.</summary>
    public Guid CrossDockOrderId { get; }

    /// <summary>Gets the stock item.</summary>
    public Guid StockItemId { get; }

    /// <summary>Gets the quantity expected.</summary>
    public decimal InboundQuantity { get; }

    /// <summary>Gets the quantity that arrived.</summary>
    public decimal ReceivedQuantity { get; private set; }

    /// <summary>Gets the quantity matched to the outbound side.</summary>
    public decimal OutboundQuantity { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Records what arrived.</summary>
    /// <param name="quantity">The quantity.</param>
    public void Receive(decimal quantity) => ReceivedQuantity = quantity;

    /// <summary>Matches a quantity to the outbound side.</summary>
    /// <param name="quantity">The quantity.</param>
    public void Allocate(decimal quantity) => OutboundQuantity = quantity;
}
