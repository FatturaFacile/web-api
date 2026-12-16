// <copyright file="FxExposureItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Exposure;

/// <summary>A foreign currency position of the company: a bank balance, a receivable, a payable or an order.</summary>
/// <param name="Currency">The currency.</param>
/// <param name="Date">The day the amount is due or delivered.</param>
/// <param name="Kind">The kind: bank, receivable, sales_order, payable or purchase_order.</param>
/// <param name="Amount">The amount; the kind gives the sign.</param>
public sealed record FxExposureItem(string Currency, DateOnly Date, string Kind, decimal Amount);
