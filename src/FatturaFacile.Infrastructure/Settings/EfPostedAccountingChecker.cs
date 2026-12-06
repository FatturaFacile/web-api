// <copyright file="EfPostedAccountingChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Settings.TenantSettings;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Infrastructure.Settings;

/// <summary>
/// Tells whether the active tenant has posted accounting data: an invoice, a passive invoice or a journal entry. Once it has, the
/// country of the tenant is locked.
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="passiveInvoices">The passive invoice repository.</param>
/// <param name="journals">The journal repository.</param>
public sealed class EfPostedAccountingChecker(IRepository<Invoice> invoices, IRepository<PassiveInvoice> passiveInvoices, IRepository<JournalEntry> journals)
    : IPostedAccountingChecker
{
    /// <inheritdoc/>
    public async Task<bool> HasPostedAccountingDataAsync(CancellationToken cancellationToken) =>
        await invoices.AnyAsync(_ => true, cancellationToken).ConfigureAwait(false)
        || await passiveInvoices.AnyAsync(_ => true, cancellationToken).ConfigureAwait(false)
        || await journals.AnyAsync(_ => true, cancellationToken).ConfigureAwait(false);
}
