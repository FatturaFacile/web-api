// <copyright file="ArubaTransmissionFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Finds the invoice transmissions of the company.</summary>
/// <param name="transmissions">The transmissions.</param>
public sealed class ArubaTransmissionFinder(IRepository<ArubaTransmission> transmissions)
{
    /// <summary>Finds a transmission of the company, optionally of one direction.</summary>
    /// <param name="id">The transmission.</param>
    /// <param name="direction">The direction it must have, or <see langword="null"/> for any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The transmission found.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The transmission does not exist in the company or has the other direction.</exception>
    public async Task<ArubaTransmission> RequireAsync(Guid id, string? direction, CancellationToken cancellationToken)
    {
        var transmission = await transmissions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return transmission is null || (direction is not null && !string.Equals(transmission.Direction, direction, StringComparison.Ordinal))
            ? throw ArubaErrors.TransmissionNotFound()
            : transmission;
    }
}
