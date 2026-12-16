// <copyright file="DunningDossierReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Loads enforcement dossiers for the API with the name of their debtor.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="names">The customer names.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DunningDossierReader(IRepository<DunningDossier> dossiers, CustomerNameLookup names, IMapper mapper)
{
    /// <summary>Loads a dossier.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dossier entity.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The dossier does not exist.</exception>
    public async Task<DunningDossier> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await dossiers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DebtLegalErrors.DossierNotFound();

    /// <summary>Presents dossiers, in the order given.</summary>
    /// <param name="rows">The dossiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dossiers for the API.</returns>
    public Task<IReadOnlyList<DossierDto>> PresentAsync(IReadOnlyList<DunningDossier> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCoreAsync(rows, cancellationToken);
    }

    /// <summary>Presents one dossier.</summary>
    /// <param name="row">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dossier for the API.</returns>
    public async Task<DossierDto> PresentAsync(DunningDossier row, CancellationToken cancellationToken)
    {
        var presented = await PresentAsync([row], cancellationToken).ConfigureAwait(false);
        return presented[0];
    }

    private async Task<IReadOnlyList<DossierDto>> PresentCoreAsync(IReadOnlyList<DunningDossier> rows, CancellationToken cancellationToken)
    {
        var found = await names.NamesAsync(rows.Select(r => r.CustomerId), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(r => mapper.Map<DossierDto>(r) with { CustomerName = found.GetValueOrDefault(r.CustomerId) })];
    }
}
