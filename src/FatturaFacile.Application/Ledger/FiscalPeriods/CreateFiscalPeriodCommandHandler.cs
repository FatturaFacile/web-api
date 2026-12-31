// <copyright file="CreateFiscalPeriodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Ledger.Periods;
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

    /// <summary>
    /// Tells whether two periods of a year take the same number or the same days. The adjustment period shares days with the last
    /// regular one, so only regular periods are compared by their days.
    /// </summary>
    /// <param name="added">The period to add.</param>
    /// <param name="existing">A period of the year.</param>
    /// <returns><see langword="true"/> when they clash.</returns>
    private static bool Clashes(FiscalPeriod added, FiscalPeriod existing) =>
        existing.PeriodNumber == added.PeriodNumber
        || (!added.IsSpecial && !existing.IsSpecial && PeriodSequence.Overlaps(added.StartDate, added.EndDate, existing.StartDate, existing.EndDate));

    private async Task<FiscalPeriodDto> HandleCoreAsync(CreateFiscalPeriodCommand command, CancellationToken cancellationToken)
    {
        var period = new FiscalPeriod(
            command.FiscalYearId.Value.GetValueOrDefault(),
            command.PeriodNumber.Value.GetValueOrDefault(),
            command.PeriodName.Value ?? string.Empty,
            command.StartDate.Value.GetValueOrDefault(),
            command.EndDate.Value.GetValueOrDefault());
        var yearId = period.FiscalYearId;
        var existing = await periods.ListAsync(p => p.FiscalYearId == yearId, cancellationToken).ConfigureAwait(false);
        if (existing.Any(other => Clashes(period, other)))
        {
            throw PeriodErrors.OverlappingPeriod();
        }

        await periods.AddAsync(period, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return FiscalPeriodDto.From(period);
    }
}
