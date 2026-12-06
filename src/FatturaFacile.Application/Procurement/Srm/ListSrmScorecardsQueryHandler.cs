// <copyright file="ListSrmScorecardsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// Handles <see cref="ListSrmScorecardsQuery"/> (Laravel "SrmController::scorecards").
/// </summary>
/// <param name="ranking">The supplier ranking.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class ListSrmScorecardsQueryHandler(SupplierRanking ranking, ITenantCalendar calendar)
    : IRequestHandler<ListSrmScorecardsQuery, GridPagedResult<SrmSupplierRatingDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<SrmSupplierRatingDto>> Handle(ListSrmScorecardsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<SrmSupplierRatingDto>> HandleCoreAsync(ListSrmScorecardsQuery request, CancellationToken cancellationToken)
    {
        var period = ProcurementPeriod.Resolve(request.Period, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));
        var rows = await ranking.RankAsync(period, cancellationToken).ConfigureAwait(false);
        return SrmScorecardListing.Page(rows, request);
    }
}
