// <copyright file="IPostedAccountingChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Settings.TenantSettings;

/// <summary>
/// Tells whether the active tenant already has posted accounting data (invoices, passive invoices or journal entries):
/// from then on its country is locked. The "general-ledger" and invoicing features provide the real implementation.
/// </summary>
public interface IPostedAccountingChecker
{
    /// <summary>
    /// Determines whether the active tenant has at least one invoice, passive invoice or journal entry.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when posted accounting data exists.</returns>
    public Task<bool> HasPostedAccountingDataAsync(CancellationToken cancellationToken);
}
