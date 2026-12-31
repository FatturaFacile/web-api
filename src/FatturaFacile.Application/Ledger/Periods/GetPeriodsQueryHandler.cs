// <copyright file="GetPeriodsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Handles <see cref="GetPeriodsQuery"/>.
/// </summary>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetPeriodsQueryHandler(IRepository<FiscalPeriod> periods, IMapper mapper)
    : IRequestHandler<GetPeriodsQuery, IReadOnlyList<AccountingPeriodDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AccountingPeriodDto>> Handle(GetPeriodsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AccountingPeriodDto>> HandleCoreAsync(GetPeriodsQuery query, CancellationToken cancellationToken)
    {
        var yearId = query.FiscalYearId;
        var ledger = query.LedgerType;
        var status = query.Status;
        IEnumerable<FiscalPeriod> found = await periods.ListAsync(p => yearId == null || p.FiscalYearId == yearId, cancellationToken).ConfigureAwait(false);
        if (ledger is not null)
        {
            found = found.Where(p => string.Equals(p.LedgerType, ledger, StringComparison.Ordinal));
        }

        if (status is not null)
        {
            found = found.Where(p => string.Equals(p.Status, status, StringComparison.Ordinal));
        }

        return mapper.Map<List<AccountingPeriodDto>>(found.OrderBy(p => p.StartDate).ThenBy(p => p.PeriodNumber));
    }
}
