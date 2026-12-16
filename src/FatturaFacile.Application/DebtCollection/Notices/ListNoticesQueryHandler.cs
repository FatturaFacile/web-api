// <copyright file="ListNoticesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Handles <see cref="ListNoticesQuery"/>.</summary>
/// <param name="notices">The notices.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="reader">The notice reader.</param>
public sealed class ListNoticesQueryHandler(IRepository<DunningNotice> notices, IGridQuery gridQuery, NoticeReader reader)
    : IRequestHandler<ListNoticesQuery, GridResult<NoticeDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<NoticeDto>> Handle(ListNoticesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<DunningNotice> Filter(IQueryable<DunningNotice> query, NoticeFilters filters)
    {
        if (DebtFilterRules.Id(filters.CustomerId.Value) is { } customer)
        {
            query = query.Where(n => n.CustomerId == customer);
        }

        if (filters.Status.Value is { Length: > 0 } status)
        {
            query = query.Where(n => n.Status == status);
        }

        if (int.TryParse(filters.Level.Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var level))
        {
            query = query.Where(n => n.Level == level);
        }

        if (filters.Kind.Value is { Length: > 0 } kind)
        {
            query = query.Where(n => n.Kind == kind);
        }

        return DebtFilterRules.Id(filters.BatchId.Value) is { } batch ? query.Where(n => n.BatchId == batch) : query;
    }

    private async Task<GridResult<NoticeDto>> HandleCoreAsync(ListNoticesQuery request, CancellationToken cancellationToken)
    {
        var source = Filter(notices.Query(), request.Filters).OrderByDescending(n => n.IssuedOn).ThenByDescending(n => n.Number);
        var result = await gridQuery.ExecuteAsync(source, NoticeGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<NoticeDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<NoticeDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
