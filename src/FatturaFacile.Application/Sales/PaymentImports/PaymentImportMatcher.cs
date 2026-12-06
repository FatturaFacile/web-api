// <copyright file="PaymentImportMatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// Finds the open invoice a bank credit pays (Laravel "ImportBankPayments::findInvoice"): the first open invoice (not paid,
/// not a proforma or a credit note) whose number appears in the remittance text or in the reference of the credit. The match
/// through the SCOR reference of the QR-bill data and the payment channels of other modules (eBill) belong to slices that
/// are not ported yet.
/// </summary>
/// <param name="invoices">The invoice repository.</param>
public sealed class PaymentImportMatcher(IRepository<Invoice> invoices)
{
    /// <summary>
    /// Finds the invoice a credit pays.
    /// </summary>
    /// <param name="credit">The credit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked invoice, or <see langword="null"/> when none matches.</returns>
    public Task<Invoice?> FindAsync(CamtCredit credit, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(credit);
        return FindCoreAsync(credit, cancellationToken);
    }

    private async Task<Invoice?> FindCoreAsync(CamtCredit credit, CancellationToken cancellationToken)
    {
        var text = $"{credit.RemittanceInfo} {credit.Reference}".Trim();
        if (text.Length == 0)
        {
            return null;
        }

        var open = await invoices.ListAsync(
            i => i.PaymentStatus != InvoiceStatuses.Paid && i.InvoiceType != InvoiceTypes.Proforma && i.InvoiceType != InvoiceTypes.CreditNote,
            cancellationToken).ConfigureAwait(false);
        var found = open
            .OrderBy(i => i.Date)
            .ThenBy(i => i.InvoiceNumber, StringComparer.Ordinal)
            .FirstOrDefault(i => text.Contains(i.InvoiceNumber, StringComparison.Ordinal));
        return found is null ? null : await invoices.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false);
    }
}
