// <copyright file="GrIrAccrualLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// The goods received not invoiced of an order line, valued at the order price.
/// </summary>
/// <param name="Item">The quantities the accrual comes from.</param>
/// <param name="ExchangeRate">The exchange rate used (one when the order has none).</param>
/// <param name="OpenQuantity">The quantity received (net of returns) and not invoiced.</param>
/// <param name="OverInvoicedQuantity">The quantity invoiced beyond the goods received.</param>
/// <param name="Amount">The accrued amount in the order currency.</param>
/// <param name="AmountBase">The accrued amount in the accounting currency.</param>
public sealed record GrIrAccrualLine(GrIrOpenItem Item, decimal ExchangeRate, decimal OpenQuantity, decimal OverInvoicedQuantity, decimal Amount, decimal AmountBase);
