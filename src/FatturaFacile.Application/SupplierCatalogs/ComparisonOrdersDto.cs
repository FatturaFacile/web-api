// <copyright file="ComparisonOrdersDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The purchase orders created.</summary>
/// <param name="PurchaseOrders">The purchase orders.</param>
public sealed record ComparisonOrdersDto(IReadOnlyList<ComparisonOrderDto> PurchaseOrders);
