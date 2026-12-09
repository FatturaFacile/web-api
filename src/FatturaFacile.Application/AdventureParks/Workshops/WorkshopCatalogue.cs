// <copyright file="WorkshopCatalogue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AdventureParks.Workshops;

/// <summary>
/// The catalogue of a company: the standard workshops, each replaced by the own row of the same code.
/// </summary>
/// <param name="workshops">The workshops.</param>
public sealed class WorkshopCatalogue(IRepository<EducationalWorkshop> workshops)
{
    /// <summary>Gets the workshops of the active tenant by code.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The workshops.</returns>
    public async Task<IReadOnlyList<EducationalWorkshop>> AllAsync(CancellationToken cancellationToken)
    {
        var rows = await workshops.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.GroupBy(w => w.Code, StringComparer.Ordinal)
                .Select(group => group.OrderBy(w => w.TenantId is null).First())
                .OrderBy(w => w.Code, StringComparer.Ordinal),
        ];
    }

    /// <summary>Gets a workshop visible to the active tenant.</summary>
    /// <param name="id">The workshop.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked workshop.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such workshop.</exception>
    public async Task<EducationalWorkshop> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await workshops.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AdventureParksErrors.Workshop();
}
