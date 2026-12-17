// <copyright file="ListEightDReportsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Handles <see cref="ListEightDReportsQuery"/>.</summary>
/// <param name="book">The book.</param>
/// <param name="reports">The reports.</param>
/// <param name="links">The links.</param>
/// <param name="actions">The actions.</param>
/// <param name="nonconformities">The non-conformities.</param>
/// <param name="gridQuery">The grid.</param>
public sealed class ListEightDReportsQueryHandler(
    EightDBook book,
    IRepository<QmcEightDReport> reports,
    IRepository<QmcEightDNcr> links,
    IRepository<QmcEightDAction> actions,
    IRepository<QualityNonconformity> nonconformities,
    IGridQuery gridQuery) : IRequestHandler<ListEightDReportsQuery, GridResult<EightDDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<EightDDto>> Handle(ListEightDReportsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<QmcEightDReport> Search(IQueryable<QmcEightDReport> query, string term) =>
        query.Where(x => x.Number.ToLower().Contains(term) || x.Title.ToLower().Contains(term));

    private IQueryable<QmcEightDReport> Select(EightDFilters filters, DateOnly today)
    {
        var query = reports.Query();
        if (filters.Status is { } status)
        {
            query = query.Where(x => x.Status == status);
        }

        if (filters.Kind is { } kind)
        {
            query = query.Where(x => x.Kind == kind);
        }

        if (filters.Origin is { } origin)
        {
            query = query.Where(x => x.Origin == origin);
        }

        if (filters.LeaderId is { } leader)
        {
            query = query.Where(x => x.LeaderId == leader);
        }

        if (filters.NcrId is { } ncr)
        {
            var ids = links.Query().Where(x => x.NcrId == ncr).Select(x => x.EightDId);
            query = query.Where(x => ids.Contains(x.Id));
        }

        if (filters.Overdue)
        {
            var active = QmcVocabulary.ActiveEightDStatuses;
            query = query.Where(x => active.Contains(x.Status) && x.TargetDate < today);
        }

        return filters.Search is { } search ? Search(query, search.Trim().ToLowerInvariant()) : query;
    }

    private async Task<GridResult<EightDDto>> HandleCoreAsync(ListEightDReportsQuery request, CancellationToken cancellationToken)
    {
        var today = await book.Records.TodayAsync(cancellationToken).ConfigureAwait(false);
        var ordered = Select(request.Filters, today).OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Number);
        var result = await gridQuery.ExecuteAsync(ordered, EightDListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        List<Guid> ids = result.IsValues ? [] : [.. result.Page!.Items.Select(x => x.Id)];
        var linked = await links.ListAsync(x => ids.Contains(x.EightDId), cancellationToken).ConfigureAwait(false);
        var ncrIds = linked.Select(x => x.NcrId).Distinct().ToList();
        var ncrs = (await nonconformities.ListAsync(x => ncrIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var counts = (await actions.ListAsync(x => ids.Contains(x.EightDId), cancellationToken).ConfigureAwait(false))
            .GroupBy(x => x.EightDId)
            .ToDictionary(x => x.Key, x => x.Count());
        return result.Map(report => book.Summarize(
            report,
            linked.Where(x => x.EightDId == report.Id && ncrs.ContainsKey(x.NcrId)).Select(x => ncrs[x.NcrId]),
            counts.GetValueOrDefault(report.Id),
            today));
    }
}
