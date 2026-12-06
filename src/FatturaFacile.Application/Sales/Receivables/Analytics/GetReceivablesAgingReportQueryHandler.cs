// <copyright file="GetReceivablesAgingReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Handles <see cref="GetReceivablesAgingReportQuery"/>.
/// </summary>
/// <param name="builder">The report builder.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class GetReceivablesAgingReportQueryHandler(ReceivablesAgingReportBuilder builder, ITenantCalendar calendar)
    : IRequestHandler<GetReceivablesAgingReportQuery, ReceivablesAgingReportDto>
{
    /// <inheritdoc/>
    public Task<ReceivablesAgingReportDto> Handle(GetReceivablesAgingReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReceivablesAgingReportDto> HandleCoreAsync(GetReceivablesAgingReportQuery request, CancellationToken cancellationToken)
    {
        var asOf = ReceivablesQueryRules.ReadDate(request.AsOf) ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await builder.BuildAsync(asOf, request.CustomerId, cancellationToken).ConfigureAwait(false);
    }
}
