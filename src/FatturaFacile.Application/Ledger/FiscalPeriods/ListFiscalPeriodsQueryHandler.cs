// <copyright file="ListFiscalPeriodsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Handles <see cref="ListFiscalPeriodsQuery"/>.
/// </summary>
/// <param name="periods">The fiscal period repository.</param>
public sealed class ListFiscalPeriodsQueryHandler(IRepository<FiscalPeriod> periods) : IRequestHandler<ListFiscalPeriodsQuery, IReadOnlyList<FiscalPeriodDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<FiscalPeriodDto>> Handle(ListFiscalPeriodsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<FiscalPeriodDto>> HandleCoreAsync(ListFiscalPeriodsQuery request, CancellationToken cancellationToken)
    {
        IReadOnlyList<FiscalPeriod> list;
        if (string.IsNullOrWhiteSpace(request.FiscalYearId))
        {
            list = await periods.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        }
        else if (Guid.TryParse(request.FiscalYearId, out var yearId))
        {
            list = await periods.ListAsync(p => p.FiscalYearId == yearId, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            return [];
        }

        return [.. list.OrderBy(p => p.PeriodNumber).ThenBy(p => p.StartDate).Select(FiscalPeriodDto.From)];
    }
}
