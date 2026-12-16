// <copyright file="ListDossiersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Handles <see cref="ListDossiersQuery"/>.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="reader">The dossier reader.</param>
public sealed class ListDossiersQueryHandler(IRepository<DunningDossier> dossiers, IGridQuery gridQuery, DunningDossierReader reader)
    : IRequestHandler<ListDossiersQuery, GridResult<DossierDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DossierDto>> Handle(ListDossiersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DossierDto>> HandleCoreAsync(ListDossiersQuery request, CancellationToken cancellationToken)
    {
        var query = dossiers.Query();
        if (DebtFilterRules.Id(request.CustomerId.Value) is { } customer)
        {
            query = query.Where(d => d.CustomerId == customer);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(d => d.GeneratedAt), DunningDossierGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<DossierDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<DossierDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
