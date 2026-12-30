// <copyright file="PosReceiptTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The totals of a receipt.</summary>
/// <param name="SubtotalNet">Without VAT.</param>
/// <param name="TotalVat">The VAT.</param>
/// <param name="TotalGross">With VAT.</param>
/// <param name="PayableTotal">With the cash rounding.</param>
public sealed record PosReceiptTotalsDto(decimal SubtotalNet, decimal TotalVat, decimal TotalGross, decimal PayableTotal);
