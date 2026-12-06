// <copyright file="SrmOverdueOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// An overdue order of the SRM dashboard: the open order with the name of its supplier.
/// </summary>
/// <param name="PurchaseOrderId">The order.</param>
/// <param name="PoNumber">The number of the order.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Status">The status of the order.</param>
/// <param name="ExpectedDeliveryDate">The expected delivery day.</param>
/// <param name="Currency">The currency of the order.</param>
/// <param name="OpenValue">The value still to receive, with two decimals.</param>
/// <param name="IsOverdue">Always true for this list.</param>
/// <param name="SupplierName">The name of the supplier.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel response field by field.")]
public sealed record SrmOverdueOrderDto(
    Guid PurchaseOrderId,
    string? PoNumber,
    Guid SupplierId,
    string Status,
    DateOnly? ExpectedDeliveryDate,
    string Currency,
    string OpenValue,
    bool IsOverdue,
    string? SupplierName);
