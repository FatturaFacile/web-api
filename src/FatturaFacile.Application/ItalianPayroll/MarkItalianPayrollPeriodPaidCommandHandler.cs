// <copyright file="MarkItalianPayrollPeriodPaidCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>
/// Handles <see cref="MarkItalianPayrollPeriodPaidCommand"/>: the payslips must be imported and the accounting figures recorded. A month that is
/// already paid is answered as it is.
/// </summary>
/// <param name="periods">The periods.</param>
/// <param name="imports">The accounting imports.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="actor">The acting user.</param>
public sealed class MarkItalianPayrollPeriodPaidCommandHandler(
    IRepository<ItalianPayrollPeriod> periods,
    IRepository<ItalianPayrollAccountingImport> imports,
    IMapper mapper,
    ClosingActor actor)
    : IRequestHandler<MarkItalianPayrollPeriodPaidCommand, ItalianPayrollPeriodDto>
{
    /// <inheritdoc/>
    public Task<ItalianPayrollPeriodDto> Handle(MarkItalianPayrollPeriodPaidCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianPayrollPeriodDto> HandleCoreAsync(MarkItalianPayrollPeriodPaidCommand request, CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(request.PeriodId, cancellationToken).ConfigureAwait(false) ?? throw ItalianPayrollErrors.PeriodNotFound();
        ItalianPayrollMonth.Require(period, ItalianPayrollPeriodStatuses.CedoliniImported, ItalianPayrollPeriodStatuses.Paid);
        var imported = await imports.AnyAsync(i => i.PayrollPeriodId == period.Id, cancellationToken).ConfigureAwait(false);
        if (!imported)
        {
            throw ItalianPayrollErrors.AccountingRequired();
        }

        if (!string.Equals(period.Status, ItalianPayrollPeriodStatuses.Paid, StringComparison.Ordinal))
        {
            period.Status = ItalianPayrollPeriodStatuses.Paid;
            period.PaidAt = actor.UtcNow;
            periods.Update(period);
        }

        return mapper.Map<ItalianPayrollPeriodDto>(period) with { AccountingImported = true };
    }
}
