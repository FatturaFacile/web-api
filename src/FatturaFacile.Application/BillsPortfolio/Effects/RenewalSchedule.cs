// <copyright file="RenewalSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>What a renewal does to the schedule: the new effect takes over the covered installments and the open cases close.</summary>
/// <param name="allocations">The allocations.</param>
/// <param name="receivables">The covered installments.</param>
/// <param name="cases">The open protest cases.</param>
public sealed class RenewalSchedule(IRepository<EffectAllocation> allocations, ReopenedReceivables receivables, PortfolioCases cases)
{
    /// <summary>
    /// Moves the coverage to the new effect; a payment on account reduces the allocations in proportion, the last one takes the
    /// rounding.
    /// </summary>
    /// <param name="original">The renewed effect.</param>
    /// <param name="renewal">The new effect.</param>
    /// <param name="at">When the old allocations are undone.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the allocations are moved.</returns>
    public Task CarryOverAsync(PortfolioEffect original, PortfolioEffect renewal, DateTime at, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(original);
        ArgumentNullException.ThrowIfNull(renewal);
        return CarryOverCoreAsync(original, renewal, at, cancellationToken);
    }

    /// <summary>Closes the open cases of the renewed effect and the receivables they reopened.</summary>
    /// <param name="effectId">The effect.</param>
    /// <param name="date">The closing day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the cases are closed.</returns>
    public Task CloseCasesAsync(Guid effectId, DateOnly date, CancellationToken cancellationToken) =>
        cases.CloseAsync(effectId, ReopenedInstallment.RenewedByEffect, date, cancellationToken);

    private async Task CarryOverCoreAsync(PortfolioEffect original, PortfolioEffect renewal, DateTime at, CancellationToken cancellationToken)
    {
        var rows = await receivables.AllocationsAsync(original.Id, cancellationToken).ConfigureAwait(false);
        var covered = rows.Sum(a => a.Amount);
        if (covered <= 0m)
        {
            return;
        }

        var target = Math.Min(renewal.Amount, covered);
        var left = target;
        for (var index = 0; index < rows.Count; index++)
        {
            var row = rows[index];
            var share = index == rows.Count - 1 ? left : Math.Min(StampDutyCalculator.Round(row.Amount * target / covered), left);
            left -= share;
            if (share > 0m)
            {
                var allocation = new EffectAllocation(renewal.Id, PortfolioAllocationKinds.CoversReceivable, share);
                allocation.CoverInstallment(row.InvoiceInstallmentId!.Value, row.InvoiceId!.Value);
                await allocations.AddAsync(allocation, cancellationToken).ConfigureAwait(false);
            }

            if (row.ReversedAt is null)
            {
                row.Reverse(at);
                allocations.Update(row);
            }
        }
    }
}
