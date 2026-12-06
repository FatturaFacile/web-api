// <copyright file="ContactFinancialTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// The receivables figures of one or more contacts.
/// </summary>
/// <param name="InvoicesCount">The number of invoices issued.</param>
/// <param name="TotalInvoiced">The invoiced amount.</param>
/// <param name="TotalPaid">The collected amount.</param>
/// <param name="TotalOutstanding">The amount still to collect.</param>
/// <param name="TotalOverdue">The part of the outstanding amount past its due date.</param>
/// <param name="LastInvoiceDate">The date of the latest invoice.</param>
public sealed record ContactFinancialTotals(
    int InvoicesCount,
    [property: FixedScaleDecimal(2)] decimal TotalInvoiced,
    [property: FixedScaleDecimal(2)] decimal TotalPaid,
    [property: FixedScaleDecimal(2)] decimal TotalOutstanding,
    [property: FixedScaleDecimal(2)] decimal TotalOverdue,
    DateTime? LastInvoiceDate)
{
    /// <summary>
    /// Gets the totals of a contact without any invoice.
    /// </summary>
    public static ContactFinancialTotals Empty { get; } = new(InvoicesCount: 0, TotalInvoiced: 0m, TotalPaid: 0m, TotalOutstanding: 0m, TotalOverdue: 0m, LastInvoiceDate: null);
}
