// <copyright file="IntercompanyEliminator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Eliminates the intercompany receivables against payables and the intercompany revenue against cost that the relations pair. When the
/// two sides differ by no more than the tolerance of the relation, or the group posts differences to the difference account, both sides
/// are cleared and the difference goes to the consolidation difference account; otherwise only the part both sides have in common is
/// cleared, the rest stays on the accounts and a warning is raised.
/// </summary>
public static class IntercompanyEliminator
{
    /// <summary>
    /// Posts the eliminations of every receivable/payable and revenue/cost mapping.
    /// </summary>
    /// <param name="workspace">The workspace of the run.</param>
    public static void Apply(ConsolidationWorkspace workspace)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        foreach (var input in workspace.Inputs.Relations)
        {
            foreach (var mapping in input.Mappings)
            {
                var type = mapping.MappingType switch
                {
                    ConsolidationVocabulary.MappingReceivablePayable => ConsolidationVocabulary.AdjustmentIntercompanyBalance,
                    ConsolidationVocabulary.MappingRevenueCost => ConsolidationVocabulary.AdjustmentIntercompanyRevenueCost,
                    _ => null,
                };
                if (type is not null)
                {
                    Eliminate(workspace, input.Relation, mapping, type);
                }
            }
        }
    }

    private static void Eliminate(ConsolidationWorkspace workspace, IntercompanyRelation relation, IntercompanyAccountMapping mapping, string type)
    {
        if (mapping.AccountBId is not { } accountB)
        {
            workspace.Warn("The " + mapping.MappingType + " mapping of " + workspace.NameOf(relation.EntityATenantId) + " has no account of " + workspace.NameOf(relation.EntityBTenantId) + ".");
            return;
        }

        var measure = IntercompanyPairMeasure.Of(workspace, relation, mapping);
        var a = workspace.BalanceOf(relation.EntityATenantId, mapping.AccountAId);
        var b = workspace.BalanceOf(relation.EntityBTenantId, accountB);
        if (a is null || b is null || (measure.BalanceA == 0m && measure.BalanceB == 0m))
        {
            return;
        }

        var group = workspace.Inputs.Group;
        var clearBoth = measure.IsReconciled || string.Equals(group.EliminationDifferencePolicy, ConsolidationVocabulary.PostToDifferenceAccount, StringComparison.Ordinal);
        var lines = new List<AdjustmentLineSpec>();
        if (clearBoth)
        {
            lines.Add(Line(relation.EntityATenantId, a, -measure.BalanceA));
            lines.Add(Line(relation.EntityBTenantId, b, -measure.BalanceB));
            lines.Add(ConsolidationSyntheticAccounts.Difference(group, measure.Difference));
        }
        else
        {
            var matched = Math.Min(Math.Abs(measure.BalanceA), Math.Abs(measure.BalanceB));
            if (Math.Sign(measure.BalanceA) == Math.Sign(measure.BalanceB) || matched == 0m)
            {
                workspace.Warn("The balances of " + workspace.NameOf(relation.EntityATenantId) + " and " + workspace.NameOf(relation.EntityBTenantId) + " on " + a.AccountCode + " and " + b.AccountCode + " cannot be matched.");
                return;
            }

            lines.Add(Line(relation.EntityATenantId, a, -Math.Sign(measure.BalanceA) * matched));
            lines.Add(Line(relation.EntityBTenantId, b, -Math.Sign(measure.BalanceB) * matched));
            workspace.Warn("The intercompany difference of " + ConsolidationNumbers.Text(Math.Abs(measure.Difference)) + " between " + a.AccountCode + " and " + b.AccountCode + " stays on the accounts.");
        }

        _ = workspace.Post(type, relation.Id, memberTenantId: null, "Elimination of " + a.AccountCode + " of " + workspace.NameOf(relation.EntityATenantId) + " against " + b.AccountCode + " of " + workspace.NameOf(relation.EntityBTenantId), lines);
    }

    private static AdjustmentLineSpec Line(Guid tenantId, ConsolidationRunBalance balance, decimal net) =>
        new(tenantId, balance.AccountCode, balance.AccountName, balance.AccountType, net);
}
