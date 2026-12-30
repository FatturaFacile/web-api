// <copyright file="CustomsConsolidationStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Customs.Consolidations;

/// <summary>Finds the consolidations of the company.</summary>
/// <param name="consolidations">The consolidations.</param>
public sealed class CustomsConsolidationStore(IRepository<CustomsConsolidation> consolidations)
{
    /// <summary>Refuses a consolidation whose freight was already shared out.</summary>
    /// <param name="consolidation">The consolidation.</param>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The freight was already shared out.</exception>
    public static void EnsureOpen(CustomsConsolidation consolidation)
    {
        ArgumentNullException.ThrowIfNull(consolidation);
        if (consolidation.AllocatedAt is not null)
        {
            throw CustomsErrors.ConsolidationAllocated();
        }
    }

    /// <summary>Gets a tracked consolidation.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The consolidation.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The consolidation does not exist in the company.</exception>
    public async Task<CustomsConsolidation> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await consolidations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { IsDeleted: false } found
            ? found
            : throw CustomsErrors.ConsolidationNotFound();
}
