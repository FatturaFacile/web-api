// <copyright file="DunningDefaultKeeper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>Keeps one default dunning strategy per company.</summary>
/// <param name="strategies">The strategies.</param>
public sealed class DunningDefaultKeeper(IRepository<CreditDunningStrategy> strategies)
{
    /// <summary>Takes the default mark away from every strategy but one.</summary>
    /// <param name="exceptId">The strategy that keeps its mark, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the marks are changed, before they are saved.</returns>
    public async Task ClearAsync(Guid? exceptId, CancellationToken cancellationToken)
    {
        foreach (var other in await strategies.ListAsync(s => s.IsDefault && s.Id != exceptId, cancellationToken).ConfigureAwait(false))
        {
            other.IsDefault = false;
            strategies.Update(other);
        }
    }
}
