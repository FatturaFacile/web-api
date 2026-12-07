// <copyright file="PreviewVatPeriodSettlementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using MediatR;

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// Handles <see cref="PreviewVatPeriodSettlementQuery"/>: needs accounting access (Laravel policy "calculate").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="service">The period settlement service.</param>
public sealed class PreviewVatPeriodSettlementQueryHandler(LedgerAccountingAccess access, VatPeriodSettlementService service)
    : IRequestHandler<PreviewVatPeriodSettlementQuery, VatSettlementDto>
{
    /// <inheritdoc/>
    public Task<VatSettlementDto> Handle(PreviewVatPeriodSettlementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VatSettlementDto> HandleCoreAsync(PreviewVatPeriodSettlementQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        return await service.PreviewAsync(request.PeriodType!, request.Year.GetValueOrDefault(), request.Period.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
    }
}
