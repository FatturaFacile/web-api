// <copyright file="GetProcurementPriceVarianceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Procurement.Analytics;

/// <summary>
/// Handles <see cref="GetProcurementPriceVarianceQuery"/>.
/// </summary>
/// <param name="reader">The analytics reader.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class GetProcurementPriceVarianceQueryHandler(ProcurementAnalyticsReader reader, ITenantCalendar calendar)
    : IRequestHandler<GetProcurementPriceVarianceQuery, IReadOnlyList<PriceVarianceRowDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PriceVarianceRowDto>> Handle(GetProcurementPriceVarianceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PriceVarianceRowDto>> HandleCoreAsync(GetProcurementPriceVarianceQuery request, CancellationToken cancellationToken)
    {
        var period = ProcurementPeriod.Resolve(request.Input, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));
        return await reader.PriceVarianceAsync(period, cancellationToken).ConfigureAwait(false);
    }
}
