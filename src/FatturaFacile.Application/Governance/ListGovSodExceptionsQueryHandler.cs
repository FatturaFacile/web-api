// <copyright file="ListGovSodExceptionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="ListGovSodExceptionsQuery"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="waivers">The exceptions.</param>
/// <param name="grid">The grid executor.</param>
/// <param name="clock">The clock.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListGovSodExceptionsQueryHandler(GovernanceAccess access, IRepository<GovSodWaiver> waivers, IGridQuery grid, GovernanceClock clock, GovernanceSodPresenter presenter) : IRequestHandler<ListGovSodExceptionsQuery, GridResult<GovSodExceptionDto>>
{
    private static readonly GridColumnMap<GovSodWaiver> Columns = new GridColumnMap<GovSodWaiver>()
        .Add("id", x => x.Id)
        .Add("rule_id", x => x.RuleId)
        .Add("user_id", x => x.UserId)
        .Add("expires_at", x => x.ExpiresAt)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<GovSodExceptionDto>> Handle(ListGovSodExceptionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<GovSodExceptionDto>> HandleCoreAsync(ListGovSodExceptionsQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var source = waivers.Query();
        if (!string.IsNullOrEmpty(request.UserId))
        {
            var user = Guid.TryParse(request.UserId, out var parsedUserId) ? parsedUserId : Guid.Empty;
            source = source.Where(x => x.UserId == user);
        }

        if (!string.IsNullOrEmpty(request.RuleId))
        {
            var rule = Guid.TryParse(request.RuleId, out var parsedRuleId) ? parsedRuleId : Guid.Empty;
            source = source.Where(x => x.RuleId == rule);
        }

        if (request.Active)
        {
            var today = clock.Today;
            source = source.Where(x => x.RevokedAt == null && x.ExpiresAt >= today);
        }

        var bounded = request.Grid with { PerPage = Math.Min(request.Grid.PerPage, 100) };
        var result = await grid.ExecuteAsync(source.OrderByDescending(x => x.CreatedAt), Columns, bounded, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<GovSodExceptionDto>(result.Values!);
        }

        var page = result.Page!;
        var items = await presenter.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<GovSodExceptionDto>([.. items], page.Total, page.CurrentPage, page.PerPage));
    }
}
