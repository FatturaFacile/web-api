// <copyright file="GetFiscalYearQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// Handles <see cref="GetFiscalYearQuery"/>.
/// </summary>
/// <param name="years">The fiscal year repository.</param>
/// <param name="periods">The fiscal period repository.</param>
public sealed class GetFiscalYearQueryHandler(IRepository<FiscalYear> years, IRepository<FiscalPeriod> periods)
    : IRequestHandler<GetFiscalYearQuery, FiscalYearDto>
{
    /// <inheritdoc/>
    public Task<FiscalYearDto> Handle(GetFiscalYearQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalYearDto> HandleCoreAsync(GetFiscalYearQuery request, CancellationToken cancellationToken)
    {
        var year = await years.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.YearMissing();
        var yearId = year.Id;
        return FiscalYearDto.From(year, await periods.ListAsync(p => p.FiscalYearId == yearId, cancellationToken).ConfigureAwait(false));
    }
}
