// <copyright file="CreateFiscalPeriodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Handles <see cref="CreateFiscalPeriodCommand"/>.
/// </summary>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateFiscalPeriodCommandHandler(IRepository<FiscalPeriod> periods, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateFiscalPeriodCommand, FiscalPeriodDto>
{
    /// <inheritdoc/>
    public Task<FiscalPeriodDto> Handle(CreateFiscalPeriodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalPeriodDto> HandleCoreAsync(CreateFiscalPeriodCommand command, CancellationToken cancellationToken)
    {
        var period = new FiscalPeriod(
            command.FiscalYearId.Value.GetValueOrDefault(),
            command.PeriodNumber.Value.GetValueOrDefault(),
            command.PeriodName.Value ?? string.Empty,
            command.StartDate.Value.GetValueOrDefault(),
            command.EndDate.Value.GetValueOrDefault());
        await periods.AddAsync(period, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return FiscalPeriodDto.From(period);
    }
}
