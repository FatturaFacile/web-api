// <copyright file="GetLedgerAgingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Builds the payables aging of the supplier ledger (Laravel "PayablesAgingController::index"): "detail" defaults to on.
/// </summary>
/// <param name="reader">The aging reader.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class GetLedgerAgingQueryHandler(PayablesAgingReader reader, ITenantCalendar calendar)
    : IRequestHandler<GetLedgerAgingQuery, LedgerAgingDto>
{
    /// <inheritdoc />
    public Task<LedgerAgingDto> Handle(GetLedgerAgingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerAgingDto> HandleCoreAsync(GetLedgerAgingQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter;
        var asOf = PayableInputs.Day(filter.AsOf) ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var detail = PayableInputs.Flag(filter.Detail) ?? true;
        var report = await reader.ReportAsync(asOf, PayableInputs.Id(filter.SupplierId), PayableInputs.Text(filter.Currency), detail, cancellationToken).ConfigureAwait(false);
        return LedgerAgingPresenter.Map(report);
    }
}
