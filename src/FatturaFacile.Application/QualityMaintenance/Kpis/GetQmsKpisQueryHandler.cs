// <copyright file="GetQmsKpisQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>Handles <see cref="GetQmsKpisQuery"/>.</summary>
/// <param name="calculator">The calculator.</param>
/// <param name="calendar">The tenant calendar.</param>
public sealed class GetQmsKpisQueryHandler(QmsKpiCalculator calculator, ITenantCalendar calendar) : IRequestHandler<GetQmsKpisQuery, QmsKpiDto>
{
    /// <inheritdoc/>
    public Task<QmsKpiDto> Handle(GetQmsKpisQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QmsKpiDto> HandleCoreAsync(GetQmsKpisQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await calculator.CalculateAsync(QmcKpiPeriod.Of(request.From, request.To, today), today, cancellationToken).ConfigureAwait(false);
    }
}
