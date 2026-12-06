// <copyright file="InvoiceMatchFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The totals of a matching run.
/// </summary>
/// <param name="OrderedTotal">The value of the order lines the invoice touched.</param>
/// <param name="ReceivedTotal">The value of the goods received on them.</param>
/// <param name="InvoicedTotal">The net total of the invoice.</param>
/// <param name="VarianceAmount">The variance between invoice and order.</param>
/// <param name="VariancePercent">The variance as a percentage of the invoice (clamped to +-999.99).</param>
/// <param name="GrIrAmount">The accrual the invoice clears.</param>
/// <param name="PriceVarianceAmount">The part of the invoice that is not an accrual.</param>
/// <param name="LineCount">The number of lines compared.</param>
/// <param name="DiscrepancyCount">The number of discrepant lines.</param>
/// <param name="Currency">The currency of the invoice.</param>
public sealed record InvoiceMatchFigures(
    decimal OrderedTotal,
    decimal ReceivedTotal,
    decimal InvoicedTotal,
    decimal VarianceAmount,
    decimal VariancePercent,
    decimal GrIrAmount,
    decimal PriceVarianceAmount,
    int LineCount,
    int DiscrepancyCount,
    string? Currency);
