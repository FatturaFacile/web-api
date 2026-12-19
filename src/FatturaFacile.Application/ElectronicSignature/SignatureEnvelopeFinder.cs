// <copyright file="SignatureEnvelopeFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Finds the envelopes of the company.</summary>
/// <param name="envelopes">The envelopes.</param>
public sealed class SignatureEnvelopeFinder(IRepository<SignatureEnvelope> envelopes)
{
    /// <summary>Finds an envelope of the company.</summary>
    /// <param name="id">The identifier of the envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The envelope.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The envelope does not exist or belongs to another company.</exception>
    public async Task<SignatureEnvelope> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await envelopes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SignatureErrors.EnvelopeNotFound();
}
