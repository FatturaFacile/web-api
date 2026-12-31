// <copyright file="GetTrialBalanceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Handles <see cref="GetTrialBalanceQuery"/> with the trial balance report over the days of the period.
/// </summary>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="sender">The mediator.</param>
public sealed class GetTrialBalanceQueryHandler(IRepository<FiscalPeriod> periods, ISender sender)
    : IRequestHandler<GetTrialBalanceQuery, TrialBalanceReportDto>
{
    /// <inheritdoc/>
    public Task<TrialBalanceReportDto> Handle(GetTrialBalanceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TrialBalanceReportDto> HandleCoreAsync(GetTrialBalanceQuery query, CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(query.PeriodId, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.PeriodMissing();
        return await sender.Send(
            new GetTrialBalanceReportQuery { From = period.StartDate, To = period.EndDate, Ledger = period.LedgerType },
            cancellationToken).ConfigureAwait(false);
    }
}
