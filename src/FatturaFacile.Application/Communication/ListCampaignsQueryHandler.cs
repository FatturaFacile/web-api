// <copyright file="ListCampaignsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="ListCampaignsQuery"/>.</summary>
/// <param name="campaigns">The campaigns.</param>
/// <param name="rules">The campaign rules.</param>
/// <param name="grid">The grid engine.</param>
public sealed class ListCampaignsQueryHandler(IRepository<CommunicationCampaign> campaigns, CommunicationCampaigns rules, IGridQuery grid)
    : IRequestHandler<ListCampaignsQuery, GridResult<CampaignDto>>
{
    private const int MaxPerPage = 200;

    private static readonly GridColumnMap<CommunicationCampaign> Columns = new GridColumnMap<CommunicationCampaign>()
        .Add("id", c => c.Id)
        .Add("name", c => c.Name)
        .Add("channel", c => c.Channel)
        .Add("purpose", c => c.Purpose)
        .Add("status", c => c.Status)
        .Add("scheduled_at", c => c.ScheduledAt)
        .Add("completed_at", c => c.CompletedAt)
        .Add("created_at", c => c.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<CampaignDto>> Handle(ListCampaignsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CampaignDto>> HandleCoreAsync(ListCampaignsQuery request, CancellationToken cancellationToken)
    {
        var source = campaigns.Query().Where(c => c.DeletedAt == null);
        if (!string.IsNullOrEmpty(request.Status))
        {
            source = source.Where(c => c.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.Channel))
        {
            source = source.Where(c => c.Channel == request.Channel);
        }

        var ordered = source.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id);
        var bounded = request.Grid with { PerPage = Math.Min(request.Grid.PerPage, MaxPerPage) };
        var result = await grid.ExecuteAsync(ordered, Columns, bounded, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<CampaignDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<CampaignDto>([.. page.Items.Select(rules.Present)], page.Total, page.CurrentPage, page.PerPage));
    }
}
