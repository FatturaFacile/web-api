// <copyright file="GetVatPeriodSettlementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// Handles <see cref="GetVatPeriodSettlementQuery"/>: needs accounting access (Laravel policy "viewAny"); a period settlement of
/// another tenant does not exist.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="periods">The period settlement repository.</param>
public sealed class GetVatPeriodSettlementQueryHandler(LedgerAccountingAccess access, IRepository<VatSettlementPeriod> periods)
    : IRequestHandler<GetVatPeriodSettlementQuery, VatPeriodSettlementDto>
{
    /// <inheritdoc/>
    public Task<VatPeriodSettlementDto> Handle(GetVatPeriodSettlementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VatPeriodSettlementDto> HandleCoreAsync(GetVatPeriodSettlementQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var period = await periods.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw VatPeriodSettlementErrors.Missing();
        return VatPeriodSettlementDto.From(period, withCalculation: true);
    }
}
