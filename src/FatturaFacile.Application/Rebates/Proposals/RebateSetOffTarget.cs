// <copyright file="RebateSetOffTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Finds the payable a rebate is set off against (Laravel "SettlementProposalService::assertSetOffTarget"): an invoice (not a credit note) of
/// the supplier of the agreement whose open balance covers the amount.
/// </summary>
/// <param name="invoices">The supplier invoices.</param>
public sealed class RebateSetOffTarget(IRepository<PassiveInvoice> invoices)
{
    /// <summary>Finds the supplier invoice and checks that its open balance covers the amount.</summary>
    /// <param name="agreement">The supplier agreement.</param>
    /// <param name="invoiceId">The invoice, or <see langword="null"/> when none was chosen.</param>
    /// <param name="gross">The rebate with VAT.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The invoice is missing, is not one of the supplier or does not cover the amount.</exception>
    public Task<PassiveInvoice> FindAsync(RebateAgreement agreement, Guid? invoiceId, decimal gross, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        return FindCoreAsync(agreement, invoiceId, gross, cancellationToken);
    }

    private async Task<PassiveInvoice> FindCoreAsync(RebateAgreement agreement, Guid? invoiceId, decimal gross, CancellationToken cancellationToken)
    {
        if (invoiceId is not { } id)
        {
            throw RebateErrors.SettlementInvoiceRequired();
        }

        var supplier = agreement.ContactId;
        var found = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        var invoice = found is { IsCreditNote: false } own && own.SupplierId == supplier ? own : throw RebateErrors.SettlementInvoiceNotFound();
        return invoice.OpenAmount < gross ? throw RebateErrors.SettlementInsufficientBalance(invoice.OpenAmount) : invoice;
    }
}
