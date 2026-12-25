// <copyright file="IntercompanyCashFlows.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads what the cash flow statement of a run needs: the opening run (the last locked, else the latest, run of the group that ends
/// before the fiscal year) and the reporting classes of the accounts of the entities.
/// </summary>
/// <param name="figures">The run figures.</param>
/// <param name="store">The run rows.</param>
/// <param name="scope">The tenant switch to read the chart of an entity.</param>
/// <param name="accounts">The accounts.</param>
public sealed class IntercompanyCashFlows(
    IntercompanyRunFigures figures,
    ConsolidationRunStore store,
    MemberTenantScope scope,
    IRepository<LedgerAccount> accounts)
{
    /// <summary>Builds the cash flow statement of a run.</summary>
    /// <param name="run">The run.</param>
    /// <param name="group">The group of the run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement.</returns>
    public Task<IntercompanyCashFlowDto> BuildAsync(ConsolidationRun run, ConsolidationGroup group, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(group);
        return BuildCoreAsync(run, group, cancellationToken);
    }

    private async Task<IntercompanyCashFlowDto> BuildCoreAsync(ConsolidationRun run, ConsolidationGroup group, CancellationToken cancellationToken)
    {
        var closing = await figures.AccountsAsync(run, cancellationToken).ConfigureAwait(false);
        var candidates = (await store.ListAsync(run.GroupId, fiscalPeriodId: null, cancellationToken).ConfigureAwait(false))
            .Where(r => r.PeriodEnd < run.YearStart)
            .ToList();
        var opening = candidates.Find(r => r.IsLocked) ?? candidates.FirstOrDefault();
        var openingAccounts = opening is null ? [] : await figures.AccountsAsync(opening, cancellationToken).ConfigureAwait(false);
        var classes = await ClassesAsync(opening is null ? [run] : [run, opening], cancellationToken).ConfigureAwait(false);
        return IntercompanyCashFlowBuilder.Build(run, closing, opening?.Id, openingAccounts, classes, group.TranslationReserveCode);
    }

    private async Task<IReadOnlyDictionary<string, string>> ClassesAsync(IReadOnlyList<ConsolidationRun> runs, CancellationToken cancellationToken)
    {
        var classes = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var run in runs)
        {
            var balances = await store.BalancesAsync(run.Id, cancellationToken).ConfigureAwait(false);
            foreach (var member in balances.Where(b => b.AccountId is not null).GroupBy(b => b.MemberTenantId).OrderBy(g => g.Key))
            {
                var ids = member.Select(b => b.AccountId!.Value).Distinct().ToArray();
                var classified = await scope.RunAsAsync(member.Key, () => accounts.ListAsync(a => ids.Contains(a.Id) && a.ReportingClass != null, cancellationToken)).ConfigureAwait(false);
                var byId = classified.ToDictionary(a => a.Id, a => a.ReportingClass!);
                foreach (var balance in member.OrderBy(b => b.AccountCode, StringComparer.Ordinal))
                {
                    if (byId.TryGetValue(balance.AccountId!.Value, out var found))
                    {
                        _ = classes.TryAdd(balance.AccountCode, found);
                    }
                }
            }
        }

        return classes;
    }
}
