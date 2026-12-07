// <copyright file="IntercompanyReconciliationRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// One pair of accounts of an intercompany relation in the reconciliation, with the balances of both sides in the group currency (as
/// text with four decimals).
/// </summary>
/// <param name="RelationId">The relation.</param>
/// <param name="EntityATenantId">The first company.</param>
/// <param name="EntityAName">The name of the first company.</param>
/// <param name="EntityBTenantId">The second company.</param>
/// <param name="EntityBName">The name of the second company.</param>
/// <param name="MappingType">The mapping type: receivable_payable or revenue_cost.</param>
/// <param name="AccountAId">The account of the first company.</param>
/// <param name="AccountBId">The account of the second company.</param>
/// <param name="BalanceA">The balance of the first company (debit less credit).</param>
/// <param name="BalanceB">The balance of the second company (debit less credit).</param>
/// <param name="Difference">The sum of the two balances.</param>
/// <param name="Tolerance">The tolerance of the relation.</param>
/// <param name="IsReconciled">Whether the difference is within the tolerance.</param>
public sealed record IntercompanyReconciliationRowDto(
    Guid RelationId,
    Guid EntityATenantId,
    string EntityAName,
    Guid EntityBTenantId,
    string EntityBName,
    string MappingType,
    Guid AccountAId,
    Guid? AccountBId,
    string BalanceA,
    string BalanceB,
    string Difference,
    string Tolerance,
    bool IsReconciled)
{
    /// <summary>
    /// Builds the row of a pair of accounts.
    /// </summary>
    /// <param name="measure">The measure of the pair.</param>
    /// <param name="entityAName">The name of the first company.</param>
    /// <param name="entityBName">The name of the second company.</param>
    /// <returns>The row.</returns>
    public static IntercompanyReconciliationRowDto From(IntercompanyPairMeasure measure, string entityAName, string entityBName)
    {
        ArgumentNullException.ThrowIfNull(measure);
        return new IntercompanyReconciliationRowDto(
            measure.Relation.Id,
            measure.Relation.EntityATenantId,
            entityAName,
            measure.Relation.EntityBTenantId,
            entityBName,
            measure.Mapping.MappingType,
            measure.Mapping.AccountAId,
            measure.Mapping.AccountBId,
            ConsolidationNumbers.Text(measure.BalanceA),
            ConsolidationNumbers.Text(measure.BalanceB),
            ConsolidationNumbers.Text(measure.Difference),
            ConsolidationNumbers.Text(measure.Relation.ToleranceAmount),
            measure.IsReconciled);
    }
}
