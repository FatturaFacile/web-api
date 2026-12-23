// <copyright file="SelfInvoiceFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Finds a self-invoice of the company.</summary>
/// <param name="invoices">The self-invoices.</param>
public sealed class SelfInvoiceFinder(IRepository<SelfInvoice> invoices)
{
    /// <summary>Loads a self-invoice, tracked.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The self-invoice.</returns>
    /// <exception cref="EntityNotFoundException">The self-invoice does not exist in the company.</exception>
    public async Task<SelfInvoice> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EsterometroErrors.SelfInvoiceNotFound();
}
