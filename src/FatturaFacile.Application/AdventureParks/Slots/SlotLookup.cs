// <copyright file="SlotLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// Finds slots.
/// </summary>
/// <param name="slots">The slots.</param>
public sealed class SlotLookup(IRepository<SlotTemplate> slots)
{
    /// <summary>Gets a slot of the active tenant.</summary>
    /// <param name="id">The slot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked slot.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such slot.</exception>
    public async Task<SlotTemplate> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await slots.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AdventureParksErrors.Slot();

    /// <summary>Gets the slots of the active tenant by start time.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The slots.</returns>
    public async Task<IReadOnlyList<SlotTemplate>> AllAsync(CancellationToken cancellationToken)
    {
        var rows = await slots.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(s => s.StartTime, StringComparer.Ordinal).ThenBy(s => s.EndTime, StringComparer.Ordinal)];
    }
}
