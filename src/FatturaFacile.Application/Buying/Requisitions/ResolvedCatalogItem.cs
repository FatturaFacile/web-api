// <copyright file="ResolvedCatalogItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// A catalog item resolved for a requisition line.
/// </summary>
/// <param name="SupplierCatalogId">The supplier catalog entry, if the item is one.</param>
/// <param name="SuggestedSupplierId">The supplier of the catalog entry.</param>
/// <param name="Description">The description, if known.</param>
/// <param name="UnitOfMeasure">The unit of measure.</param>
/// <param name="EstimatedUnitPrice">The estimated unit price.</param>
public sealed record ResolvedCatalogItem(Guid? SupplierCatalogId, Guid? SuggestedSupplierId, string? Description, string UnitOfMeasure, decimal EstimatedUnitPrice);
