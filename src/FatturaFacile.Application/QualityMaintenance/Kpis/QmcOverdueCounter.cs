// <copyright file="QmcOverdueCounter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>Counts the CAPA actions and 8D items past their day.</summary>
/// <param name="capaActions">The CAPA actions.</param>
/// <param name="reports">The 8D reports.</param>
/// <param name="actions">The 8D actions.</param>
public sealed class QmcOverdueCounter(IRepository<QualityCapaAction> capaActions, IRepository<QmcEightDReport> reports, IRepository<QmcEightDAction> actions)
{
    /// <summary>Counts the overdue items.</summary>
    /// <param name="today">The current day of the tenant.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The counts.</returns>
    public async Task<QmcOverdueBreakdownDto> CountAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var pending = QualityVocabulary.PendingActionStatuses;
        var activeStatuses = QmcVocabulary.ActiveEightDStatuses;
        var actionStatuses = QmcVocabulary.PendingActionStatuses;
        var active = await reports.ListAsync(x => activeStatuses.Contains(x.Status), cancellationToken).ConfigureAwait(false);
        var activeIds = active.Select(x => x.Id).ToList();
        return new QmcOverdueBreakdownDto
        {
            CapaActions = await capaActions.CountAsync(x => pending.Contains(x.Status) && x.DueDate < today, cancellationToken).ConfigureAwait(false),
            EightDReports = active.Count(x => x.TargetDate < today),
            EightDActions = await actions.CountAsync(x => activeIds.Contains(x.EightDId) && actionStatuses.Contains(x.Status) && x.TargetDate < today, cancellationToken).ConfigureAwait(false),
        };
    }
}
