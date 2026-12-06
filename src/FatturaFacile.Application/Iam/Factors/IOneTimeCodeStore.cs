// <copyright file="IOneTimeCodeStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Issues and redeems the short-lived one-time codes of the e-mail and SMS factors. Only a digest of a code is stored.
/// The default implementation is in memory (single node); replace it with a shared store for a multi-node deployment.
/// </summary>
public interface IOneTimeCodeStore
{
    /// <summary>
    /// Issues a new code for a user and purpose, replacing any previous one.
    /// </summary>
    /// <param name="userId">The account identifier.</param>
    /// <param name="purpose">The purpose, usually the method name.</param>
    /// <param name="lifetime">How long the code stays valid.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plain code to deliver.</returns>
    public Task<string> IssueAsync(Guid userId, string purpose, TimeSpan lifetime, CancellationToken cancellationToken);

    /// <summary>
    /// Redeems a code: a matching, unexpired code is consumed.
    /// </summary>
    /// <param name="userId">The account identifier.</param>
    /// <param name="purpose">The purpose.</param>
    /// <param name="code">The code typed by the user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the code matched.</returns>
    public Task<bool> ConsumeAsync(Guid userId, string purpose, string code, CancellationToken cancellationToken);
}
