// <copyright file="ListDossiersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>Handles <see cref="ListDossiersQuery"/> (Laravel "ProtestService::paginate").</summary>
/// <param name="dossiers">The cases.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="reader">The case reader.</param>
public sealed class ListDossiersQueryHandler(IRepository<ProtestDossier> dossiers, IGridQuery gridQuery, DossierReader reader)
    : IRequestHandler<ListDossiersQuery, GridResult<DossierDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DossierDto>> Handle(ListDossiersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<ProtestDossier> Filter(IQueryable<ProtestDossier> query, DossierFilters filters)
    {
        if (filters.Kind is { Length: > 0 } kind)
        {
            query = query.Where(d => d.Kind == kind);
        }

        if (filters.RecoveryStatus is { Length: > 0 } status)
        {
            query = query.Where(d => d.RecoveryStatus == status);
        }

        // A filter value that is not an identifier matches nothing.
        if (filters.CustomerId is { Length: > 0 })
        {
            var customer = Guid.TryParse(filters.CustomerId, out var id) ? id : Guid.Empty;
            query = query.Where(d => d.CustomerId == customer);
        }

        if (filters.EffectId is { Length: > 0 })
        {
            var effect = Guid.TryParse(filters.EffectId, out var id) ? id : Guid.Empty;
            query = query.Where(d => d.PortfolioEffectId == effect);
        }

        return query;
    }

    private async Task<GridResult<DossierDto>> HandleCoreAsync(ListDossiersQuery request, CancellationToken cancellationToken)
    {
        var source = Filter(dossiers.Query(), request.Filters).OrderByDescending(d => d.EventDate).ThenByDescending(d => d.CaseNumber);
        var result = await gridQuery.ExecuteAsync(source, DossierGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<DossierDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<DossierDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
