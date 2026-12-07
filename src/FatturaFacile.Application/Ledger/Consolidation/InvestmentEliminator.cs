// <copyright file="InvestmentEliminator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Eliminates the investments of the group in its members against their equity, with the minority interest, the goodwill and its
/// amortisation. For every investment/equity mapping (the first account is the investment of the first company, the second the equity of
/// the second company) the investment and the whole equity account are cleared, the minority share of the equity and of the result moves to
/// the minority interest, and the difference goes to the consolidation difference account. When the group recognises goodwill, the
/// goodwill of the acquisitions of the member clears that difference into the goodwill account (a negative goodwill into the negative
/// goodwill account) and its amortisation and impairments are booked, the part of earlier years against the difference account.
/// </summary>
public static class InvestmentEliminator
{
    private const decimal Full = 100m;

    /// <summary>
    /// Posts the eliminations of every investment/equity mapping.
    /// </summary>
    /// <param name="workspace">The workspace of the run.</param>
    public static void Apply(ConsolidationWorkspace workspace)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        var goodwillPosted = new HashSet<Guid>();
        foreach (var input in workspace.Inputs.Relations)
        {
            foreach (var mapping in input.Mappings.Where(m => string.Equals(m.MappingType, ConsolidationVocabulary.MappingInvestmentEquity, StringComparison.Ordinal)))
            {
                if (Eliminate(workspace, input.Relation, mapping))
                {
                    PostGoodwill(workspace, input.Relation, input.Relation.EntityBTenantId, goodwillPosted);
                }
            }
        }

