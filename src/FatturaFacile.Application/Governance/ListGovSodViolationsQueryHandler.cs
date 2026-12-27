// <copyright file="ListGovSodViolationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="ListGovSodViolationsQuery"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="violations">The violations.</param>
/// <param name="grid">The grid executor.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListGovSodViolationsQueryHandler(GovernanceAccess access, IRepository<GovSodViolation> violations, IGridQuery grid, GovernanceSodPresenter presenter) : IRequestHandler<ListGovSodViolationsQuery, GridResult<GovSodViolationDto>>
{
    private static readonly GridColumnMap<GovSodViolation> Columns = new GridColumnMap<GovSodViolation>()
        .Add("id", x => x.Id)
        .Add("status", x => x.Status)
        .Add("rule_id", x => x.RuleId)
        .Add("user_id", x => x.UserId)
        .Add("detected_at", x => x.DetectedAt);

    /// <inheritdoc/>
    public Task<GridResult<GovSodViolationDto>> Handle(ListGovSodViolationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<GovSodViolationDto>> HandleCoreAsync(ListGovSodViolationsQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var source = violations.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            source = source.Where(x => x.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.RuleId))
        {
            var rule = Guid.TryParse(request.RuleId, out var parsedRuleId) ? parsedRuleId : Guid.Empty;
            source = source.Where(x => x.RuleId == rule);
        }

        if (!string.IsNullOrEmpty(request.UserId))
        {
            var user = Guid.TryParse(request.UserId, out var parsedUserId) ? parsedUserId : Guid.Empty;
            source = source.Where(x => x.UserId == user);
        }

        var bounded = request.Grid with { PerPage = Math.Min(request.Grid.PerPage, 100) };
        var result = await grid.ExecuteAsync(source.OrderByDescending(x => x.DetectedAt), Columns, bounded, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<GovSodViolationDto>(result.Values!);
        }

        var page = result.Page!;
        var items = await presenter.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<GovSodViolationDto>([.. items], page.Total, page.CurrentPage, page.PerPage));
    }
}
