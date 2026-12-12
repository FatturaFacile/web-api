// <copyright file="LoadUnitFamily.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// The units nested below a load unit, at any depth.
/// </summary>
/// <param name="units">The load units.</param>
public sealed class LoadUnitFamily(IRepository<LoadUnit> units)
{
    /// <summary>Gets the identifiers of a unit and of every unit nested below it.</summary>
    /// <param name="rootId">The unit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifiers, the unit first.</returns>
    public async Task<IReadOnlyList<Guid>> IdsAsync(Guid rootId, CancellationToken cancellationToken)
    {
        var family = new List<Guid> { rootId };
        List<Guid> frontier = [rootId];
        while (frontier.Count > 0)
        {
            var parents = frontier;
            var children = await units.ListAsync(u => u.ParentLoadUnitId != null && parents.Contains(u.ParentLoadUnitId.Value), cancellationToken).ConfigureAwait(false);
            frontier = [.. children.Select(c => c.Id).Where(id => !family.Contains(id))];
            family.AddRange(frontier);
        }

        return family;
    }
}
