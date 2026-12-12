// <copyright file="RefurbishedItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// A refurbished or B-stock unit made of a graded return: its devalued cost, its reconditioning work order and the B-stock product it
/// sells as (table "returns_refurbished_items"; Laravel "RefurbishedItem").
/// </summary>
/// <param name="refurbishedSku">The SKU of the unit.</param>
/// <param name="originalProductId">The product the unit was made of.</param>
/// <param name="grade">The grade.</param>
/// <param name="quantity">The quantity.</param>
public sealed class RefurbishedItem(string refurbishedSku, Guid originalProductId, string grade, decimal quantity) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the SKU of the unit.</summary>
    public const int SkuMaxLength = 80;

    /// <summary>The maximum length of a serial or lot number.</summary>
    public const int IdentifierMaxLength = 100;

    /// <summary>The maximum length of the grade.</summary>
    public const int GradeMaxLength = 20;

    /// <summary>The maximum length of the notes.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>The largest cost or price.</summary>
    public const decimal MaxAmount = 99_999_999_999m;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the SKU of the unit.</summary>
    public string RefurbishedSku { get; } = CatalogText.Required(refurbishedSku, SkuMaxLength, nameof(refurbishedSku));

    /// <summary>Gets the product the unit was made of.</summary>
    public Guid OriginalProductId { get; } = originalProductId;

    /// <summary>Gets the B-stock product the unit sells as.</summary>
    public Guid? RefurbishedProductId { get; private set; }

    /// <summary>Gets the inspection that graded the unit.</summary>
    public Guid? ReturnGradingInspectionId { get; private set; }

    /// <summary>Gets the customer return the unit came back with.</summary>
    public Guid? CustomerReturnId { get; private set; }

    /// <summary>Gets the return authorisation the unit came back with.</summary>
    public Guid? RmaId { get; private set; }

    /// <summary>Gets the grade.</summary>
    public string Grade { get; } = CatalogText.Required(grade, GradeMaxLength, nameof(grade));

    /// <summary>Gets the serial number.</summary>
    public string? SerialNumber { get; private set; }

    /// <summary>Gets the lot number.</summary>
    public string? LotNumber { get; private set; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; } = quantity > 0 ? quantity : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The quantity must be greater than zero.");

    /// <summary>Gets the unit cost before the devaluation.</summary>
    public decimal OriginalCost { get; private set; }

    /// <summary>Gets the devaluation, in percent.</summary>
    public decimal DevaluationPercent { get; private set; }

    /// <summary>Gets the cost of the reconditioning.</summary>
    public decimal RefurbishmentCost { get; private set; }

    /// <summary>Gets the unit cost after the devaluation and the reconditioning.</summary>
    public decimal NewUnitCost { get; private set; }

    /// <summary>Gets the sale price suggested for the unit.</summary>
    public decimal SuggestedSalePrice { get; private set; }

    /// <summary>Gets the warehouse the unit is in.</summary>
    public Guid? WarehouseId { get; private set; }

    /// <summary>Gets the status of the reconditioning work order (see <see cref="RefurbishedWorkOrderStatuses"/>).</summary>
    public string WorkOrderStatus { get; private set; } = RefurbishedWorkOrderStatuses.Completed;

    /// <summary>Gets the steps of the reconditioning work order, as JSON.</summary>
    public string? WorkOrderStepsJson { get; private set; }

    /// <summary>Gets the stock movement that brought the unit into the warehouse.</summary>
    public Guid? StockMovementId { get; private set; }

    /// <summary>Gets a value indicating whether the unit can be sold or shipped.</summary>
    public bool IsAvailable { get; private set; } = true;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the documents the unit came back with and the B-stock product.
    /// </summary>
    /// <param name="refurbishedProductId">The B-stock product.</param>
    /// <param name="customerReturnId">The customer return.</param>
    /// <param name="rmaId">The return authorisation.</param>
    public void SetSources(Guid? refurbishedProductId, Guid? customerReturnId, Guid? rmaId)
    {
        RefurbishedProductId = refurbishedProductId;
        CustomerReturnId = customerReturnId;
        RmaId = rmaId;
    }

    /// <summary>
    /// Sets the unit and the notes.
    /// </summary>
    /// <param name="serialNumber">The serial number.</param>
    /// <param name="lotNumber">The lot number.</param>
    /// <param name="notes">The notes.</param>
    public void Describe(string? serialNumber, string? lotNumber, string? notes)
    {
        SerialNumber = CatalogText.Optional(serialNumber, IdentifierMaxLength, nameof(serialNumber));
        LotNumber = CatalogText.Optional(lotNumber, IdentifierMaxLength, nameof(lotNumber));
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }

    /// <summary>
    /// Sets the costs and the suggested price.
    /// </summary>
    /// <param name="originalCost">The unit cost before the devaluation.</param>
    /// <param name="devaluationPercent">The devaluation, in percent.</param>
    /// <param name="refurbishmentCost">The cost of the reconditioning.</param>
    /// <param name="newUnitCost">The unit cost after the devaluation and the reconditioning.</param>
    /// <param name="suggestedSalePrice">The suggested sale price.</param>
    /// <exception cref="ArgumentOutOfRangeException">An amount is negative or too large.</exception>
    public void SetCosts(decimal originalCost, decimal devaluationPercent, decimal refurbishmentCost, decimal newUnitCost, decimal suggestedSalePrice)
    {
        CheckAmount(originalCost, nameof(originalCost));
        CheckAmount(refurbishmentCost, nameof(refurbishmentCost));
        CheckAmount(newUnitCost, nameof(newUnitCost));
        CheckAmount(suggestedSalePrice, nameof(suggestedSalePrice));
        ArgumentOutOfRangeException.ThrowIfNegative(devaluationPercent);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(devaluationPercent, 100m);
        OriginalCost = originalCost;
        DevaluationPercent = devaluationPercent;
        RefurbishmentCost = refurbishmentCost;
        NewUnitCost = newUnitCost;
        SuggestedSalePrice = suggestedSalePrice;
    }

    /// <summary>
    /// Sets the reconditioning work order.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <param name="stepsJson">The steps, as JSON.</param>
    /// <exception cref="ArgumentOutOfRangeException">The status is unknown.</exception>
    public void SetWorkOrder(string status, string? stepsJson)
    {
        WorkOrderStatus = RefurbishedWorkOrderStatuses.All.Contains(status, StringComparer.Ordinal)
            ? status
            : throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown work order status.");
        WorkOrderStepsJson = stepsJson;
    }

    /// <summary>
    /// Sets where the unit is and the inspection that graded it.
    /// </summary>
    /// <param name="inspectionId">The inspection.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="stockMovementId">The stock movement that brought the unit in.</param>
    public void Place(Guid? inspectionId, Guid? warehouseId, Guid? stockMovementId)
    {
        ReturnGradingInspectionId = inspectionId;
        WarehouseId = warehouseId;
        StockMovementId = stockMovementId;
    }

    /// <summary>
    /// Sets whether the unit can be sold or shipped.
    /// </summary>
    /// <param name="isAvailable">Whether the unit is available.</param>
    public void SetAvailable(bool isAvailable) => IsAvailable = isAvailable;

    /// <summary>
    /// Replaces the notes.
    /// </summary>
    /// <param name="notes">The notes.</param>
    public void SetNotes(string? notes) => Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));

    private static void CheckAmount(decimal value, string name)
    {
        if (value is < 0 or > MaxAmount)
        {
            throw new ArgumentOutOfRangeException(name, value, "The amount must be between zero and the maximum amount.");
        }
    }
}
