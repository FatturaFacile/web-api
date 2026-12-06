// <copyright file="EmailFactorVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Verifies an e-mailed one-time code.
/// </summary>
/// <param name="codes">The one-time code store.</param>
public sealed class EmailFactorVerifier(IOneTimeCodeStore codes) : IFactorVerifier
{
    /// <inheritdoc/>
    public string Method => FactorMethods.Email;

    /// <inheritdoc/>
    public Task<bool> VerifyAsync(Guid userId, string secret, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(secret);
        return codes.ConsumeAsync(userId, FactorMethods.Email, secret, cancellationToken);
    }
}
