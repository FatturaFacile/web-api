// <copyright file="ListLedgerEntriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Ledger;

/// <summary>Handles <see cref="ListLedgerEntriesQuery"/>.</summary>
/// <param name="entries">The postings.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListLedgerEntriesQueryHandler(IRepository<ControllingLedgerEntry> entries, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListLedgerEntriesQuery, GridResult<LedgerEntryDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<LedgerEntryDto>> Handle(ListLedgerEntriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<LedgerEntryDto>> HandleCoreAsync(ListLedgerEntriesQuery request, CancellationToken cancellationToken)
    {
        var selection = request.Filter.Apply(entries.Query()).OrderByDescending(e => e.PostingDate).ThenByDescending(e => e.Id);
        var result = await gridQuery.ExecuteAsync(selection, LedgerEntryListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<LedgerEntryDto>);
    }
}
