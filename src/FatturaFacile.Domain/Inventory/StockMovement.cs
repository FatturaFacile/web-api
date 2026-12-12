// <copyright file="StockMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// One entry of the stock ledger (table "stock_movements"): the stock of a catalogue product is the sum of its signed
/// movements, and the double-entry movements of the inventory module (stock item, source and destination bin, lot, valuation)
/// are recorded in the same table. A movement of a stock item that is linked to a catalogue product carries that product too,
/// so the stock of the product keeps adding up.
/// </summary>
/// <param name="productId">The catalogue product, if any.</param>
/// <param name="type">The movement type: "in", "out", "adjustment" or "transfer".</param>
/// <param name="quantity">The quantity: positive for "in", "out" and "transfer", signed for "adjustment".</param>
public sealed class StockMovement(Guid? productId, string type, decimal quantity) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The type of a movement that adds stock.
    /// </summary>
    public const string In = "in";

    /// <summary>
    /// The type of a movement that removes stock.
    /// </summary>
    public const string Out = "out";

    /// <summary>
    /// The type of a movement that corrects the stock with a signed quantity.
    /// </summary>
    public const string Adjustment = "adjustment";

    /// <summary>
    /// The type of a movement between two bins; it does not change the stock of the product.
    /// </summary>
    public const string Transfer = "transfer";

    /// <summary>
    /// The detailed movement type of a stock-in adjustment.
    /// </summary>
    public const string AdjustmentIn = "ADJUSTMENT_IN";

    /// <summary>
    /// The detailed movement type of a stock-out adjustment.
    /// </summary>
    public const string AdjustmentOut = "ADJUSTMENT_OUT";

    /// <summary>
    /// The detailed movement type of a relocation of stock between two bins of the same warehouse.
    /// </summary>
    public const string InternalTransfer = "INTERNAL_TRANSFER";

    /// <summary>
    /// The detailed movement type of the goods of a goods receipt entering a bin.
    /// </summary>
    public const string GoodsReceiptIn = "GOODS_RECEIPT_IN";

    /// <summary>
    /// The detailed movement type of goods leaving the quarantine bin after the incoming inspection.
    /// </summary>
    public const string QualityReleaseOut = "QUALITY_RELEASE_OUT";

    /// <summary>
    /// The detailed movement type of goods entering their bin after the incoming inspection.
    /// </summary>
    public const string QualityReleaseIn = "QUALITY_RELEASE_IN";

    /// <summary>
    /// The detailed movement type of goods sent back to the supplier.
    /// </summary>
    public const string SupplierReturn = "SUPPLIER_RETURN";

    /// <summary>
    /// The maximum length of a type.
    /// </summary>
    public const int TypeMaxLength = 20;

    /// <summary>
    /// The maximum length of the detailed movement type.
    /// </summary>
    public const int MovementTypeMaxLength = 50;

    /// <summary>
    /// The maximum length of a reference type.
    /// </summary>
    public const int ReferenceTypeMaxLength = 100;

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the catalogue product, if any.
    /// </summary>
    public Guid? ProductId { get; } = productId;

    /// <summary>
    /// Gets the warehouse, if known.
    /// </summary>
    public Guid? WarehouseId { get; private set; }

    /// <summary>
    /// Gets the movement type.
    /// </summary>
    public string Type { get; } = type;

    /// <summary>
    /// Gets the quantity as recorded.
    /// </summary>
    public decimal Quantity { get; } = quantity;

    /// <summary>
    /// Gets the unit cost.
    /// </summary>
    public decimal UnitCost { get; private set; }

    /// <summary>
    /// Gets the type of the document that caused the movement.
    /// </summary>
    public string? ReferenceType { get; private set; }

    /// <summary>
    /// Gets the identifier of the document that caused the movement.
    /// </summary>
    public Guid? ReferenceId { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the stock item of a double-entry movement.
    /// </summary>
    public Guid? StockItemId { get; private set; }

    /// <summary>
    /// Gets the bin the stock left, if any.
    /// </summary>
    public Guid? SourceLocationId { get; private set; }

    /// <summary>
    /// Gets the bin the stock entered, if any.
    /// </summary>
    public Guid? DestinationLocationId { get; private set; }

    /// <summary>
    /// Gets the lot, if any.
    /// </summary>
    public Guid? LotId { get; private set; }

    /// <summary>
    /// Gets the unit of measure of a double-entry movement.
    /// </summary>
    public string? Uom { get; private set; }

    /// <summary>
    /// Gets the valuation of the whole movement (quantity times unit cost).
    /// </summary>
    public decimal TotalValuation { get; private set; }

    /// <summary>
    /// Gets the detailed movement type ("ADJUSTMENT_IN", "ADJUSTMENT_OUT", ...), if any.
    /// </summary>
    public string? MovementType { get; private set; }

    /// <summary>
    /// Gets the type of the document that originated a double-entry movement.
    /// </summary>
    public string? OriginDocumentType { get; private set; }

    /// <summary>
    /// Gets the document that originated a double-entry movement.
    /// </summary>
    public Guid? OriginDocumentId { get; private set; }

    /// <summary>
    /// Gets the user that executed the movement.
    /// </summary>
    public Guid? ExecutedByUserId { get; private set; }

    /// <summary>
    /// Gets when the movement was executed.
    /// </summary>
    public DateTime? ExecutedAt { get; private set; }

    /// <summary>
    /// Gets the effect of the movement on the stock of the product: negative for an "out", zero for a "transfer".
    /// </summary>
    public decimal SignedQuantity => Type switch
    {
        Out => -Quantity,
        Transfer => 0m,
        _ => Quantity,
    };

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Places the movement in a warehouse.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    public void AssignWarehouse(Guid? warehouseId) => WarehouseId = warehouseId;

    /// <summary>
    /// Sets the valuation and the origin of the movement.
    /// </summary>
    /// <param name="unitCost">The unit cost.</param>
    /// <param name="referenceType">The type of the originating document.</param>
    /// <param name="referenceId">The originating document.</param>
    /// <param name="notes">The notes.</param>
    public void Document(decimal unitCost, string? referenceType, Guid? referenceId, string? notes)
    {
        UnitCost = unitCost;
        ReferenceType = referenceType;
        ReferenceId = referenceId;
        Notes = notes;
    }

    /// <summary>
    /// Records the double-entry facts of the movement.
    /// </summary>
    /// <param name="stockItemId">The stock item.</param>
    /// <param name="sourceBinId">The bin the stock left, if any.</param>
    /// <param name="destinationBinId">The bin the stock entered, if any.</param>
    /// <param name="lotId">The lot, if any.</param>
    /// <param name="uom">The unit of measure.</param>
    /// <param name="totalValuation">The valuation of the movement.</param>
    /// <param name="movementType">The detailed movement type.</param>
    public void RecordDoubleEntry(Guid stockItemId, Guid? sourceBinId, Guid? destinationBinId, Guid? lotId, string? uom, decimal totalValuation, string movementType)
    {
        StockItemId = stockItemId;
        SourceLocationId = sourceBinId;
        DestinationLocationId = destinationBinId;
        LotId = lotId;
        Uom = uom;
        TotalValuation = totalValuation;
        MovementType = movementType;
    }

    /// <summary>
    /// Records the document and the actor behind a double-entry movement.
    /// </summary>
    /// <param name="originType">The type of the originating document.</param>
    /// <param name="originId">The originating document.</param>
    /// <param name="userId">The user that executed the movement.</param>
    /// <param name="executedAt">When the movement was executed.</param>
    public void Execute(string? originType, Guid? originId, Guid? userId, DateTime executedAt)
    {
        OriginDocumentType = originType;
        OriginDocumentId = originId;
        ExecutedByUserId = userId;
        ExecutedAt = executedAt;
    }
}
