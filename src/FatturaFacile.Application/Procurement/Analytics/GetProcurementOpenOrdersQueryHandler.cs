// <copyright file="GetProcurementOpenOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Procurement.Analytics;

/// <summary>
/// Handles <see cref="GetProcurementOpenOrdersQuery"/>.
/// </summary>
/// <param name="reader">The analytics reader.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class GetProcurementOpenOrdersQueryHandler(ProcurementAnalyticsReader reader, ITenantCalendar calendar)
    : IRequestHandler<GetProcurementOpenOrdersQuery, IReadOnlyList<OpenOrderDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<OpenOrderDto>> Handle(GetProcurementOpenOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<OpenOrderDto>> HandleCoreAsync(CancellationToken cancellationToken) =>
        await reader.OpenOrdersAsync(await calendar.TodayAsync(cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
}
