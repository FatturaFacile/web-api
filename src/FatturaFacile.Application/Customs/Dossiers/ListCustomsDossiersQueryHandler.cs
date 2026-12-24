// <copyright file="ListCustomsDossiersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Handles <see cref="ListCustomsDossiersQuery"/>.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="store">The presentation of a dossier.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListCustomsDossiersQueryHandler(IRepository<CustomsDossier> dossiers, CustomsDossierStore store, IGridQuery gridQuery)
    : IRequestHandler<ListCustomsDossiersQuery, GridResult<CustomsDossierDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CustomsDossierDto>> Handle(ListCustomsDossiersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CustomsDossierDto>> HandleCoreAsync(ListCustomsDossiersQuery request, CancellationToken cancellationToken)
    {
        var (status, customer) = (request.Status, request.CustomerContactId);
        var query = dossiers.Query();
        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(d => d.Status == status);
        }

        if (customer is { } contact)
        {
            query = query.Where(d => d.CustomerContactId == contact);
        }

        var ordered = query.OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id);
        var page = await gridQuery.ExecuteAsync(ordered, CustomsListings.Dossiers, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(store.Present);
    }
}
