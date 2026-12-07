// <copyright file="ILandedCostJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// Books the ledger entry of a posted landed cost (see <see cref="LandedCostJournalPoster"/>). The consumers depend on this abstraction.
/// </summary>
public interface ILandedCostJournalPoster
{
    /// <summary>
    /// Books the entry of a landed cost.
    /// </summary>
    /// <param name="cost">The landed cost being posted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or <see langword="null"/> when the cost has nothing to capitalise.</returns>
    public Task<Guid?> PostAsync(LandedCost cost, CancellationToken cancellationToken);
}
