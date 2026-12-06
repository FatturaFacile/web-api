// <copyright file="GetPayablesAgingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Builds the payables aging without detail lines (the client contract).
/// </summary>
/// <param name="reader">The aging reader.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class GetPayablesAgingQueryHandler(PayablesAgingReader reader, ITenantCalendar calendar)
    : IRequestHandler<GetPayablesAgingQuery, PayablesAgingDto>
{
    /// <inheritdoc />
    public Task<PayablesAgingDto> Handle(GetPayablesAgingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayablesAgingDto> HandleCoreAsync(GetPayablesAgingQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter;
        var asOf = PayableInputs.Day(filter.AsOf) ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var report = await reader.ReportAsync(asOf, PayableInputs.Id(filter.SupplierId), PayableInputs.Text(filter.Currency), withDetail: false, cancellationToken).ConfigureAwait(false);
        return PayablesAgingPresenter.Map(report);
    }
}
