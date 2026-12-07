// <copyright file="GetFinancialRatiosQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Handles <see cref="GetFinancialRatiosQuery"/>.
/// </summary>
/// <param name="calendar">The fiscal calendar lookups.</param>
/// <param name="service">The ratios service.</param>
public sealed class GetFinancialRatiosQueryHandler(StatementCalendar calendar, FinancialRatiosService service)
    : IRequestHandler<GetFinancialRatiosQuery, FinancialRatiosDto>
{
    /// <inheritdoc/>
    public Task<FinancialRatiosDto> Handle(GetFinancialRatiosQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FinancialRatiosDto> HandleCoreAsync(GetFinancialRatiosQuery query, CancellationToken cancellationToken)
    {
        var year = await calendar.YearAsync(query.FiscalYearId!.Value, cancellationToken).ConfigureAwait(false);
        return await service.BuildAsync(year, cancellationToken).ConfigureAwait(false);
    }
}
