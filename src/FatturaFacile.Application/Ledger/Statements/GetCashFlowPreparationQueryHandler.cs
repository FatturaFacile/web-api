// <copyright file="GetCashFlowPreparationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Handles <see cref="GetCashFlowPreparationQuery"/>.
/// </summary>
/// <param name="calendar">The fiscal calendar lookups.</param>
/// <param name="service">The cash flow service.</param>
public sealed class GetCashFlowPreparationQueryHandler(StatementCalendar calendar, CashFlowService service)
    : IRequestHandler<GetCashFlowPreparationQuery, CashFlowDto>
{
    /// <inheritdoc/>
    public Task<CashFlowDto> Handle(GetCashFlowPreparationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CashFlowDto> HandleCoreAsync(GetCashFlowPreparationQuery query, CancellationToken cancellationToken)
    {
        var period = await calendar.PeriodAsync(query.FiscalPeriodId!.Value, cancellationToken).ConfigureAwait(false);
        var scope = new CashFlowScope(period.Id, FiscalYearId: null, period.StartDate, period.EndDate);
        return await service.BuildAsync(scope, query.PresentationCurrency, cancellationToken).ConfigureAwait(false);
    }
}
