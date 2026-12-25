// <copyright file="RecipientRecords.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Reads the recipients of the company and what was posted for them.</summary>
/// <param name="profiles">The recipients.</param>
/// <param name="settlements">The settlements.</param>
public sealed class RecipientRecords(IRepository<RecipientProfile> profiles, IRepository<RecipientSettlement> settlements)
{
    /// <summary>Gets a recipient.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recipient.</returns>
    /// <exception cref="EntityNotFoundException">The recipient does not exist.</exception>
    public async Task<RecipientProfile> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await profiles.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw WithholdingRecipientErrors.RecipientNotFound();

    /// <summary>Tells whether compensations were posted for a recipient.</summary>
    /// <param name="id">The recipient.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when some were.</returns>
    public Task<bool> HasSettlementsAsync(Guid id, CancellationToken cancellationToken) =>
        settlements.AnyAsync(s => s.RecipientProfileId == id, cancellationToken);

    /// <summary>Gets the posted compensations of a recipient in a tax year.</summary>
    /// <param name="id">The recipient.</param>
    /// <param name="taxYear">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settlements.</returns>
    public Task<IReadOnlyList<RecipientSettlement>> PostedAsync(Guid id, int taxYear, CancellationToken cancellationToken) =>
        settlements.ListAsync(s => s.RecipientProfileId == id && s.TaxYear == taxYear && s.Status == RecipientSettlementStatuses.Posted, cancellationToken);
}
