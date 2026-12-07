// <copyright file="GetCashFlowStatementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Handles <see cref="GetCashFlowStatementQuery"/>.
/// </summary>
/// <param name="calendar">The fiscal calendar lookups.</param>
/// <param name="service">The cash flow service.</param>
public sealed class GetCashFlowStatementQueryHandler(StatementCalendar calendar, CashFlowService service)
    : IRequestHandler<GetCashFlowStatementQuery, CashFlowDto>
{
    /// <inheritdoc/>
    public Task<CashFlowDto> Handle(GetCashFlowStatementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CashFlowDto> HandleCoreAsync(GetCashFlowStatementQuery query, CancellationToken cancellationToken)
    {
        var year = await calendar.YearAsync(query.FiscalYearId!.Value, cancellationToken).ConfigureAwait(false);
        var scope = new CashFlowScope(FiscalPeriodId: null, year.Id, year.StartDate, year.EndDate);
        return await service.BuildAsync(scope, presentationCurrency: null, cancellationToken).ConfigureAwait(false);
    }
}
