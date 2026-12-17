// <copyright file="ListQmcNcrsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>Handles <see cref="ListQmcNcrsQuery"/>.</summary>
/// <param name="book">The book.</param>
/// <param name="records">The non-conformities.</param>
/// <param name="details">The details.</param>
/// <param name="gridQuery">The grid.</param>
public sealed class ListQmcNcrsQueryHandler(NcrBook book, IRepository<QualityNonconformity> records, IRepository<QmcNcrDetail> details, IGridQuery gridQuery)
    : IRequestHandler<ListQmcNcrsQuery, GridResult<QmcNcrDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<QmcNcrDto>> Handle(ListQmcNcrsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<QualityNonconformity> Select(IQueryable<QualityNonconformity> query, NcrFilters filters)
    {
        if (filters.Status is { } status)
        {
            query = query.Where(x => x.Status == status);
        }

        if (filters.Severity is { } severity)
        {
            query = query.Where(x => x.Severity == severity);
        }

        if (filters.Source is { } source)
        {
            query = query.Where(x => x.Source == source);
        }

        if (filters.OwnerId is { } owner)
        {
            query = query.Where(x => x.OwnerId == owner);
        }

        if (filters.From is { } from)
        {
            query = query.Where(x => x.DetectedAt >= from);
        }

        if (filters.To is { } to)
        {
            query = query.Where(x => x.DetectedAt <= to);
        }

        return filters.Search is { } search ? Search(query, search.Trim().ToLowerInvariant()) : query;
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<QualityNonconformity> Search(IQueryable<QualityNonconformity> query, string term) =>
        query.Where(x => x.Number.ToLower().Contains(term) || x.Title.ToLower().Contains(term));

    private IQueryable<QualityNonconformity> SelectByDetail(IQueryable<QualityNonconformity> query, NcrFilters filters, DateOnly today)
    {
        if (filters is { ExtendedStatus: null, ProductId: null, LotNumber: null, Overdue: false })
        {
            return query;
        }

        var matching = details.Query();
        if (filters.ExtendedStatus is { } extended)
        {
            matching = matching.Where(x => x.ExtendedStatus == extended);
        }

        if (filters.ProductId is { } product)
        {
            matching = matching.Where(x => x.ProductId == product);
        }

        if (filters.LotNumber is { } lot)
        {
            matching = matching.Where(x => x.LotNumber == lot);
        }

        if (filters.Overdue)
        {
            var open = QualityVocabulary.OpenStatuses;
            matching = matching.Where(x => x.DueDate < today);
            query = query.Where(x => open.Contains(x.Status));
        }

        var ids = matching.Select(x => x.NcrId);
        return query.Where(x => ids.Contains(x.Id));
    }

    private async Task<GridResult<QmcNcrDto>> HandleCoreAsync(ListQmcNcrsQuery request, CancellationToken cancellationToken)
    {
        var today = await book.Records.TodayAsync(cancellationToken).ConfigureAwait(false);
        var ordered = SelectByDetail(Select(records.Query(), request.Filters), request.Filters, today)
            .OrderByDescending(x => x.DetectedAt)
            .ThenByDescending(x => x.Number);
        var result = await gridQuery.ExecuteAsync(ordered, NonconformityListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        List<Guid> ids = result.IsValues ? [] : [.. result.Page!.Items.Select(x => x.Id)];
        var found = (await details.ListAsync(x => ids.Contains(x.NcrId), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.NcrId);
        return result.Map(x => book.Summarize(x, found.GetValueOrDefault(x.Id), today));
    }
}
