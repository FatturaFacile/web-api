// <copyright file="ITravelExpenseSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>
/// Reads the expenses of the expenses feature that travel expense links to a trip. The expense stays where it is (its own
/// approval, attachments and accounting export); the trip only references it by identifier.
/// </summary>
public interface ITravelExpenseSource
{
    /// <summary>Finds an expense of the current company.</summary>
    /// <param name="expenseId">The expense.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The expense, or null when the company has none with that identifier.</returns>
    public Task<TravelExpenseInfo?> FindAsync(Guid expenseId, CancellationToken cancellationToken);

    /// <summary>Reads the expenses of the current company with the given identifiers.</summary>
    /// <param name="expenseIds">The expenses.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The expenses found.</returns>
    public Task<IReadOnlyList<TravelExpenseInfo>> ListAsync(IReadOnlyCollection<Guid> expenseIds, CancellationToken cancellationToken);
}
