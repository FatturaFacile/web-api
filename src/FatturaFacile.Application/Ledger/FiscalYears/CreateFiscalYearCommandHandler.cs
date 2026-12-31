// <copyright file="CreateFiscalYearCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// Handles <see cref="CreateFiscalYearCommand"/>.
/// </summary>
/// <param name="years">The fiscal year repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateFiscalYearCommandHandler(IRepository<FiscalYear> years, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateFiscalYearCommand, FiscalYearDto>
{
    /// <inheritdoc/>
    public Task<FiscalYearDto> Handle(CreateFiscalYearCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalYearDto> HandleCoreAsync(CreateFiscalYearCommand command, CancellationToken cancellationToken)
    {
        var year = new FiscalYear(command.YearCode.Value ?? string.Empty, command.StartDate.Value.GetValueOrDefault(), command.EndDate.Value.GetValueOrDefault());
        var ledger = year.LedgerType;
        var start = year.StartDate;
        var end = year.EndDate;
        if (await years.AnyAsync(y => y.LedgerType == ledger && y.StartDate <= end && start <= y.EndDate, cancellationToken).ConfigureAwait(false))
        {
            throw PeriodErrors.OverlappingYear();
        }

        await years.AddAsync(year, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return FiscalYearDto.From(year);
    }
}
