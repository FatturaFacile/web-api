// <copyright file="IntercompanyPairMeasure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// The balances of the two accounts an intercompany mapping pairs, in the group currency, with the difference left between them. A
/// receivable has a debit balance and its payable a credit balance, so the difference is the sum of the two.
/// </summary>
/// <param name="Relation">The relation.</param>
/// <param name="Mapping">The mapping.</param>
/// <param name="BalanceA">The contribution of the account of the first company (debit less credit).</param>
/// <param name="BalanceB">The contribution of the account of the second company (debit less credit).</param>
/// <param name="Difference">The sum of the two balances.</param>
public sealed record IntercompanyPairMeasure(IntercompanyRelation Relation, IntercompanyAccountMapping Mapping, decimal BalanceA, decimal BalanceB, decimal Difference)
{
    /// <summary>
    /// Gets a value indicating whether the difference is within the tolerance of the relation.
    /// </summary>
    public bool IsReconciled => Math.Abs(Difference) <= Relation.ToleranceAmount;

    /// <summary>
    /// Measures a mapping that has an account on both sides.
    /// </summary>
    /// <param name="workspace">The workspace with the balances.</param>
    /// <param name="relation">The relation.</param>
    /// <param name="mapping">The mapping; its second account must be set.</param>
    /// <returns>The measure.</returns>
    public static IntercompanyPairMeasure Of(ConsolidationWorkspace workspace, IntercompanyRelation relation, IntercompanyAccountMapping mapping)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        ArgumentNullException.ThrowIfNull(relation);
        ArgumentNullException.ThrowIfNull(mapping);
        var a = workspace.ContributionOf(relation.EntityATenantId, mapping.AccountAId);
        var b = mapping.AccountBId is { } accountB ? workspace.ContributionOf(relation.EntityBTenantId, accountB) : 0m;
        return new IntercompanyPairMeasure(relation, mapping, a, b, ConsolidationNumbers.Amount(a + b));
    }
}
