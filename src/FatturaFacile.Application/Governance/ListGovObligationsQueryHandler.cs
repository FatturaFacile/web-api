// <copyright file="ListGovObligationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="ListGovObligationsQuery"/>.</summary>
/// <param name="obligations">The obligations.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="rules">The obligation rules.</param>
/// <param name="clock">The clock.</param>
public sealed class ListGovObligationsQueryHandler(IRepository<GovObligation> obligations, IGridQuery grid, GovernanceObligations rules, GovernanceClock clock) : IRequestHandler<ListGovObligationsQuery, GridResult<GovObligationDto>>
{
    private const int MaxPerPage = 100;
    private const int MaxWindowDays = 730;

    private static readonly GridColumnMap<GovObligation> Columns = new GridColumnMap<GovObligation>()
        .Add("id", o => o.Id)
        .Add("framework", o => o.Framework)
        .Add("jurisdiction", o => o.Jurisdiction)
        .Add("title", o => o.Title)
        .Add("recurrence", o => o.Recurrence)
        .Add("due_date", o => o.DueDate)
        .Add("status", o => o.Status)
        .Add("owner_id", o => o.OwnerId)
        .Add("last_completed_at", o => o.LastCompletedAt)
        .Add("created_at", o => o.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<GovObligationDto>> Handle(ListGovObligationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The filter is translated to the lower() function of the database, not run in memory.")]
    private static IQueryable<GovObligation> Matching(IQueryable<GovObligation> rows, string term) => rows.Where(o => o.Title.ToLower().Contains(term));

    private IQueryable<GovObligation> Filter(IQueryable<GovObligation> source, ListGovObligationsQuery request)
    {
        if (!string.IsNullOrEmpty(request.Framework))
        {
            source = source.Where(o => o.Framework == request.Framework);
        }

        if (!string.IsNullOrEmpty(request.Jurisdiction))
        {
            source = source.Where(o => o.Jurisdiction == request.Jurisdiction);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            source = source.Where(o => o.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.OwnerId))
        {
            var owner = Guid.TryParse(request.OwnerId, out var parsed) ? parsed : Guid.Empty;
            source = source.Where(o => o.OwnerId == owner);
        }

        var (today, open) = (clock.Today, GovObligationStatuses.Open);
        if (request.Overdue)
        {
            source = source.Where(o => open.Contains(o.Status) && o.DueDate < today);
        }

        if (request.DueWithinDays is { } days)
        {
            var until = today.AddDays(Math.Clamp(days, 0, MaxWindowDays));
            source = source.Where(o => open.Contains(o.Status) && o.DueDate >= today && o.DueDate <= until);
        }

        return string.IsNullOrWhiteSpace(request.Search) ? source : Matching(source, request.Search.Trim().ToLowerInvariant());
    }

    private async Task<GridResult<GovObligationDto>> HandleCoreAsync(ListGovObligationsQuery request, CancellationToken cancellationToken)
    {
        var source = Filter(obligations.Query(), request);
        var bounded = request.Grid with { PerPage = Math.Min(request.Grid.PerPage, MaxPerPage) };
        var result = await grid.ExecuteAsync(source.OrderBy(o => o.DueDate).ThenBy(o => o.Title), Columns, bounded, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<GovObligationDto>(result.Values!);
        }

        var page = result.Page!;
        var items = await rules.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<GovObligationDto>([.. items], page.Total, page.CurrentPage, page.PerPage));
    }
}
