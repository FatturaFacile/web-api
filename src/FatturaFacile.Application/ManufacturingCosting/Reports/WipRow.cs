// <copyright file="WipRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>The statutory valuation of an open order.</summary>
/// <param name="ProductionOrderId">The order.</param>
/// <param name="OrderNumber">The number.</param>
/// <param name="ItemCode">The item code.</param>
/// <param name="ItemName">The item.</param>
/// <param name="DepartmentCode">The department.</param>
/// <param name="Status">The order status.</param>
/// <param name="Amounts">The amounts.</param>
public sealed record WipRow(
    Guid ProductionOrderId,
    string OrderNumber,
    string ItemCode,
    string ItemName,
    string? DepartmentCode,
    string Status,
    WipAmounts Amounts);
