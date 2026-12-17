// <copyright file="ListInstrumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Handles <see cref="ListInstrumentsQuery"/>.</summary>
/// <param name="book">The instrument book.</param>
/// <param name="instruments">The instruments.</param>
/// <param name="records">The non-conformity book, used for the company date.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListInstrumentsQueryHandler(InstrumentBook book, IRepository<QualityInstrument> instruments, NonconformityBook records, IGridQuery gridQuery) : IRequestHandler<ListInstrumentsQuery, GridResult<InstrumentDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<InstrumentDto>> Handle(ListInstrumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<InstrumentDto>> HandleCoreAsync(ListInstrumentsQuery request, CancellationToken cancellationToken)
    {
        var today = await records.TodayAsync(cancellationToken).ConfigureAwait(false);
        var query = instruments.Query();
        if (request.Status is { } status)
        {
            query = query.Where(x => x.Status == status);
        }

        if (string.Equals(request.Calibration, "overdue", StringComparison.Ordinal))
        {
            query = query.Where(x => x.Status == QualityVocabulary.ActiveStatus && (x.NextDueOn == null || x.NextDueOn < today));
        }
        else if (string.Equals(request.Calibration, "due_soon", StringComparison.Ordinal))
        {
            var horizon = today.AddDays(InstrumentBook.DueSoonDays);
            query = query.Where(x => x.Status == QualityVocabulary.ActiveStatus && x.NextDueOn >= today && x.NextDueOn <= horizon);
        }

        var ordered = query.OrderBy(x => x.NextDueOn != null).ThenBy(x => x.NextDueOn).ThenBy(x => x.Code);
        var result = await gridQuery.ExecuteAsync(ordered, InstrumentListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(x => book.Describe(x, today));
    }
}
