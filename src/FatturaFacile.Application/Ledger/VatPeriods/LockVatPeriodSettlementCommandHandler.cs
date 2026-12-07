// <copyright file="LockVatPeriodSettlementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// Handles <see cref="LockVatPeriodSettlementCommand"/>: needs accounting access (Laravel policy "calculate").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="service">The period settlement service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class LockVatPeriodSettlementCommandHandler(LedgerAccountingAccess access, VatPeriodSettlementService service, IUnitOfWork unitOfWork)
    : IRequestHandler<LockVatPeriodSettlementCommand, VatPeriodSettlementDto>
{
    /// <inheritdoc/>
    public Task<VatPeriodSettlementDto> Handle(LockVatPeriodSettlementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VatPeriodSettlementDto> HandleCoreAsync(LockVatPeriodSettlementCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var locked = await service.LockAsync(request.PeriodType!, request.Year.GetValueOrDefault(), request.Period.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return VatPeriodSettlementDto.From(locked, withCalculation: true);
    }
}
