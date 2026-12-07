// <copyright file="CalculateWithholdingSettlementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// Handles <see cref="CalculateWithholdingSettlementCommand"/>: needs accounting access (Laravel policy "calculate").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="service">The calculation service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CalculateWithholdingSettlementCommandHandler(LedgerAccountingAccess access, WithholdingSettlementCalculationService service, IUnitOfWork unitOfWork)
    : IRequestHandler<CalculateWithholdingSettlementCommand, WithholdingSettlementDto>
{
    /// <inheritdoc/>
    public Task<WithholdingSettlementDto> Handle(CalculateWithholdingSettlementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WithholdingSettlementDto> HandleCoreAsync(CalculateWithholdingSettlementCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var calculated = await service.CalculateAsync(request.Year.GetValueOrDefault(), request.Month.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return WithholdingSettlementDto.From(calculated.Settlement, calculated.Lines);
    }
}
