// <copyright file="CalculateRebateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Accruals;

/// <summary>
/// Handles <see cref="CalculateRebateCommand"/>.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="service">The accrual service.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CalculateRebateCommandHandler(IRepository<RebateAgreement> agreements, RebateAccrualService service, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<CalculateRebateCommand, RebateCalculationDto>
{
    /// <inheritdoc/>
    public Task<RebateCalculationDto> Handle(CalculateRebateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RebateCalculationDto> HandleCoreAsync(CalculateRebateCommand command, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(command.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw RebateErrors.AgreementNotFound();
        var asOf = command.AsOf.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var result = await service.CalculateAsync(agreement, asOf, accrualRunId: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RebateCalculationDto(result.Accrual is null ? null : RebatePresenter.Present(result.Accrual), result.BaseAmount, result.CumulativeRebate, result.PreviouslyAccrued, result.Delta);
    }
}
