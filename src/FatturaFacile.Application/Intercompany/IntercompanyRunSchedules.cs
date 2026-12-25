// <copyright file="IntercompanyRunSchedules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The two ownership schedules of a run, read from its snapshot: shareholdings and scope, and non-controlling interests. The
/// non-controlling amounts are the lines of the minority interest accounts that name the entity.
/// </summary>
/// <param name="store">The run rows.</param>
/// <param name="figures">The run figures.</param>
public sealed class IntercompanyRunSchedules(ConsolidationRunStore store, IntercompanyRunFigures figures)
{
    private const decimal Full = 100m;

    /// <summary>The schedule of shareholdings.</summary>
    /// <param name="run">The run.</param>
    /// <returns>The schedule.</returns>
    public static IntercompanyShareholdingsDto Shareholdings(ConsolidationRun run)
    {
        ArgumentNullException.ThrowIfNull(run);
        var members = IntercompanySnapshotMembers.Read(run);
        return new IntercompanyShareholdingsDto
        {
            RunId = run.Id,
            Currency = run.GroupCurrency,
            Rows =
            [
                .. members.Select(m => new IntercompanyShareholdingRowDto
                {
                    MemberTenantId = m.TenantId,
                    Name = m.Name,
                    HolderTenantId = m.HolderTenantId,
                    DirectPercentage = IntercompanyNumbers.Amount(m.OwnershipPercentage),
                    EffectivePercentage = IntercompanyNumbers.Amount(IntercompanySnapshotMembers.Effective(members, m)),
                    VotingPercentage = IntercompanyNumbers.Amount(m.OwnershipPercentage),
                    ConsolidationMethod = m.ConsolidationMethod,
                    ConsolidationShare = IntercompanyNumbers.Amount(ShareOf(m)),
                    Currency = m.Currency,
                    ConsolidationBasis = m.ConsolidationBasis,
                    IsParent = m.IsParent,
                }),
            ],
        };
    }

    /// <summary>The schedule of non-controlling interests.</summary>
    /// <param name="run">The run.</param>
    /// <param name="group">The group of the run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The schedule.</returns>
    public Task<IntercompanyNciScheduleDto> NciAsync(ConsolidationRun run, ConsolidationGroup group, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(group);
        return NciCoreAsync(run, group, cancellationToken);
    }

    private static decimal ShareOf(IntercompanySnapshotMember member) => member.ConsolidationMethod switch
    {
        ConsolidationVocabulary.MethodFull => Full,
        ConsolidationVocabulary.MethodProportional => member.OwnershipPercentage,
        _ => 0m,
    };

    private static bool HasMinority(IntercompanySnapshotMember member) =>
        !member.IsParent
        && string.Equals(member.ConsolidationMethod, ConsolidationVocabulary.MethodFull, StringComparison.Ordinal)
        && member.OwnershipPercentage < Full;

    private static decimal NetAssets(IEnumerable<ConsolidationRunBalance> balances, Guid tenantId) =>
        -balances
            .Where(b => b.MemberTenantId == tenantId && (string.Equals(b.AccountType, LedgerAccountTypes.Equity, StringComparison.Ordinal) || LedgerBalanceReader.IncomeTypes.Contains(b.AccountType, StringComparer.Ordinal)))
            .Sum(b => b.GroupNet);

    private async Task<IntercompanyNciScheduleDto> NciCoreAsync(ConsolidationRun run, ConsolidationGroup group, CancellationToken cancellationToken)
    {
        var members = IntercompanySnapshotMembers.Read(run);
        var balances = await store.BalancesAsync(run.Id, cancellationToken).ConfigureAwait(false);
        var lines = await figures.LinesAsync(run, cancellationToken).ConfigureAwait(false);
        var interest = group.SyntheticCode(ConsolidationVocabulary.RoleMinorityInterest);
        var result = group.SyntheticCode(ConsolidationVocabulary.RoleMinorityResult);
        var rows = new List<IntercompanyNciRowDto>();
        var totalAssets = 0m;
        var totalProfit = 0m;
        foreach (var member in members)
        {
            var own = lines.Where(l => l.EntityTenantId == member.TenantId).ToList();
            var assets = own.Where(l => string.Equals(l.AccountCode, interest, StringComparison.Ordinal)).Sum(l => l.Credit - l.Debit);
            var profit = own.Where(l => string.Equals(l.AccountCode, result, StringComparison.Ordinal)).Sum(l => l.Debit - l.Credit);
            if (!HasMinority(member) && assets == 0m && profit == 0m)
            {
                continue;
            }

            totalAssets += assets;
            totalProfit += profit;
            rows.Add(new IntercompanyNciRowDto
            {
                MemberTenantId = member.TenantId,
                Name = member.Name,
                OwnershipPercentage = IntercompanyNumbers.Amount(member.OwnershipPercentage),
                NciPercentage = IntercompanyNumbers.Amount(Full - member.OwnershipPercentage),
                ConsolidationMethod = member.ConsolidationMethod,
                NetAssets = IntercompanyNumbers.Amount(NetAssets(balances, member.TenantId)),
                NciNetAssets = IntercompanyNumbers.Amount(assets),
                NciProfit = IntercompanyNumbers.Amount(profit),
                NciOpening = IntercompanyNumbers.Amount(assets - profit),
                NciMovement = IntercompanyNumbers.Amount(profit),
            });
        }

        return new IntercompanyNciScheduleDto
        {
            RunId = run.Id,
            Currency = run.GroupCurrency,
            Rows = rows,
            TotalNciNetAssets = IntercompanyNumbers.Amount(totalAssets),
            TotalNciProfit = IntercompanyNumbers.Amount(totalProfit),
        };
    }
}
