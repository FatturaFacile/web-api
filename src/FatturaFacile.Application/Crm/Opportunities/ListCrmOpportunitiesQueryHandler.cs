// <copyright file="ListCrmOpportunitiesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Handles <see cref="ListCrmOpportunitiesQuery"/>.</summary>
/// <param name="opportunities">The opportunities.</param>
/// <param name="stages">The stages.</param>
/// <param name="grid">The grid.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListCrmOpportunitiesQueryHandler(
    IRepository<CrmOpportunity> opportunities,
    IRepository<CrmPipelineStage> stages,
    IGridQuery grid,
    CrmOpportunityPresenter presenter)
    : IRequestHandler<ListCrmOpportunitiesQuery, GridResult<CrmOpportunityDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CrmOpportunityDto>> Handle(ListCrmOpportunitiesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CrmOpportunityDto>> HandleCoreAsync(ListCrmOpportunitiesQuery request, CancellationToken cancellationToken)
    {
        var query = opportunities.Query();
        if (request.PipelineId is { } pipelineId)
        {
            query = query.Where(o => o.PipelineId == pipelineId);
        }

        if (request.OwnerUserId is { } ownerId)
        {
            query = query.Where(o => o.OwnerUserId == ownerId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(o => o.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.ForecastCategory))
        {
            query = query.Where(o => o.ForecastCategory == request.ForecastCategory);
        }

        if (!string.IsNullOrEmpty(request.StageCode))
        {
            var code = request.StageCode;
            var ids = (await stages.ListAsync(s => s.Code == code, cancellationToken).ConfigureAwait(false)).Select(s => s.Id).ToList();
            query = query.Where(o => ids.Contains(o.StageId));
        }

        var search = request.Search?.Trim().ToLowerInvariant();
        if (!string.IsNullOrEmpty(search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, RCS1155 // The comparison is translated to SQL.
            query = query.Where(o => o.Name.ToLower().Contains(search) || o.OpportunityNumber.ToLower().Contains(search));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, RCS1155
        }

        var columns = new GridColumnMap<CrmOpportunity>()
            .Add("name", o => o.Name)
            .Add("amount", o => o.Amount)
            .Add("expected_revenue", o => o.ExpectedRevenue)
            .Add("expected_close_date", o => o.ExpectedCloseDate)
            .Add("status", o => o.Status)
            .Add("created_at", o => o.CreatedAt);
        var page = await grid.ExecuteAsync(query.OrderByDescending(o => o.ExpectedRevenue).ThenBy(o => o.Id), columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var items = await presenter.PresentAsync(page.Page is { } current ? [.. current.Items] : [], cancellationToken).ConfigureAwait(false);
        var byId = items.ToDictionary(o => o.Id);
        return page.Map(o => byId[o.Id]);
    }
}
