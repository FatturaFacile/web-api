// <copyright file="ListCrmCampaignsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Handles <see cref="ListCrmCampaignsQuery"/>.</summary>
/// <param name="campaigns">The campaigns.</param>
/// <param name="grid">The grid.</param>
public sealed class ListCrmCampaignsQueryHandler(IRepository<CrmCampaign> campaigns, IGridQuery grid)
    : IRequestHandler<ListCrmCampaignsQuery, GridResult<CrmCampaignDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CrmCampaignDto>> Handle(ListCrmCampaignsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CrmCampaignDto>> HandleCoreAsync(ListCrmCampaignsQuery request, CancellationToken cancellationToken)
    {
        var ordered = campaigns.Query().OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id);
        var columns = new GridColumnMap<CrmCampaign>()
            .Add("name", c => c.Name)
            .Add("code", c => c.Code)
            .Add("status", c => c.Status)
            .Add("start_date", c => c.StartDate)
            .Add("budgeted_cost", c => c.BudgetedCost)
            .Add("expected_revenue", c => c.ExpectedRevenue)
            .Add("created_at", c => c.CreatedAt);
        var page = await grid.ExecuteAsync(ordered, columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(CrmCampaignDto.From);
    }
}
