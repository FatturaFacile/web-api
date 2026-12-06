// <copyright file="PayablesAgingSupplier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// What is owed to one supplier, by aging bucket.
/// </summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The name of the supplier.</param>
/// <param name="TaxId">The VAT number or fiscal code of the supplier.</param>
/// <param name="Buckets">The open invoices by bucket.</param>
/// <param name="TotalOpen">The open invoices.</param>
/// <param name="TotalOverdue">The overdue invoices.</param>
/// <param name="CreditNotes">The open credit notes.</param>
/// <param name="HeldTotal">The invoices in dispute or blocked.</param>
/// <param name="ItemsCount">The open items.</param>
/// <param name="Items">The detail lines.</param>
public sealed record PayablesAgingSupplier(
    Guid SupplierId,
    string? SupplierName,
    string? TaxId,
    IReadOnlyDictionary<string, decimal> Buckets,
    decimal TotalOpen,
    decimal TotalOverdue,
    decimal CreditNotes,
    decimal HeldTotal,
    int ItemsCount,
    IReadOnlyList<PayablesAgingLine> Items)
{
    /// <summary>
    /// Gets what is owed once the credit notes are subtracted.
    /// </summary>
    public decimal NetTotal => PayableAmounts.Subtract(TotalOpen, CreditNotes);
}
