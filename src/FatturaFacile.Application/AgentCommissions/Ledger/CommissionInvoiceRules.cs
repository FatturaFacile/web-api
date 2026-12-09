// <copyright file="CommissionInvoiceRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// Which invoices the commission ledger looks at (Laravel "CommissionAccrualService": the counted types, the void statuses and the
/// draft placeholder number).
/// </summary>
public static class CommissionInvoiceRules
{
    /// <summary>The placeholder number of a draft.</summary>
    public const string DraftNumberPrefix = "DRAFT-";

    /// <summary>Gets the types that accrue commission; a credit note only corrects the invoice it credits.</summary>
    public static IReadOnlyList<string> CountedTypes { get; } = [InvoiceTypes.Standard, InvoiceTypes.SdiElectronic, InvoiceTypes.ChQrBill];

    /// <summary>Gets the statuses of a void invoice.</summary>
    public static IReadOnlyList<string> VoidStatuses { get; } = ["cancelled", "void"];

    /// <summary>Tells whether an invoice is void.</summary>
    /// <param name="invoice">The invoice.</param>
    /// <returns><see langword="true"/> when the status is cancelled or void.</returns>
    public static bool IsVoid(Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return VoidStatuses.Contains(invoice.Status, StringComparer.Ordinal);
    }

    /// <summary>Tells whether an invoice was issued: a draft that still holds its placeholder number was not.</summary>
    /// <param name="invoice">The invoice.</param>
    /// <returns><see langword="true"/> when the invoice is issued.</returns>
    public static bool IsIssued(Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return !(string.Equals(invoice.Status, InvoiceStatuses.Draft, StringComparison.Ordinal)
            && invoice.InvoiceNumber.StartsWith(DraftNumberPrefix, StringComparison.Ordinal));
    }
}
