// <copyright file="EarlyPaymentDiscount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// The early-payment discount of a computed payment schedule.
/// </summary>
/// <param name="Percent">The discount percentage.</param>
/// <param name="Days">The days after the base date within which the discount applies.</param>
/// <param name="Deadline">The last date on which the discount applies.</param>
/// <param name="Amount">The discount amount on the whole total, rounded to two decimals.</param>
public sealed record EarlyPaymentDiscount(decimal Percent, int Days, DateOnly Deadline, decimal Amount);
