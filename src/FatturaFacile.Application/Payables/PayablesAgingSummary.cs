// <copyright file="PayablesAgingSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The totals of the payables aging.
/// </summary>
/// <param name="Buckets">The open invoices by bucket.</param>
/// <param name="TotalOpen">The open invoices.</param>
/// <param name="TotalOverdue">The overdue invoices.</param>
/// <param name="CreditNotes">The open credit notes.</param>
/// <param name="HeldTotal">The invoices in dispute or blocked.</param>
/// <param name="ItemsCount">The open items.</param>
/// <param name="SuppliersCount">The suppliers.</param>
public sealed record PayablesAgingSummary(
    IReadOnlyDictionary<string, decimal> Buckets,
    decimal TotalOpen,
    decimal TotalOverdue,
    decimal CreditNotes,
    decimal HeldTotal,
    int ItemsCount,
    int SuppliersCount)
{
    /// <summary>
    /// Gets what is owed once the credit notes are subtracted.
    /// </summary>
    public decimal NetTotal => PayableAmounts.Subtract(TotalOpen, CreditNotes);
}
