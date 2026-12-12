// <copyright file="RmaInspectionLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.RmaEngine;

/// <summary>
/// An operator action on the goods of a return (Laravel "RmaInspectionLog", table "rma_engine_inspection_logs"): the receipt at the dock or
/// the inspection with its disposition, with the stock movement and supplier return it produced.
/// </summary>
/// <param name="rmaId">The return.</param>
/// <param name="rmaLineId">The line.</param>
/// <param name="action">The action ("receive" or "inspect").</param>
/// <param name="source">The channel of the operator ("web" or "wms").</param>
/// <param name="quantity">The quantity.</param>
/// <param name="operatorId">The operator.</param>
public sealed class RmaInspectionLog(Guid rmaId, Guid? rmaLineId, string action, string source, decimal quantity, Guid? operatorId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The action of a receipt.</summary>
    public const string ActionReceive = "receive";

    /// <summary>The action of an inspection.</summary>
    public const string ActionInspect = "inspect";

    /// <summary>The maximum length of an action or a source.</summary>
    public const int CodeMaxLength = 20;

    /// <summary>The maximum length of a note.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the return.</summary>
    public Guid RmaId { get; } = rmaId;

    /// <summary>Gets the line.</summary>
    public Guid? RmaLineId { get; } = rmaLineId;

    /// <summary>Gets the action.</summary>
    public string Action { get; } = CatalogText.Required(action, CodeMaxLength, nameof(action));

    /// <summary>Gets the channel of the operator.</summary>
    public string Source { get; } = CatalogText.Required(source, CodeMaxLength, nameof(source));

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; } = quantity >= 0 ? quantity : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The quantity cannot be negative.");

    /// <summary>Gets the disposition.</summary>
    public string? Disposition { get; private set; }

    /// <summary>Gets the photos, as JSON.</summary>
    public string? Photos { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <summary>Gets the stock movement the action booked.</summary>
    public Guid? StockMovementId { get; private set; }

    /// <summary>Gets the supplier return the action drafted.</summary>
    public Guid? SupplierReturnId { get; private set; }

    /// <summary>Gets the operator.</summary>
    public Guid? OperatorId { get; } = operatorId;

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the outcome of an inspection.
    /// </summary>
    /// <param name="disposition">The disposition.</param>
    /// <param name="photos">The photos, as JSON.</param>
    /// <param name="notes">The notes.</param>
    /// <param name="stockMovementId">The stock movement.</param>
    /// <param name="supplierReturnId">The supplier return.</param>
    public void RecordOutcome(string disposition, string? photos, string? notes, Guid? stockMovementId, Guid? supplierReturnId)
    {
        Disposition = CatalogText.Required(disposition, RmaEngineDispositions.MaxLength, nameof(disposition));
        Photos = photos;
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
        StockMovementId = stockMovementId;
        SupplierReturnId = supplierReturnId;
    }
}
