// <copyright file="IPushChallengeGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Reads the decision of a push approval request. The default implementation never approves because no push
/// transport is registered.
/// </summary>
public interface IPushChallengeGateway
{
    /// <summary>
    /// Determines whether the user approved the push request.
    /// </summary>
    /// <param name="userId">The account identifier.</param>
    /// <param name="requestId">The push request identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the request was approved by the user.</returns>
    public Task<bool> IsApprovedAsync(Guid userId, Guid requestId, CancellationToken cancellationToken);
}
