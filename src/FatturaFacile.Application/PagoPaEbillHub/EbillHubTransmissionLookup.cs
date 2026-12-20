// <copyright file="EbillHubTransmissionLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Finds the transmissions that a biller profile of the hub sends; those of Swiss eBill are not the hub's.</summary>
/// <param name="transmissions">The transmissions.</param>
public sealed class EbillHubTransmissionLookup(IRepository<EbillTransmission> transmissions)
{
    /// <summary>Gets a tracked transmission of the hub.</summary>
    /// <param name="id">The transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked transmission.</returns>
    /// <exception cref="EntityNotFoundException">There is none, or a biller profile does not send it.</exception>
    public Task<EbillTransmission> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    private async Task<EbillTransmission> RequireCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var transmission = await transmissions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return transmission is { IsDeleted: false, BillerProfileId: not null }
            ? transmission
            : throw EntityNotFoundException.For(nameof(EbillTransmission), id);
    }
}
