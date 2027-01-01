// <copyright file="ComparisonOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>A purchase order created from a comparison.</summary>
/// <param name="PurchaseOrderId">The purchase order id.</param>
/// <param name="PoNumber">The po number.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="SupplierName">The supplier name.</param>
/// <param name="Currency">The currency.</param>
/// <param name="LinesCount">The lines count.</param>
/// <param name="ProductIds">The product ids.</param>
public sealed record ComparisonOrderDto(Guid PurchaseOrderId, string PoNumber, Guid SupplierId, string? SupplierName, string Currency, int LinesCount, IReadOnlyList<Guid> ProductIds);
