// <copyright file="ListGovAuditPlansQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="ListGovAuditPlansQuery"/>.</summary>
/// <param name="plans">The plans.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="rules">The plan rules.</param>
public sealed class ListGovAuditPlansQueryHandler(IRepository<GovAuditPlan> plans, IGridQuery grid, GovernanceAuditPlans rules) : IRequestHandler<ListGovAuditPlansQuery, GridResult<GovAuditPlanDto>>
{
    private const int MaxPerPage = 100;

    private static readonly GridColumnMap<GovAuditPlan> Columns = new GridColumnMap<GovAuditPlan>()
        .Add("id", p => p.Id)
        .Add("year", p => p.Year)
        .Add("title", p => p.Title)
        .Add("status", p => p.Status)
        .Add("approved_at", p => p.ApprovedAt)
        .Add("closed_at", p => p.ClosedAt)
        .Add("created_at", p => p.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<GovAuditPlanDto>> Handle(ListGovAuditPlansQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<GovAuditPlanDto>> HandleCoreAsync(ListGovAuditPlansQuery request, CancellationToken cancellationToken)
    {
        var source = plans.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            source = source.Where(p => p.Status == request.Status);
        }

        var bounded = request.Grid with { PerPage = Math.Min(request.Grid.PerPage, MaxPerPage) };
        var result = await grid.ExecuteAsync(source.OrderByDescending(p => p.Year), Columns, bounded, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<GovAuditPlanDto>(result.Values!);
        }

        var page = result.Page!;
        var items = await rules.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<GovAuditPlanDto>([.. items], page.Total, page.CurrentPage, page.PerPage));
    }
}
