// <copyright file="UnavailablePushChallengeGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Factors;

namespace FatturaFacile.Infrastructure.Iam.Challenge;

/// <summary>
/// Default <see cref="IPushChallengeGateway"/>: no push transport is registered, so no request is ever approved.
/// </summary>
public sealed class UnavailablePushChallengeGateway : IPushChallengeGateway
{
    /// <inheritdoc/>
    public Task<bool> IsApprovedAsync(Guid userId, Guid requestId, CancellationToken cancellationToken) => Task.FromResult(false);
}
