// <copyright file="RequisitionLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// A requisition line as the API shows it.
/// </summary>
/// <param name="Id">The line identifier.</param>
/// <param name="PurchaseRequisitionId">The requisition.</param>
/// <param name="LineNumber">The position.</param>
/// <param name="ItemType">The item type.</param>
/// <param name="CatalogItemId">The catalog item.</param>
/// <param name="SupplierCatalogId">The supplier catalog entry.</param>
/// <param name="SuggestedSupplierId">The suggested supplier.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The requested quantity.</param>
/// <param name="UnitOfMeasure">The unit of measure.</param>
/// <param name="EstimatedUnitPrice">The estimated unit price.</param>
/// <param name="EstimatedLineTotal">The estimated line total.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProjectId">The project.</param>
/// <param name="ConvertedQuantity">The converted quantity.</param>
/// <param name="RemainingConvertibleQuantity">The quantity still convertible.</param>
/// <param name="ConversionStatus">The conversion status.</param>
/// <param name="QuantityQuoted">The quantity locked by RFQs.</param>
/// <param name="QuantityOrdered">The ordered quantity.</param>
/// <param name="SourcingStatus">The sourcing status.</param>
/// <param name="CreatedAt">The creation instant.</param>
/// <param name="UpdatedAt">The last update instant.</param>
public sealed record RequisitionLineDto(
    Guid Id,
    Guid PurchaseRequisitionId,
    int LineNumber,
    string ItemType,
    Guid? CatalogItemId,
    Guid? SupplierCatalogId,
    Guid? SuggestedSupplierId,
    string Description,
    decimal Quantity,
    string UnitOfMeasure,
    decimal EstimatedUnitPrice,
    decimal EstimatedLineTotal,
    Guid? CostCenterId,
    Guid? ProjectId,
    decimal ConvertedQuantity,
    decimal RemainingConvertibleQuantity,
    string ConversionStatus,
    decimal QuantityQuoted,
    decimal QuantityOrdered,
    string SourcingStatus,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>Gets the code of the cost center of the line.</summary>
    public string? CostCenterCode { get; init; }

    /// <summary>Gets the name of the cost center of the line.</summary>
    public string? CostCenterName { get; init; }

    /// <summary>Gets the name of the project of the line.</summary>
    public string? ProjectName { get; init; }
}
