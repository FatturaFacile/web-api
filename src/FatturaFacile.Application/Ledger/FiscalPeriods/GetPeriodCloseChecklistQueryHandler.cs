// <copyright file="GetPeriodCloseChecklistQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Handles <see cref="GetPeriodCloseChecklistQuery"/>.
/// </summary>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="checklist">The close checklist.</param>
public sealed class GetPeriodCloseChecklistQueryHandler(IRepository<FiscalPeriod> periods, PeriodCloseChecklistService checklist)
    : IRequestHandler<GetPeriodCloseChecklistQuery, PeriodCloseChecklistDto>
{
    /// <inheritdoc/>
    public Task<PeriodCloseChecklistDto> Handle(GetPeriodCloseChecklistQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PeriodCloseChecklistDto> HandleCoreAsync(GetPeriodCloseChecklistQuery request, CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.PeriodMissing();
        return await checklist.ChecklistAsync(period, cancellationToken).ConfigureAwait(false);
    }
}
