// <copyright file="ToleranceWarningDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// The warning of a line whose delivery is outside the tolerance (stored with the receipt).
/// </summary>
/// <param name="PurchaseOrderLineId">The purchase order line.</param>
/// <param name="LineNumber">The line number.</param>
/// <param name="Status">The tolerance status.</param>
/// <param name="VariancePct">The variance in percent (2 decimals).</param>
/// <param name="AllowedPct">The tolerance that applied in percent (2 decimals).</param>
public sealed record ToleranceWarningDto(Guid PurchaseOrderLineId, int LineNumber, string Status, decimal VariancePct, decimal AllowedPct);
