// <copyright file="VatPeriodSettlementService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// Previews and locks the VAT of a period (Laravel "VatPeriodSettlementService"). The figures come from the same calculation as the
/// tax settlements (<see cref="VatSettlementCalculationService"/>, reused as it is); locking keeps a snapshot of them as the
/// calculation of a <see cref="VatSettlementPeriod"/> that is linked to the tax settlement of the period when there is one. The
/// caller saves the changes.
/// </summary>
/// <param name="calculation">The VAT settlement calculation.</param>
/// <param name="periods">The period settlement repository.</param>
/// <param name="settlements">The VAT settlement repository.</param>
/// <param name="actor">The acting user.</param>
public sealed class VatPeriodSettlementService(
    VatSettlementCalculationService calculation,
    IRepository<VatSettlementPeriod> periods,
    IRepository<VatSettlement> settlements,
    ClosingActor actor)
{
    private static readonly JsonSerializerOptions Snapshot = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>
    /// Calculates a period without storing it.
    /// </summary>
    /// <param name="periodType">The periodicity.</param>
    /// <param name="year">The year.</param>
    /// <param name="period">The number of the month, quarter or half.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The calculation of the period.</returns>
    public Task<VatSettlementDto> PreviewAsync(string periodType, int year, int period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(periodType);
        return PreviewCoreAsync(periodType, year, period, cancellationToken);
    }

    /// <summary>
    /// Calculates a period and locks it.
    /// </summary>
    /// <param name="periodType">The periodicity.</param>
    /// <param name="year">The year.</param>
    /// <param name="period">The number of the month, quarter or half.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The locked period.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">The period is locked already.</exception>
    public Task<VatSettlementPeriod> LockAsync(string periodType, int year, int period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(periodType);
        return LockCoreAsync(periodType, year, period, cancellationToken);
    }

    private async Task<VatSettlementDto> PreviewCoreAsync(string periodType, int year, int period, CancellationToken cancellationToken)
    {
        var calculated = await calculation.PreviewAsync(periodType, year, period, cancellationToken).ConfigureAwait(false);
        return VatSettlementDto.From(calculated.Settlement);
    }

    private async Task<VatSettlementPeriod> LockCoreAsync(string periodType, int year, int period, CancellationToken cancellationToken)
    {
        var calculated = await calculation.PreviewAsync(periodType, year, period, cancellationToken).ConfigureAwait(false);
        var figures = calculated.Settlement;
        var from = figures.PeriodFrom;
        var to = figures.PeriodTo;
        if (await periods.AnyAsync(p => p.PeriodType == periodType && p.PeriodFrom == from && p.PeriodTo == to, cancellationToken).ConfigureAwait(false))
        {
            throw VatPeriodSettlementErrors.AlreadyLocked();
        }

        var linked = (await settlements.ListAsync(s => s.PeriodType == periodType && s.Year == year && s.Period == period, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var locked = new VatSettlementPeriod(
            figures.Country,
            periodType,
            from,
            to,
            figures.Regime,
            calculated.Basis,
            JsonSerializer.Serialize(VatSettlementDto.From(figures), Snapshot),
            figures.PayableAmount,
            linked?.Id);
        locked.Lock(actor.UtcNow, actor.Id);
        await periods.AddAsync(locked, cancellationToken).ConfigureAwait(false);
        return locked;
    }
}
