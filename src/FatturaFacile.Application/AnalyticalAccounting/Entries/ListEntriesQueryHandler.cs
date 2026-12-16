// <copyright file="ListEntriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>Handles <see cref="ListEntriesQuery"/>.</summary>
/// <param name="entries">The entries.</param>
/// <param name="entryLines">The lines of the entries.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListEntriesQueryHandler(IRepository<AnalyticalEntry> entries, IRepository<AnalyticalEntryLine> entryLines, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListEntriesQuery, GridResult<EntryDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<EntryDto>> Handle(ListEntriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<EntryDto>> HandleCoreAsync(ListEntriesQuery request, CancellationToken cancellationToken)
    {
        var selection = request.Filter.Apply(entries.Query(), entryLines.Query())
            .OrderByDescending(e => e.PostingDate)
            .ThenByDescending(e => e.CreatedAt);
        var result = await gridQuery.ExecuteAsync(selection, EntryListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } paged)
        {
            return result.Map(entry => EntryDtoFactory.Create(mapper, entry, []));
        }

        var ids = paged.Items.Select(e => e.Id).ToList();
        var lines = await LinesAsync(ids, cancellationToken).ConfigureAwait(false);
        var byEntry = lines.ToLookup(l => l.AnalyticalEntryId);
        return result.Map(entry => EntryDtoFactory.Create(mapper, entry, byEntry[entry.Id]));
    }

    private Task<IReadOnlyList<AnalyticalEntryLine>> LinesAsync(List<Guid> ids, CancellationToken cancellationToken) =>
        ids.Count == 0
            ? Task.FromResult<IReadOnlyList<AnalyticalEntryLine>>([])
            : entryLines.ListAsync(l => ids.Contains(l.AnalyticalEntryId), cancellationToken);
}
