// <copyright file="RecoveryCodeFactorVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.TwoFactor;

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Verifies (and burns) a single-use recovery code.
/// </summary>
/// <param name="twoFactor">The second factor gateway.</param>
public sealed class RecoveryCodeFactorVerifier(ITwoFactorGateway twoFactor) : IFactorVerifier
{
    /// <inheritdoc/>
    public string Method => FactorMethods.Recovery;

    /// <inheritdoc/>
    public Task<bool> VerifyAsync(Guid userId, string secret, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(secret);
        return twoFactor.VerifyAsync(userId, code: null, secret, cancellationToken);
    }
}
