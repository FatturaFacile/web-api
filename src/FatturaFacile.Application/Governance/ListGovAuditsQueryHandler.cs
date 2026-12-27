// <copyright file="ListGovAuditsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="ListGovAuditsQuery"/>.</summary>
/// <param name="audits">The records.</param>
/// <param name="grid">The grid executor.</param>
/// <param name="clock">The clock.</param>
/// <param name="rules">The audit rules.</param>
public sealed class ListGovAuditsQueryHandler(IRepository<GovAudit> audits, IGridQuery grid, GovernanceClock clock, GovernanceAudits rules) : IRequestHandler<ListGovAuditsQuery, GridResult<GovAuditDto>>
{
    private const int MaxPerPage = 100;

    private static readonly GridColumnMap<GovAudit> Columns = new GridColumnMap<GovAudit>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("title", x => x.Title)
        .Add("audit_type", x => x.AuditType)
        .Add("status", x => x.Status)
        .Add("planned_start", x => x.PlannedStart)
        .Add("planned_end", x => x.PlannedEnd)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<GovAuditDto>> Handle(ListGovAuditsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<GovAuditDto>> HandleCoreAsync(ListGovAuditsQuery request, CancellationToken cancellationToken)
    {
        var source = audits.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            source = source.Where(x => x.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.AuditPlanId))
        {
            var plan = Guid.TryParse(request.AuditPlanId, out var parsedAuditPlanId) ? parsedAuditPlanId : Guid.Empty;
            source = source.Where(x => x.AuditPlanId == plan);
        }

        if (!string.IsNullOrEmpty(request.AuditType))
        {
            source = source.Where(x => x.AuditType == request.AuditType);
        }

        if (request.Late)
        {
            var today = clock.Today;
            source = source.Where(x => x.Status == GovAuditStatuses.Planned && x.PlannedStart < today);
        }

        var bounded = request.Grid with { PerPage = Math.Min(request.Grid.PerPage, MaxPerPage) };
        var result = await grid.ExecuteAsync(source.OrderBy(x => x.PlannedStart).ThenBy(x => x.Code), Columns, bounded, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<GovAuditDto>(result.Values!);
        }

        var page = result.Page!;
        var items = await rules.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<GovAuditDto>([.. items], page.Total, page.CurrentPage, page.PerPage));
    }
}
