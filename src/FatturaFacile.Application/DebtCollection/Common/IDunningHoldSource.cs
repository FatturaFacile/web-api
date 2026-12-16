// <copyright file="IDunningHoldSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>
/// Tells which customers and open items must be left out of the proposal: the active manual exclusions and the active payment plans.
/// The exclusions and payment plans are a later slice of the module; until then <see cref="NoDunningHolds"/> answers.
/// </summary>
public interface IDunningHoldSource
{
    /// <summary>Lists the holds in force, exclusions first, then payment plans.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The holds.</returns>
    public Task<IReadOnlyList<DunningHold>> ListAsync(CancellationToken cancellationToken);
}
