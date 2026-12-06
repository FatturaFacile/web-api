// <copyright file="TotpFactorVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.TwoFactor;

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Verifies an authenticator app code.
/// </summary>
/// <param name="twoFactor">The second factor gateway.</param>
public sealed class TotpFactorVerifier(ITwoFactorGateway twoFactor) : IFactorVerifier
{
    /// <inheritdoc/>
    public string Method => FactorMethods.Totp;

    /// <inheritdoc/>
    public Task<bool> VerifyAsync(Guid userId, string secret, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(secret);
        return twoFactor.VerifyAsync(userId, secret, recoveryCode: null, cancellationToken);
    }
}
