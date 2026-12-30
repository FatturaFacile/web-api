// <copyright file="ListGovFindingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="ListGovFindingsQuery"/>.</summary>
/// <param name="findings">The records.</param>
/// <param name="grid">The grid executor.</param>
/// <param name="actions">The actions.</param>
/// <param name="clock">The clock.</param>
/// <param name="rules">The finding rules.</param>
public sealed class ListGovFindingsQueryHandler(IRepository<GovFinding> findings, IGridQuery grid, IRepository<GovAction> actions, GovernanceClock clock, GovernanceFindings rules) : IRequestHandler<ListGovFindingsQuery, GridResult<GovFindingDto>>
{
    private const int MaxPerPage = 100;

    private static readonly GridColumnMap<GovFinding> Columns = new GridColumnMap<GovFinding>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("title", x => x.Title)
        .Add("source", x => x.Source)
        .Add("severity", x => x.Severity)
        .Add("status", x => x.Status)
        .Add("owner_id", x => x.OwnerId)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<GovFindingDto>> Handle(ListGovFindingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    private static IQueryable<GovFinding> Matching(IQueryable<GovFinding> rows, string term) => rows.Where(x => x.Title.ToLower().Contains(term) || x.Code.ToLower().Contains(term));

    private async Task<GridResult<GovFindingDto>> HandleCoreAsync(ListGovFindingsQuery request, CancellationToken cancellationToken)
    {
        var source = Filter(findings.Query(), request);

        var bounded = request.Grid with { PerPage = Math.Min(request.Grid.PerPage, MaxPerPage) };
        var result = await grid.ExecuteAsync(source.OrderBy(x => x.Severity == GovSeverities.Critical ? 0 : x.Severity == GovSeverities.High ? 1 : x.Severity == GovSeverities.Medium ? 2 : 3).ThenBy(x => x.Code), Columns, bounded, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<GovFindingDto>(result.Values!);
        }

        var page = result.Page!;
        var items = await rules.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<GovFindingDto>([.. items], page.Total, page.CurrentPage, page.PerPage));
    }

    private IQueryable<GovFinding> Filter(IQueryable<GovFinding> source, ListGovFindingsQuery request)
    {
        if (!string.IsNullOrEmpty(request.Status))
        {
            source = source.Where(x => x.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.Severity))
        {
            source = source.Where(x => x.Severity == request.Severity);
        }

        if (!string.IsNullOrEmpty(request.Source))
        {
            source = source.Where(x => x.Source == request.Source);
        }

        if (!string.IsNullOrEmpty(request.AuditId))
        {
            var audit = Guid.TryParse(request.AuditId, out var parsedAuditId) ? parsedAuditId : Guid.Empty;
            source = source.Where(x => x.AuditId == audit);
        }

        if (!string.IsNullOrEmpty(request.ControlId))
        {
            var control = Guid.TryParse(request.ControlId, out var parsedControlId) ? parsedControlId : Guid.Empty;
            source = source.Where(x => x.ControlId == control);
        }

        if (!string.IsNullOrEmpty(request.OwnerId))
        {
            var owner = Guid.TryParse(request.OwnerId, out var parsedOwnerId) ? parsedOwnerId : Guid.Empty;
            source = source.Where(x => x.OwnerId == owner);
        }

        if (request.Open)
        {
            var open = GovFindingStatuses.StillOpen;
            source = source.Where(x => open.Contains(x.Status));
        }

        if (request.Overdue)
        {
            var (today, pending) = (clock.Today, GovActionStatuses.StillOpen);
            var late = actions.Query().Where(a => pending.Contains(a.Status) && a.DueDate < today).Select(a => a.FindingId);
            source = source.Where(x => late.Contains(x.Id));
        }

        return string.IsNullOrWhiteSpace(request.Search) ? source : Matching(source, request.Search.Trim().ToLowerInvariant());
    }
}
