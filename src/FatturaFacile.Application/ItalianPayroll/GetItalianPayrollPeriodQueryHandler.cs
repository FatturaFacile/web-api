// <copyright file="GetItalianPayrollPeriodQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Handles <see cref="GetItalianPayrollPeriodQuery"/>.</summary>
/// <param name="periods">The periods.</param>
/// <param name="imports">The accounting imports.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetItalianPayrollPeriodQueryHandler(
    IRepository<ItalianPayrollPeriod> periods,
    IRepository<ItalianPayrollAccountingImport> imports,
    IMapper mapper)
    : IRequestHandler<GetItalianPayrollPeriodQuery, ItalianPayrollPeriodDto>
{
    /// <inheritdoc/>
    public Task<ItalianPayrollPeriodDto> Handle(GetItalianPayrollPeriodQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianPayrollPeriodDto> HandleCoreAsync(GetItalianPayrollPeriodQuery request, CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ItalianPayrollErrors.PeriodNotFound();
        var imported = await imports.AnyAsync(i => i.PayrollPeriodId == period.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<ItalianPayrollPeriodDto>(period) with { AccountingImported = imported };
    }
}
