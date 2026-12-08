// <copyright file="EbillTransmissionStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// The look-ups of transmissions shared by the handlers.
/// </summary>
/// <param name="transmissions">The transmissions.</param>
public sealed class EbillTransmissionStore(IRepository<EbillTransmission> transmissions)
{
    /// <summary>
    /// Gets a tracked transmission.
    /// </summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The transmission.</returns>
    /// <exception cref="EntityNotFoundException">It does not exist.</exception>
    public async Task<EbillTransmission> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var transmission = await transmissions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return transmission is { IsDeleted: false } ? transmission : throw EntityNotFoundException.For(nameof(EbillTransmission), id);
    }

    /// <summary>
    /// Stages a new transmission.
    /// </summary>
    /// <param name="transmission">The transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when it is staged.</returns>
    public Task AddAsync(EbillTransmission transmission, CancellationToken cancellationToken) =>
        transmissions.AddAsync(transmission, cancellationToken);

    /// <summary>
    /// Determines whether the invoice has a live transmission.
    /// </summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="exceptId">A transmission to leave out.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when one is neither rejected, failed nor cancelled.</returns>
    public async Task<bool> HasActiveAsync(Guid invoiceId, Guid? exceptId, CancellationToken cancellationToken)
    {
        var all = await transmissions.ListAsync(t => t.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false);
        return all.Any(t => t.Id != exceptId && EbillTransmissionStatuses.IsActive(t.Status));
    }
}
