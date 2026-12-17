// <copyright file="ListQualityEightDsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.QualityMaintenance.EightD;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Handles <see cref="ListQualityEightDsQuery"/>.</summary>
/// <param name="book">The 8D book.</param>
/// <param name="reports">The reports.</param>
/// <param name="links">The NCR links.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListQualityEightDsQueryHandler(
    QualityEightDBook book,
    IRepository<QmcEightDReport> reports,
    IRepository<QmcEightDNcr> links,
    IGridQuery gridQuery) : IRequestHandler<ListQualityEightDsQuery, GridResult<QualityEightDDto>>
{
    /// <inheritdoc />
    public Task<GridResult<QualityEightDDto>> Handle(ListQualityEightDsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private IQueryable<QmcEightDReport> Select(ListQualityEightDsQuery request)
    {
        var query = reports.Query();
        if (string.Equals(request.Status, QualityEightDVocabulary.Closed, StringComparison.Ordinal))
        {
            var closed = QualityEightDVocabulary.ClosedStatuses;
            query = query.Where(x => closed.Contains(x.Status));
        }
        else if (request.Status is { } status)
        {
            query = query.Where(x => x.Status == status);
        }

        if (request.Discipline is { } discipline)
        {
            var number = int.TryParse(discipline.TrimStart('d', 'D'), NumberStyles.None, CultureInfo.InvariantCulture, out var parsed) ? parsed : 0;
            query = query.Where(x => x.CurrentDiscipline == number);
        }

        if (request.LeadOwnerId is { } leader)
        {
            query = query.Where(x => x.LeaderId == leader);
        }

        if (request.NcrId is { } ncr)
        {
            var ids = links.Query().Where(x => x.NcrId == ncr).Select(x => x.EightDId);
            query = query.Where(x => ids.Contains(x.Id));
        }

        return query;
    }

    private async Task<GridResult<QualityEightDDto>> HandleCoreAsync(ListQualityEightDsQuery request, CancellationToken cancellationToken)
    {
        var ordered = Select(request).OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Number);
        var result = await gridQuery.ExecuteAsync(ordered, EightDListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var described = new Dictionary<Guid, QualityEightDDto>();
        foreach (var report in result.IsValues ? [] : result.Page!.Items)
        {
            described[report.Id] = await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
        }

        return result.Map(report => described[report.Id]);
    }
}
