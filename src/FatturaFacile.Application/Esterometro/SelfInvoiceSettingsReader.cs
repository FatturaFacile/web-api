// <copyright file="SelfInvoiceSettingsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Reads the settings of the self-invoices of the company; a company that never saved them has none.</summary>
/// <param name="settings">The settings.</param>
public sealed class SelfInvoiceSettingsReader(IRepository<SelfInvoiceSetting> settings)
{
    /// <summary>Finds the settings of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings, or <see langword="null"/> when the company never saved them.</returns>
    public async Task<SelfInvoiceSetting?> FindAsync(CancellationToken cancellationToken)
    {
        var found = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return found.OrderBy(s => s.CreatedAt).ThenBy(s => s.Id).FirstOrDefault();
    }
}
