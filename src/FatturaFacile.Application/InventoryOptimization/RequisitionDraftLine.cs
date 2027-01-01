// <copyright file="RequisitionDraftLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The requisition draft line.</summary>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="SupplierId">The supplier id.</param>
public sealed record RequisitionDraftLine(string Description, decimal Quantity, decimal UnitPrice, Guid? SupplierId);
