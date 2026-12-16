// <copyright file="ScoreHistory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>Reads the stored scores of the customers.</summary>
/// <param name="scores">The scores.</param>
public sealed class ScoreHistory(IRepository<CreditScore> scores)
{
    /// <summary>Gets the latest score of a customer.</summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The score, or <see langword="null"/> when the customer was never scored.</returns>
    public async Task<CreditScore?> LatestAsync(Guid customerId, CancellationToken cancellationToken) =>
        (await scores.ListAsync(s => s.CustomerId == customerId, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(s => s.ScoredOn)
            .ThenByDescending(s => s.CreatedAt)
            .FirstOrDefault();

    /// <summary>Gets the latest score of every customer that was scored.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The latest score by customer.</returns>
    public async Task<IReadOnlyDictionary<Guid, CreditScore>> LatestByCustomerAsync(CancellationToken cancellationToken) =>
        (await scores.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .OrderBy(s => s.ScoredOn)
            .ThenBy(s => s.CreatedAt)
            .GroupBy(s => s.CustomerId)
            .ToDictionary(g => g.Key, g => g.Last());
}
