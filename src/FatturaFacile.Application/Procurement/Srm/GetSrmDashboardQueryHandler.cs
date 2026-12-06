// <copyright file="GetSrmDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// Handles <see cref="GetSrmDashboardQuery"/> (Laravel "SrmController::dashboard").
/// </summary>
/// <param name="builder">The dashboard builder.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class GetSrmDashboardQueryHandler(SrmDashboardBuilder builder, ITenantCalendar calendar)
    : IRequestHandler<GetSrmDashboardQuery, SrmDashboardDto>
{
    /// <inheritdoc/>
    public Task<SrmDashboardDto> Handle(GetSrmDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SrmDashboardDto> HandleCoreAsync(GetSrmDashboardQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await builder.BuildAsync(ProcurementPeriod.Resolve(request.Input, today), today, cancellationToken).ConfigureAwait(false);
    }
}
