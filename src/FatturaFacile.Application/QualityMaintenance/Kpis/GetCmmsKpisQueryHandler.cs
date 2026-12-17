// <copyright file="GetCmmsKpisQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>Handles <see cref="GetCmmsKpisQuery"/>.</summary>
/// <param name="calculator">The calculator.</param>
/// <param name="calendar">The tenant calendar.</param>
public sealed class GetCmmsKpisQueryHandler(CmmsKpiCalculator calculator, ITenantCalendar calendar) : IRequestHandler<GetCmmsKpisQuery, CmmsKpiDto>
{
    /// <inheritdoc/>
    public Task<CmmsKpiDto> Handle(GetCmmsKpisQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsKpiDto> HandleCoreAsync(GetCmmsKpisQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await calculator.CalculateAsync(QmcKpiPeriod.Of(request.From, request.To, today), today, cancellationToken).ConfigureAwait(false);
    }
}
