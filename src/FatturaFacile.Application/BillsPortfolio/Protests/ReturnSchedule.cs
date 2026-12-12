// <copyright file="ReturnSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>What a return does to the schedule: supplier items and covered installments open again.</summary>
/// <param name="coverage">The supplier side.</param>
/// <param name="receivables">The customer side.</param>
/// <param name="dossiers">The earlier cases.</param>
/// <param name="clock">The clock.</param>
public sealed class ReturnSchedule(EffectCoverage coverage, ReopenedReceivables receivables, IRepository<ProtestDossier> dossiers, IDateTimeProvider clock)
{
    /// <summary>Opens again what the effect had settled; call it before the effect changes status.</summary>
    /// <param name="effect">The effect.</param>
    /// <param name="date">The day of the return.</param>
    /// <param name="charges">The charged costs.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reopened installments of the case.</returns>
    public Task<IReadOnlyList<Guid>> ReopenAsync(PortfolioEffect effect, DateOnly date, decimal charges, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(effect);
        return ReopenCoreAsync(effect, date, charges, cancellationToken);
    }

    private async Task<IReadOnlyList<Guid>> ReopenCoreAsync(PortfolioEffect effect, DateOnly date, decimal charges, CancellationToken cancellationToken)
    {
        if (string.Equals(effect.Status, EffectStatuses.Endorsed, StringComparison.Ordinal))
        {
            await coverage.ReversePayablesAsync(effect, clock.UtcNow, cancellationToken).ConfigureAwait(false);
        }

        if (!string.Equals(effect.Direction, EffectDirections.Receivable, StringComparison.Ordinal))
        {
            return [];
        }

        if (!string.Equals(effect.Status, EffectStatuses.Unpaid, StringComparison.Ordinal))
        {
            return await receivables.ReopenAsync(effect, date, charges, clock.UtcNow, cancellationToken).ConfigureAwait(false);
        }

        // An unpaid effect protested later: the costs join the receivables the unpaid case reopened.
        var id = effect.Id;
        var earlier = await dossiers.ListAsync(d => d.PortfolioEffectId == id && d.ReopenedInstallmentIds != null, cancellationToken).ConfigureAwait(false);
        var previous = earlier.OrderByDescending(d => d.CreatedAt).FirstOrDefault();
        var ids = previous is null ? [] : PortfolioCases.ReopenedOf(previous);
        await receivables.AddChargesAsync(ids, charges, cancellationToken).ConfigureAwait(false);
        return ids;
    }
}
