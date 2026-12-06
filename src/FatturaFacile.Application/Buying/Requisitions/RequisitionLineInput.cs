// <copyright file="RequisitionLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// A requisition line of a request body; every field is nullable so that the validator can report a missing or mistyped one.
/// </summary>
/// <param name="ItemType">The item type ("catalog_item" or "free_text").</param>
/// <param name="CatalogItemId">The catalog item.</param>
/// <param name="SupplierCatalogId">The supplier catalog entry (legacy lines).</param>
/// <param name="SuggestedSupplierId">The suggested supplier (legacy lines).</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitOfMeasure">The unit of measure.</param>
/// <param name="EstimatedUnitPrice">The estimated unit price.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProjectId">The project.</param>
public sealed record RequisitionLineInput(
    string? ItemType,
    Guid? CatalogItemId,
    Guid? SupplierCatalogId,
    Guid? SuggestedSupplierId,
    string? Description,
    decimal? Quantity,
    string? UnitOfMeasure,
    decimal? EstimatedUnitPrice,
    Guid? CostCenterId,
    Guid? ProjectId);
