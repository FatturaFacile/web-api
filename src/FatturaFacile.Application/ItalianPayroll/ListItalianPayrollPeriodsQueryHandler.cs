// <copyright file="ListItalianPayrollPeriodsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Handles <see cref="ListItalianPayrollPeriodsQuery"/>.</summary>
/// <param name="periods">The periods.</param>
/// <param name="imports">The accounting imports.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListItalianPayrollPeriodsQueryHandler(
    IRepository<ItalianPayrollPeriod> periods,
    IRepository<ItalianPayrollAccountingImport> imports,
    IGridQuery gridQuery,
    IMapper mapper)
    : IRequestHandler<ListItalianPayrollPeriodsQuery, GridResult<ItalianPayrollPeriodDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ItalianPayrollPeriodDto>> Handle(ListItalianPayrollPeriodsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ItalianPayrollPeriodDto>> HandleCoreAsync(ListItalianPayrollPeriodsQuery request, CancellationToken cancellationToken)
    {
        var ordered = periods.Query().OrderByDescending(p => p.Year).ThenByDescending(p => p.Month).ThenBy(p => p.Id);
        var result = await gridQuery.ExecuteAsync(ordered, ItalianPayrollListing.Periods, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var imported = (await imports.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).Select(i => i.PayrollPeriodId).ToHashSet();
        return result.Map(period => mapper.Map<ItalianPayrollPeriodDto>(period) with { AccountingImported = imported.Contains(period.Id) });
    }
}
