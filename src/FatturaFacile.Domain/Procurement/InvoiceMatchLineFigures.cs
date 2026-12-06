// <copyright file="InvoiceMatchLineFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The quantities and amounts of a line of a matching run.
/// </summary>
/// <param name="ReceiptRequired">Whether the goods have to be received before they are billed.</param>
/// <param name="OrderedQuantity">The quantity ordered (less the cancelled one).</param>
/// <param name="ReceivedQuantity">The quantity received (accepted less returned).</param>
/// <param name="PreviouslyInvoicedQuantity">The quantity billed by the earlier invoices.</param>
/// <param name="InvoicedQuantity">The quantity of the invoice line.</param>
/// <param name="OrderedUnitPrice">The order price in the currency of the invoice.</param>
/// <param name="InvoicedUnitPrice">The price actually invoiced.</param>
/// <param name="QuantityVariance">The invoiced quantity above the billable one.</param>
/// <param name="PriceVariance">The invoiced price less the ordered price.</param>
/// <param name="PriceVariancePercent">The price variance as a percentage of the ordered price.</param>
/// <param name="AmountVariance">The price variance times the invoiced quantity.</param>
/// <param name="AllowedQuantityVariance">The quantity variance the tolerance allows.</param>
/// <param name="AllowedAmountVariance">The amount variance the tolerance allows.</param>
/// <param name="GrIrAmount">The accrual the line clears.</param>
public sealed record InvoiceMatchLineFigures(
    bool ReceiptRequired,
    decimal OrderedQuantity,
    decimal ReceivedQuantity,
    decimal PreviouslyInvoicedQuantity,
    decimal InvoicedQuantity,
    decimal OrderedUnitPrice,
    decimal InvoicedUnitPrice,
    decimal QuantityVariance,
    decimal PriceVariance,
    decimal PriceVariancePercent,
    decimal AmountVariance,
    decimal AllowedQuantityVariance,
    decimal AllowedAmountVariance,
    decimal GrIrAmount);
