// <copyright file="GetFiscalPeriodQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Handles <see cref="GetFiscalPeriodQuery"/>.
/// </summary>
/// <param name="periods">The fiscal period repository.</param>
public sealed class GetFiscalPeriodQueryHandler(IRepository<FiscalPeriod> periods) : IRequestHandler<GetFiscalPeriodQuery, FiscalPeriodDto>
{
    /// <inheritdoc/>
    public Task<FiscalPeriodDto> Handle(GetFiscalPeriodQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalPeriodDto> HandleCoreAsync(GetFiscalPeriodQuery request, CancellationToken cancellationToken) =>
        FiscalPeriodDto.From(await periods.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.PeriodMissing());
}
