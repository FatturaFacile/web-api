// <copyright file="GetProcurementSpendQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Procurement.Analytics;

/// <summary>
/// Handles <see cref="GetProcurementSpendQuery"/>.
/// </summary>
/// <param name="reader">The analytics reader.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class GetProcurementSpendQueryHandler(ProcurementAnalyticsReader reader, ITenantCalendar calendar)
    : IRequestHandler<GetProcurementSpendQuery, IReadOnlyList<SpendRowDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SpendRowDto>> Handle(GetProcurementSpendQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SpendRowDto>> HandleCoreAsync(GetProcurementSpendQuery request, CancellationToken cancellationToken)
    {
        var period = ProcurementPeriod.Resolve(request.Input, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));
        return await reader.SpendAsync(period, request.Input.Dimension.Value, cancellationToken).ConfigureAwait(false);
    }
}
