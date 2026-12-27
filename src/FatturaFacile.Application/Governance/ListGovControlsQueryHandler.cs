// <copyright file="ListGovControlsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="ListGovControlsQuery"/>.</summary>
/// <param name="controls">The controls.</param>
/// <param name="links">The links.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="rules">The control rules.</param>
/// <param name="clock">The clock.</param>
public sealed class ListGovControlsQueryHandler(IRepository<GovControl> controls, IRepository<GovRiskControl> links, IGridQuery grid, GovernanceControls rules, GovernanceClock clock) : IRequestHandler<ListGovControlsQuery, GridResult<GovControlDto>>
{
    private const int MaxPerPage = 100;

    private static readonly GridColumnMap<GovControl> Columns = new GridColumnMap<GovControl>()
        .Add("id", r => r.Id)
        .Add("code", r => r.Code)
        .Add("title", r => r.Title)
        .Add("control_type", r => r.ControlType)
        .Add("frequency", r => r.Frequency)
        .Add("status", r => r.Status)
        .Add("framework_reference", r => r.FrameworkReference)
        .Add("owner_id", r => r.OwnerId)
        .Add("last_tested_at", r => r.LastTestedAt)
        .Add("last_test_result", r => r.LastTestResult)
        .Add("next_test_due_date", r => r.NextTestDueDate)
        .Add("created_at", r => r.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<GovControlDto>> Handle(ListGovControlsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    private static IQueryable<GovControl> Matching(IQueryable<GovControl> rows, string term) => rows.Where(r => r.Title.ToLower().Contains(term) || r.Code.ToLower().Contains(term));

    private async Task<GridResult<GovControlDto>> HandleCoreAsync(ListGovControlsQuery request, CancellationToken cancellationToken)
    {
        var source = controls.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            source = source.Where(r => r.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.ControlType))
        {
            source = source.Where(r => r.ControlType == request.ControlType);
        }

        if (!string.IsNullOrEmpty(request.Frequency))
        {
            source = source.Where(r => r.Frequency == request.Frequency);
        }

        if (!string.IsNullOrEmpty(request.OwnerId))
        {
            var owner = Guid.TryParse(request.OwnerId, out var parsed) ? parsed : Guid.Empty;
            source = source.Where(r => r.OwnerId == owner);
        }

        if (!string.IsNullOrEmpty(request.RiskId))
        {
            var risk = Guid.TryParse(request.RiskId, out var parsed) ? parsed : Guid.Empty;
            var linked = links.Query().Where(l => l.RiskId == risk).Select(l => l.ControlId);
            source = source.Where(r => linked.Contains(r.Id));
        }

        if (request.TestOverdue)
        {
            var today = clock.Today;
            source = source.Where(r => r.Status == GovControlStatuses.Active && r.NextTestDueDate < today);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            source = Matching(source, request.Search.Trim().ToLowerInvariant());
        }

        var bounded = request.Grid with { PerPage = Math.Min(request.Grid.PerPage, MaxPerPage) };
        var result = await grid.ExecuteAsync(source.OrderBy(r => r.Code), Columns, bounded, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<GovControlDto>(result.Values!);
        }

        var page = result.Page!;
        var items = await rules.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<GovControlDto>([.. items], page.Total, page.CurrentPage, page.PerPage));
    }
}
