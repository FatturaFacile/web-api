// <copyright file="RequisitionLineDetails.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Buying.Requisitions;

/// <summary>
/// The item and pricing details of a requisition line.
/// </summary>
/// <param name="ItemType">The item type.</param>
/// <param name="CatalogItemId">The catalog item.</param>
/// <param name="SupplierCatalogId">The supplier catalog entry.</param>
/// <param name="SuggestedSupplierId">The suggested supplier.</param>
/// <param name="UnitOfMeasure">The unit of measure.</param>
/// <param name="UnitPrice">The estimated unit price.</param>
/// <param name="LineTotal">The estimated line total.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProjectId">The project.</param>
public sealed record RequisitionLineDetails(
    string ItemType,
    Guid? CatalogItemId,
    Guid? SupplierCatalogId,
    Guid? SuggestedSupplierId,
    string UnitOfMeasure,
    decimal UnitPrice,
    decimal LineTotal,
    Guid? CostCenterId,
    Guid? ProjectId);
