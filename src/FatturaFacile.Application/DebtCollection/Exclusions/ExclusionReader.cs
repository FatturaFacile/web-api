// <copyright file="ExclusionReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Exclusions;

/// <summary>Loads exclusions for the API with the name of their customer.</summary>
/// <param name="exclusions">The exclusions.</param>
/// <param name="names">The customer names.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ExclusionReader(IRepository<DunningExclusion> exclusions, CustomerNameLookup names, IMapper mapper)
{
    /// <summary>Loads an exclusion.</summary>
    /// <param name="id">The exclusion.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exclusion entity.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The exclusion does not exist.</exception>
    public async Task<DunningExclusion> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await exclusions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DebtLegalErrors.ExclusionNotFound();

    /// <summary>Presents exclusions, in the order given.</summary>
    /// <param name="rows">The exclusions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exclusions for the API.</returns>
    public Task<IReadOnlyList<ExclusionDto>> PresentAsync(IReadOnlyList<DunningExclusion> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCoreAsync(rows, cancellationToken);
    }

    /// <summary>Presents one exclusion.</summary>
    /// <param name="row">The exclusion.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exclusion for the API.</returns>
    public async Task<ExclusionDto> PresentAsync(DunningExclusion row, CancellationToken cancellationToken)
    {
        var presented = await PresentAsync([row], cancellationToken).ConfigureAwait(false);
        return presented[0];
    }

    private async Task<IReadOnlyList<ExclusionDto>> PresentCoreAsync(IReadOnlyList<DunningExclusion> rows, CancellationToken cancellationToken)
    {
        var found = await names.NamesAsync(rows.Select(r => r.CustomerId), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(r => mapper.Map<ExclusionDto>(r) with { CustomerName = found.GetValueOrDefault(r.CustomerId) })];
    }
}
