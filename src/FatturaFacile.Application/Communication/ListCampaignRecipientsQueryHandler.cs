// <copyright file="ListCampaignRecipientsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="ListCampaignRecipientsQuery"/>.</summary>
/// <param name="recipients">The send log.</param>
/// <param name="rules">The campaign rules.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCampaignRecipientsQueryHandler(IRepository<CampaignRecipient> recipients, CommunicationCampaigns rules, IGridQuery grid, IMapper mapper)
    : IRequestHandler<ListCampaignRecipientsQuery, GridResult<CampaignRecipientDto>>
{
    private const int MaxPerPage = 200;

    private static readonly GridColumnMap<CampaignRecipient> Columns = new GridColumnMap<CampaignRecipient>()
        .Add("id", r => r.Id)
        .Add("address", r => r.Address)
        .Add("status", r => r.Status)
        .Add("suppression_reason", r => r.SuppressionReason)
        .Add("sent_at", r => r.SentAt);

    /// <inheritdoc/>
    public Task<GridResult<CampaignRecipientDto>> Handle(ListCampaignRecipientsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CampaignRecipientDto>> HandleCoreAsync(ListCampaignRecipientsQuery request, CancellationToken cancellationToken)
    {
        var campaign = await rules.RequireAsync(request.CampaignId, cancellationToken).ConfigureAwait(false);
        var id = campaign.Id;
        var source = recipients.Query().Where(r => r.CampaignId == id && r.DeletedAt == null);
        if (!string.IsNullOrEmpty(request.Status))
        {
            source = source.Where(r => r.Status == request.Status);
        }

        var bounded = request.Grid with { PerPage = Math.Min(request.Grid.PerPage, MaxPerPage) };
        var result = await grid.ExecuteAsync(source.OrderBy(r => r.Id), Columns, bounded, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<CampaignRecipientDto>(result.Values!);
        }

        var page = result.Page!;
        var items = page.Items.Select(mapper.Map<CampaignRecipientDto>).ToList();
        return GridResult.FromPage(new GridPagedResult<CampaignRecipientDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
