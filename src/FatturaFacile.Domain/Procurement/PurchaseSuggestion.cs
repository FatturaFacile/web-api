// <copyright file="PurchaseSuggestion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// A suggestion to buy an item, produced from a reorder rule, the planned orders of the MRP or a sales order line (table
/// "procurement_purchase_suggestions").
/// </summary>
/// <param name="source">The demand source (see <see cref="PurchaseSuggestionSources"/>).</param>
/// <param name="description">The description of the item.</param>
/// <param name="quantity">The quantity to buy.</param>
public sealed class PurchaseSuggestion(string source, string description, decimal quantity) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The error code of a status change that the current status does not allow.
    /// </summary>
    public const string InvalidStatusCode = "invalid_purchase_suggestion_status";

    /// <summary>
    /// The maximum length of the source, the unit of measure and the status.
    /// </summary>
    public const int CodeMaxLength = 50;

    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 255;

    /// <summary>
    /// The unit of measure of a suggestion without a stock item.
    /// </summary>
    public const string DefaultUom = "PCE";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the demand source.
    /// </summary>
    public string Source { get; } = CatalogText.Required(source, CodeMaxLength, nameof(source));

    /// <summary>
    /// Gets the record of the source that raised the suggestion (reorder rule, planned order or sales order line).
    /// </summary>
    public string? SourceId { get; private set; }

    /// <summary>
    /// Gets the stock item to buy.
    /// </summary>
    public Guid? StockItemId { get; private set; }

    /// <summary>
    /// Gets the warehouse that needs the item.
    /// </summary>
    public Guid? WarehouseId { get; private set; }

    /// <summary>
    /// Gets the supplier of the best offer.
    /// </summary>
    public Guid? SupplierId { get; private set; }

    /// <summary>
    /// Gets the catalogue entry of the best offer.
    /// </summary>
    public Guid? SupplierCatalogId { get; private set; }

    /// <summary>
    /// Gets the description of the item.
    /// </summary>
    public string Description { get; } = CatalogText.Required(description, DescriptionMaxLength, nameof(description));

    /// <summary>
    /// Gets the quantity to buy.
    /// </summary>
    public decimal Quantity { get; } = quantity > 0m
        ? quantity
        : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The quantity must be greater than zero.");

    /// <summary>
    /// Gets the unit of measure.
    /// </summary>
    public string Uom { get; private set; } = DefaultUom;

    /// <summary>
    /// Gets the unit price of the best offer.
    /// </summary>
    public decimal? UnitPrice { get; private set; }

    /// <summary>
    /// Gets the day the goods are needed.
    /// </summary>
    public DateOnly? RequiredByDate { get; private set; }

    /// <summary>
    /// Gets the status (see <see cref="PurchaseSuggestionStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = PurchaseSuggestionStatuses.Open;

    /// <summary>
    /// Gets the purchase order the suggestion was converted to.
    /// </summary>
    public Guid? PurchaseOrderId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the suggestion still waits for a decision.
    /// </summary>
    public bool IsOpen => string.Equals(Status, PurchaseSuggestionStatuses.Open, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records where the demand comes from.
    /// </summary>
    /// <param name="sourceId">The record of the source.</param>
    /// <param name="stockItemId">The stock item to buy.</param>
    /// <param name="warehouseId">The warehouse that needs the item.</param>
    /// <param name="uom">The unit of measure.</param>
    /// <param name="requiredByDate">The day the goods are needed.</param>
    public void SetDemand(string? sourceId, Guid? stockItemId, Guid? warehouseId, string? uom, DateOnly? requiredByDate)
    {
        SourceId = CatalogText.Optional(sourceId, DescriptionMaxLength, nameof(sourceId));
        StockItemId = stockItemId;
        WarehouseId = warehouseId;
        Uom = string.IsNullOrWhiteSpace(uom) ? DefaultUom : CatalogText.Required(uom, CodeMaxLength, nameof(uom));
        RequiredByDate = requiredByDate;
    }

    /// <summary>
    /// Records the best offer found for the item.
    /// </summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="supplierCatalogId">The catalogue entry.</param>
    /// <param name="unitPrice">The unit price.</param>
    public void SetOffer(Guid? supplierId, Guid? supplierCatalogId, decimal? unitPrice)
    {
        SupplierId = supplierId;
        SupplierCatalogId = supplierCatalogId;
        UnitPrice = unitPrice;
    }

    /// <summary>
    /// Marks the suggestion as ordered.
    /// </summary>
    /// <param name="purchaseOrderId">The purchase order that was created.</param>
    /// <exception cref="BusinessRuleViolationException">The suggestion is not open.</exception>
    public void Convert(Guid purchaseOrderId)
    {
        RequireOpen();
        Status = PurchaseSuggestionStatuses.Converted;
        PurchaseOrderId = purchaseOrderId;
    }

    /// <summary>
    /// Discards the suggestion.
    /// </summary>
    /// <exception cref="BusinessRuleViolationException">The suggestion is not open.</exception>
    public void Dismiss()
    {
        RequireOpen();
        Status = PurchaseSuggestionStatuses.Dismissed;
    }

    private void RequireOpen()
    {
        if (!IsOpen)
        {
            throw new BusinessRuleViolationException(
                InvalidStatusCode,
                $"A purchase suggestion cannot leave the status {Status}.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = Status });
        }
    }
}
