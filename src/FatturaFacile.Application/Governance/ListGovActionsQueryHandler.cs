// <copyright file="ListGovActionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="ListGovActionsQuery"/>.</summary>
/// <param name="actions">The records.</param>
/// <param name="grid">The grid executor.</param>
/// <param name="access">The access rules.</param>
/// <param name="clock">The clock.</param>
/// <param name="rules">The action rules.</param>
public sealed class ListGovActionsQueryHandler(IRepository<GovAction> actions, IGridQuery grid, GovernanceAccess access, GovernanceClock clock, GovernanceActions rules) : IRequestHandler<ListGovActionsQuery, GridResult<GovActionDto>>
{
    private const int MaxPerPage = 100;

    private static readonly GridColumnMap<GovAction> Columns = new GridColumnMap<GovAction>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("title", x => x.Title)
        .Add("status", x => x.Status)
        .Add("owner_id", x => x.OwnerId)
        .Add("due_date", x => x.DueDate)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<GovActionDto>> Handle(ListGovActionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<GovActionDto>> HandleCoreAsync(ListGovActionsQuery request, CancellationToken cancellationToken)
    {
        var source = actions.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            source = source.Where(x => x.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.FindingId))
        {
            var finding = Guid.TryParse(request.FindingId, out var parsedFindingId) ? parsedFindingId : Guid.Empty;
            source = source.Where(x => x.FindingId == finding);
        }

        if (!string.IsNullOrEmpty(request.OwnerId))
        {
            var owner = Guid.TryParse(request.OwnerId, out var parsedOwnerId) ? parsedOwnerId : Guid.Empty;
            source = source.Where(x => x.OwnerId == owner);
        }

        if (request.Mine)
        {
            var me = access.UserId ?? Guid.Empty;
            source = source.Where(x => x.OwnerId == me);
        }

        if (request.Overdue)
        {
            var (today, pending) = (clock.Today, GovActionStatuses.StillOpen);
            source = source.Where(x => pending.Contains(x.Status) && x.DueDate < today);
        }

        var bounded = request.Grid with { PerPage = Math.Min(request.Grid.PerPage, MaxPerPage) };
        var result = await grid.ExecuteAsync(source.OrderBy(x => x.DueDate).ThenBy(x => x.Code), Columns, bounded, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<GovActionDto>(result.Values!);
        }

        var page = result.Page!;
        var items = await rules.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<GovActionDto>([.. items], page.Total, page.CurrentPage, page.PerPage));
    }
}
