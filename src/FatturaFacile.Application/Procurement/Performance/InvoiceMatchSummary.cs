// <copyright file="InvoiceMatchSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// The outcome of the three-way match of the invoices of a supplier in a period.
/// </summary>
/// <param name="Total">The invoices matched.</param>
/// <param name="Blocked">The invoices blocked by a discrepancy or waiting for a credit note.</param>
public sealed record InvoiceMatchSummary(int Total, int Blocked)
{
    /// <summary>
    /// Gets the summary of a supplier without matched invoices.
    /// </summary>
    public static InvoiceMatchSummary None { get; } = new(0, 0);
}
