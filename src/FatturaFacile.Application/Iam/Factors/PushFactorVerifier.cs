// <copyright file="PushFactorVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Verifies a push approval through <see cref="IPushChallengeGateway"/>.
/// </summary>
/// <param name="gateway">The push gateway.</param>
public sealed class PushFactorVerifier(IPushChallengeGateway gateway) : IFactorVerifier
{
    /// <inheritdoc/>
    public string Method => FactorMethods.Push;

    /// <inheritdoc/>
    public Task<bool> VerifyAsync(Guid userId, string secret, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(secret);
        return Guid.TryParse(secret, CultureInfo.InvariantCulture, out var requestId)
            ? gateway.IsApprovedAsync(userId, requestId, cancellationToken)
            : Task.FromResult(false);
    }
}
