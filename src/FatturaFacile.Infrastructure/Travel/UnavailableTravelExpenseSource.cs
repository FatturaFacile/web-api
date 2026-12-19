// <copyright file="UnavailableTravelExpenseSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Travel;

namespace FatturaFacile.Infrastructure.Travel;

/// <summary>
/// <see cref="ITravelExpenseSource"/> while the expenses feature is not migrated: the company has no expense, so none can be linked
/// to a trip and a trip lists none. The registration is replaced when the expenses module arrives.
/// </summary>
public sealed class UnavailableTravelExpenseSource : ITravelExpenseSource
{
    /// <inheritdoc/>
    public Task<TravelExpenseInfo?> FindAsync(Guid expenseId, CancellationToken cancellationToken) =>
        Task.FromResult<TravelExpenseInfo?>(null);

    /// <inheritdoc/>
    public Task<IReadOnlyList<TravelExpenseInfo>> ListAsync(IReadOnlyCollection<Guid> expenseIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<TravelExpenseInfo>>([]);
}
