// <copyright file="CreditEvaluation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The outcome of the evaluation of the credit of a customer.
/// </summary>
/// <param name="UsedCredit">The open receivables.</param>
/// <param name="PendingOrders">The committed, not yet invoiced orders.</param>
/// <param name="TotalExposure">The sum of both.</param>
/// <param name="OverdueAmount">The overdue amount.</param>
/// <param name="OverdueCount">The number of overdue invoices.</param>
/// <param name="MaxOverdueDays">The days of the oldest overdue invoice.</param>
/// <param name="Status">The credit standing (see <see cref="CreditStatuses"/>).</param>
/// <param name="Risk">The risk rating (see <see cref="CreditStatuses"/>).</param>
/// <param name="Hold">Whether the customer goes on hold.</param>
/// <param name="HoldReason">The reason of the hold.</param>
public sealed record CreditEvaluation(
    decimal UsedCredit,
    decimal PendingOrders,
    decimal TotalExposure,
    decimal OverdueAmount,
    int OverdueCount,
    int MaxOverdueDays,
    string Status,
    string Risk,
    bool Hold,
    string? HoldReason);
