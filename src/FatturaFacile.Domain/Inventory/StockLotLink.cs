// <copyright file="StockLotLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A genealogy link between a lot and one of the component lots it was made from (table "stock_lot_links").
/// </summary>
/// <param name="lotId">The lot that was made.</param>
/// <param name="componentLotId">The component lot that was consumed.</param>
public sealed class StockLotLink(Guid lotId, Guid componentLotId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the notes of a link.
    /// </summary>
    public const int NotesMaxLength = 1000;

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the lot that was made.
    /// </summary>
    public Guid LotId { get; } = lotId;

    /// <summary>
    /// Gets the component lot that was consumed.
    /// </summary>
    public Guid ComponentLotId { get; } = componentLotId;

    /// <summary>
    /// Gets the quantity of the component lot that was consumed, if known.
    /// </summary>
    public decimal? QuantityConsumed { get; private set; }

    /// <summary>
    /// Gets the production order the component was consumed by, if any (a plain reference: the manufacturing module is not
    /// ported yet).
    /// </summary>
    public Guid? ProductionOrderId { get; private set; }

    /// <summary>
    /// Gets the notes of the link.
    /// </summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Describes the consumption.
    /// </summary>
    /// <param name="quantityConsumed">The quantity of the component that was consumed.</param>
    /// <param name="productionOrderId">The production order.</param>
    /// <param name="notes">The notes.</param>
    public void Describe(decimal? quantityConsumed, Guid? productionOrderId, string? notes)
    {
        QuantityConsumed = quantityConsumed;
        ProductionOrderId = productionOrderId;
        Notes = notes;
    }
}
