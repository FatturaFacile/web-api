// <copyright file="CalculateTaxSettlementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Handles <see cref="CalculateTaxSettlementCommand"/>: needs accounting access (Laravel policy "calculate"), calculates the
/// settlement of the period and saves it.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="service">The calculation service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CalculateTaxSettlementCommandHandler(LedgerAccountingAccess access, VatSettlementCalculationService service, IUnitOfWork unitOfWork)
    : IRequestHandler<CalculateTaxSettlementCommand, VatSettlementDto>
{
    /// <inheritdoc/>
    public Task<VatSettlementDto> Handle(CalculateTaxSettlementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VatSettlementDto> HandleCoreAsync(CalculateTaxSettlementCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var settlement = await service.CalculateAsync(request, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return VatSettlementDto.From(settlement);
    }
}
