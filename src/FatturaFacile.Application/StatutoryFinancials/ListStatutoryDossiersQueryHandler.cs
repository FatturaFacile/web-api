// <copyright file="ListStatutoryDossiersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.StatutoryFinancials;
using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="ListStatutoryDossiersQuery"/>.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="views">The views.</param>
public sealed class ListStatutoryDossiersQueryHandler(IRepository<StatutoryDossier> dossiers, IGridQuery gridQuery, DossierViews views)
    : IRequestHandler<ListStatutoryDossiersQuery, GridResult<DossierSummaryDto>>
{
    private static readonly GridColumnMap<StatutoryDossier> Columns = new GridColumnMap<StatutoryDossier>()
        .Add("title", d => d.Title)
        .Add("status", d => d.Status)
        .Add("accounting_standard", d => d.AccountingStandard)
        .Add("created_at", d => d.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<DossierSummaryDto>> Handle(ListStatutoryDossiersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DossierSummaryDto>> HandleCoreAsync(ListStatutoryDossiersQuery request, CancellationToken cancellationToken)
    {
        var query = dossiers.Query();
        if (request.Status is { } status)
        {
            query = query.Where(d => d.Status == status);
        }

        if (request.Standard is { } standard)
        {
            query = query.Where(d => d.AccountingStandard == standard);
        }

        if (Guid.TryParse(request.FiscalYearId, out var year))
        {
            query = query.Where(d => d.FiscalYearId == year);
        }

        var ordered = query.OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return GridResult.FromValues<DossierSummaryDto>(result.Values!);
        }

        var items = await views.SummariesAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<DossierSummaryDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
