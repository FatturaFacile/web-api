// <copyright file="IntercompanyRunFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The consolidated accounts of a run as the statements see them: the balances of the fully and proportionally consolidated
/// entities, the adjustment lines of the run and the active manual adjustments, per account code. The run snapshot is never
/// changed: the manual adjustments are an overlay.
/// </summary>
/// <param name="store">The run rows.</param>
/// <param name="manual">The manual adjustments.</param>
public sealed class IntercompanyRunFigures(ConsolidationRunStore store, IRepository<IntercompanyManualAdjustment> manual)
{
    /// <summary>Reads the consolidated accounts.</summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts, ordered by code.</returns>
    public Task<IReadOnlyList<IntercompanyAccountFigure>> AccountsAsync(ConsolidationRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return AccountsCoreAsync(run, cancellationToken);
    }

    /// <summary>The lines of the generated and of the active manual adjustments of a run.</summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public Task<IReadOnlyList<IntercompanyManualLine>> LinesAsync(ConsolidationRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return LinesCoreAsync(run, cancellationToken);
    }

    private async Task<IReadOnlyList<IntercompanyAccountFigure>> AccountsCoreAsync(ConsolidationRun run, CancellationToken cancellationToken)
    {
        var balances = await store.BalancesAsync(run.Id, cancellationToken).ConfigureAwait(false);
        var lines = await LinesCoreAsync(run, cancellationToken).ConfigureAwait(false);
        var rows = balances
            .Where(b => !string.Equals(b.ConsolidationMethod, ConsolidationVocabulary.MethodEquity, StringComparison.Ordinal))
            .Select(b => (Code: b.AccountCode, Name: b.AccountName, Type: b.AccountType, Aggregated: b.Contribution, Adjustment: 0m))
            .Concat(lines.Select(l => (Code: l.AccountCode, Name: l.AccountName, Type: l.AccountType, Aggregated: 0m, Adjustment: l.Debit - l.Credit)));
        return
        [
            .. rows
                .GroupBy(r => r.Code, StringComparer.Ordinal)
                .OrderBy(g => g.Key, StringComparer.Ordinal)
                .Select(g => new IntercompanyAccountFigure(g.Key, g.First().Name, g.First().Type, g.Sum(r => r.Aggregated), g.Sum(r => r.Adjustment))),
        ];
    }

    private async Task<IReadOnlyList<IntercompanyManualLine>> LinesCoreAsync(ConsolidationRun run, CancellationToken cancellationToken)
    {
        var generated = await store.LinesAsync(run.Id, cancellationToken).ConfigureAwait(false);
        var added = await manual.ListAsync(m => m.RunId == run.Id && m.Status == IntercompanyVocabulary.Active, cancellationToken).ConfigureAwait(false);
        return
        [
            .. generated.Select(l => new IntercompanyManualLine(l.EntityTenantId, l.AccountCode, l.AccountName, l.AccountType, l.Debit, l.Credit)),
            .. added.OrderBy(a => a.CreatedAt).ThenBy(a => a.Id).SelectMany(a => IntercompanyEliminationJournal.ReadLines(a.Lines)),
        ];
    }
}
