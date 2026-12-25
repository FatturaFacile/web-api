// <copyright file="ListDossiersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="ListDossiersQuery"/>.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="store">The store.</param>
/// <param name="gridQuery">The grid.</param>
public sealed class ListDossiersQueryHandler(IRepository<TransferPricingDossier> dossiers, DossierStore store, IGridQuery gridQuery)
    : IRequestHandler<ListDossiersQuery, GridResult<DossierDto>>
{
    private static readonly GridColumnMap<TransferPricingDossier> Columns = new GridColumnMap<TransferPricingDossier>()
        .Add("fiscal_year", d => d.FiscalYear)
        .Add("scope", d => d.Scope)
        .Add("status", d => d.Status)
        .Add("generated_at", d => d.GeneratedAt);

    /// <inheritdoc/>
    public Task<GridResult<DossierDto>> Handle(ListDossiersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DossierDto>> HandleCoreAsync(ListDossiersQuery request, CancellationToken cancellationToken)
    {
        var query = dossiers.Query();
        if (request.FiscalYear is { } year)
        {
            query = query.Where(d => d.FiscalYear == year);
        }

        if (request.Status is { } status)
        {
            query = query.Where(d => d.Status == status);
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderByDescending(d => d.FiscalYear).ThenByDescending(d => d.GeneratedAt),
            Columns,
            request.Grid,
            q => q,
            cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return GridResult.FromValues<DossierDto>(result.Values!);
        }

        // Mapped in memory: the JSON columns cannot be projected in the database.
        var views = await store.ViewsAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<DossierDto>(views, page.Total, page.CurrentPage, page.PerPage));
    }
}
