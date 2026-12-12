// <copyright file="OpenBankingAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Finds the consents that can still be used and gives their access token in clear.</summary>
/// <param name="consents">The consents.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="clock">The clock.</param>
public sealed class OpenBankingAccess(IRepository<OpenBankingConsent> consents, ISecretProtector protector, IDateTimeProvider clock)
{
    /// <summary>Finds a consent.</summary>
    /// <param name="id">The consent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored consent.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The consent does not exist.</exception>
    public async Task<OpenBankingConsent> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await consents.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw OpenBankingErrors.ConsentNotFound();

    /// <summary>Checks that a consent can be used and gives its token.</summary>
    /// <param name="consent">The consent.</param>
    /// <returns>The token of the usable consent.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The consent is no longer active.</exception>
    public string TokenOf(OpenBankingConsent consent)
    {
        ArgumentNullException.ThrowIfNull(consent);
        return consent.IsActiveAt(clock.UtcNow) ? Reveal(consent) : throw OpenBankingErrors.ConsentInactive();
    }

    /// <summary>Gives the token of a consent, active or not.</summary>
    /// <param name="consent">The consent.</param>
    /// <returns>The access token, empty when none was stored.</returns>
    public string Reveal(OpenBankingConsent consent)
    {
        ArgumentNullException.ThrowIfNull(consent);
        return consent.AccessToken is { } stored ? protector.Unprotect(stored) : string.Empty;
    }
}
