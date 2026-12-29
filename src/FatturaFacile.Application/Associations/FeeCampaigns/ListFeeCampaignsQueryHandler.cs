// <copyright file="ListFeeCampaignsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Handles <see cref="ListFeeCampaignsQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="campaigns">The campaigns.</param>
/// <param name="grid">The grid engine.</param>
public sealed class ListFeeCampaignsQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFeeCampaign> campaigns,
    IGridQuery grid)
    : IRequestHandler<ListFeeCampaignsQuery, GridResult<FeeCampaignDto>>
{
    private static readonly GridColumnMap<AssociationFeeCampaign> Columns = new GridColumnMap<AssociationFeeCampaign>()
        .Add("fiscal_year", x => x.FiscalYear)
        .Add("campaign_name", x => x.CampaignName)
        .Add("status", x => x.Status)
        .Add("billing_date", x => x.BillingDate)
        .Add("due_date", x => x.DueDate)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<FeeCampaignDto>> Handle(ListFeeCampaignsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<FeeCampaignDto>> HandleCoreAsync(ListFeeCampaignsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var source = campaigns.Query();
        if (request.FiscalYear is { } year)
        {
            source = source.Where(c => c.FiscalYear == year);
        }

        var result = await grid.ExecuteAsync(
            source.OrderByDescending(c => c.FiscalYear).ThenByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        return result.Map(FeeCampaignDto.From);
    }
}
