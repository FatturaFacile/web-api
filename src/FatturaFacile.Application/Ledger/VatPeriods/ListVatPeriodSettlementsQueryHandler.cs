// <copyright file="ListVatPeriodSettlementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// Handles <see cref="ListVatPeriodSettlementsQuery"/>: needs accounting access (Laravel policy "viewAny").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="periods">The period settlement repository.</param>
public sealed class ListVatPeriodSettlementsQueryHandler(LedgerAccountingAccess access, IRepository<VatSettlementPeriod> periods)
    : IRequestHandler<ListVatPeriodSettlementsQuery, IReadOnlyList<VatPeriodSettlementDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<VatPeriodSettlementDto>> Handle(ListVatPeriodSettlementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<VatPeriodSettlementDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var rows = await periods.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(p => p.PeriodTo).ThenByDescending(p => p.Id).Select(p => VatPeriodSettlementDto.From(p, withCalculation: false))];
    }
}