        WarnAboutUnpostedGoodwill(workspace, goodwillPosted);
    }

    private static bool Eliminate(ConsolidationWorkspace workspace, IntercompanyRelation relation, IntercompanyAccountMapping mapping)
    {
        var investee = workspace.MemberOf(relation.EntityBTenantId);
        if (mapping.AccountBId is not { } equityAccount || investee is null || string.Equals(investee.Member.ConsolidationMethod, ConsolidationVocabulary.MethodEquity, StringComparison.Ordinal))
        {
            return false;
        }

        var investment = workspace.BalanceOf(relation.EntityATenantId, mapping.AccountAId);
        var equity = workspace.BalanceOf(relation.EntityBTenantId, equityAccount);
        if (investment is null || equity is null)
        {
            workspace.Warn("The investment of " + workspace.NameOf(relation.EntityATenantId) + " in " + investee.Name + " has no balance to eliminate.");
            return false;
        }

        var group = workspace.Inputs.Group;
        var proportional = string.Equals(investee.Member.ConsolidationMethod, ConsolidationVocabulary.MethodProportional, StringComparison.Ordinal);
        var ownership = investee.Member.OwnershipPercentage;
        var shareOfEquity = proportional ? equity.Contribution : ConsolidationNumbers.Amount(equity.Contribution * ownership / Full);
        var minorityEquity = equity.Contribution - shareOfEquity;
        var lines = new List<AdjustmentLineSpec>
        {
            new(relation.EntityATenantId, investment.AccountCode, investment.AccountName, investment.AccountType, -investment.Contribution),
            new(relation.EntityBTenantId, equity.AccountCode, equity.AccountName, equity.AccountType, -equity.Contribution),
            ConsolidationSyntheticAccounts.Line(group, ConsolidationVocabulary.RoleMinorityInterest, relation.EntityBTenantId, minorityEquity),
            ConsolidationSyntheticAccounts.Difference(group, investment.Contribution + shareOfEquity),
        };
        if (!proportional && ownership < Full)
        {
            var profit = -workspace.Balances
                .Where(b => b.MemberTenantId == relation.EntityBTenantId && LedgerBalanceReader.IncomeTypes.Contains(b.AccountType, StringComparer.Ordinal))
                .Sum(b => b.Contribution);
            var minorityResult = ConsolidationNumbers.Amount(profit * (Full - ownership) / Full);
            lines.Add(ConsolidationSyntheticAccounts.Line(group, ConsolidationVocabulary.RoleMinorityResult, relation.EntityBTenantId, minorityResult));
            lines.Add(ConsolidationSyntheticAccounts.Line(group, ConsolidationVocabulary.RoleMinorityInterest, relation.EntityBTenantId, -minorityResult));
        }

        _ = workspace.Post(
            ConsolidationVocabulary.AdjustmentInvestmentEquity,
            relation.Id,
            relation.EntityBTenantId,
            "Elimination of the investment of " + workspace.NameOf(relation.EntityATenantId) + " in " + investee.Name,
            lines);
        return true;
    }

    private static void PostGoodwill(ConsolidationWorkspace workspace, IntercompanyRelation relation, Guid investeeTenantId, HashSet<Guid> posted)
    {
        var group = workspace.Inputs.Group;
        if (string.Equals(group.GoodwillMethod, ConsolidationVocabulary.GoodwillNone, StringComparison.Ordinal))
        {
            return;
        }

        foreach (var input in workspace.Inputs.Acquisitions.Where(a => a.Acquisition.MemberTenantId == investeeTenantId && posted.Add(a.Acquisition.Id)))
        {
            var result = GoodwillCalculator.Compute(group, input, workspace.Inputs.PeriodEnd);
            var name = workspace.NameOf(investeeTenantId);
            if (result.Goodwill > 0m)
            {
                PostPositiveGoodwill(workspace, relation, investeeTenantId, name, result);
            }
            else if (result.Goodwill < 0m)
            {
                PostNegativeGoodwill(workspace, relation, investeeTenantId, name, result.Goodwill);
            }
        }
    }

    private static void PostPositiveGoodwill(ConsolidationWorkspace workspace, IntercompanyRelation relation, Guid tenantId, string name, GoodwillResult result)
    {
        var group = workspace.Inputs.Group;
        _ = workspace.Post(
            ConsolidationVocabulary.AdjustmentGoodwill,
            relation.Id,
            tenantId,
            "Goodwill of the acquisition of " + name,
            [
                ConsolidationSyntheticAccounts.Line(group, ConsolidationVocabulary.RoleGoodwill, tenantId, result.Goodwill),
                ConsolidationSyntheticAccounts.Difference(group, -result.Goodwill),
            ]);
        var written = result.CurrentAmortisation + result.CurrentImpairment + result.PriorAmortisation + result.PriorImpairment;
        _ = workspace.Post(
            ConsolidationVocabulary.AdjustmentGoodwillAmortisation,
            relation.Id,
            tenantId,
            "Amortisation and impairment of the goodwill of " + name,
            [
                ConsolidationSyntheticAccounts.Line(group, ConsolidationVocabulary.RoleGoodwillAmortisation, tenantId, result.CurrentAmortisation),
                ConsolidationSyntheticAccounts.Line(group, ConsolidationVocabulary.RoleGoodwillImpairment, tenantId, result.CurrentImpairment),
                ConsolidationSyntheticAccounts.Difference(group, result.PriorAmortisation + result.PriorImpairment),
                ConsolidationSyntheticAccounts.Line(group, ConsolidationVocabulary.RoleGoodwill, tenantId, -written),
            ]);
    }

    private static void PostNegativeGoodwill(ConsolidationWorkspace workspace, IntercompanyRelation relation, Guid tenantId, string name, decimal goodwill)
    {
        var group = workspace.Inputs.Group;
        var income = string.Equals(group.NegativeGoodwillTreatment, ConsolidationVocabulary.ImmediateIncome, StringComparison.Ordinal);
        _ = workspace.Post(
            ConsolidationVocabulary.AdjustmentGoodwill,
            relation.Id,
            tenantId,
            "Negative goodwill of the acquisition of " + name,
            [
                ConsolidationSyntheticAccounts.Difference(group, -goodwill),
                ConsolidationSyntheticAccounts.Line(group, ConsolidationVocabulary.RoleNegativeGoodwill, tenantId, goodwill, income ? LedgerAccountTypes.Revenue : null),
            ]);
    }

    private static void WarnAboutUnpostedGoodwill(ConsolidationWorkspace workspace, HashSet<Guid> posted)
    {
        var group = workspace.Inputs.Group;
        if (string.Equals(group.GoodwillMethod, ConsolidationVocabulary.GoodwillNone, StringComparison.Ordinal))
        {
            return;
        }

        foreach (var input in workspace.Inputs.Acquisitions.Where(a => !posted.Contains(a.Acquisition.Id)))
        {
            workspace.Warn("The acquisition of " + workspace.NameOf(input.Acquisition.MemberTenantId) + " has no investment and equity mapping: its goodwill is not posted.");
        }
    }
}
