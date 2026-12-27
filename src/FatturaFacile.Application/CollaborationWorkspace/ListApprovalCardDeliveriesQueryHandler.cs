// <copyright file="ListApprovalCardDeliveriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Collaboration;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="ListApprovalCardDeliveriesQuery"/>.</summary>
/// <param name="cards">The approval cards.</param>
/// <param name="grid">The grid.</param>
/// <param name="members">The members of the company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListApprovalCardDeliveriesQueryHandler(
    IRepository<ApprovalCardDelivery> cards,
    IGridQuery grid,
    CollaborationMembers members,
    IMapper mapper)
    : IRequestHandler<ListApprovalCardDeliveriesQuery, GridResult<ApprovalCardDeliveryDto>>
{
    private static readonly GridColumnMap<ApprovalCardDelivery> Columns = new GridColumnMap<ApprovalCardDelivery>()
        .Add("id", c => c.Id)
        .Add("platform_type", c => c.PlatformType)
        .Add("card_state", c => c.CardState)
        .Add("actioned_at", c => c.ActionedAt)
        .Add("expires_at", c => c.ExpiresAt)
        .Add("created_at", c => c.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<ApprovalCardDeliveryDto>> Handle(ListApprovalCardDeliveriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<ApprovalCardDelivery> Apply(IQueryable<ApprovalCardDelivery> rows, ApprovalCardFilter filter)
    {
        if (filter.PlatformType is { } platform && WorkspacePlatforms.All.Contains(platform, StringComparer.Ordinal))
        {
            rows = rows.Where(c => c.PlatformType == platform);
        }

        if (filter.CardState is { } state && ApprovalCardStates.All.Contains(state, StringComparer.Ordinal))
        {
            rows = rows.Where(c => c.CardState == state);
        }

        if (filter.RecipientUserId is { } recipient)
        {
            rows = rows.Where(c => c.RecipientUserId == recipient);
        }

        if (filter.From is { } from)
        {
            var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            rows = rows.Where(c => c.CreatedAt >= start);
        }

        if (filter.To is { } to && to < DateOnly.MaxValue)
        {
            var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            rows = rows.Where(c => c.CreatedAt < end);
        }

        return rows;
    }

    private async Task<GridResult<ApprovalCardDeliveryDto>> HandleCoreAsync(ListApprovalCardDeliveriesQuery request, CancellationToken cancellationToken)
    {
        var rows = Apply(cards.Query(), request.Filter).OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id);
        var result = await grid.ExecuteAsync(rows, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<ApprovalCardDeliveryDto>(result.Values!);
        }

        var page = result.Page!;
        var names = await members.NamesAsync([.. page.Items.Select(c => c.RecipientUserId).Distinct()], cancellationToken).ConfigureAwait(false);
        List<ApprovalCardDeliveryDto> items = [.. page.Items.Select(c => mapper.Map<ApprovalCardDeliveryDto>(c) with { RecipientName = names.GetValueOrDefault(c.RecipientUserId) })];
        return GridResult.FromPage(new GridPagedResult<ApprovalCardDeliveryDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
