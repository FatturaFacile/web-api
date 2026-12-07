// <copyright file="ConsolidationSyntheticAccounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Builds the lines on the synthetic accounts of a group (goodwill, amortisation, impairment, negative goodwill, minority interest and
/// result, deferred tax, tax effect of unrealised profit): the code is the one of the group for the role, the name and the type are fixed.
/// </summary>
public static class ConsolidationSyntheticAccounts
{
    private static readonly Dictionary<string, (string Name, string Type)> Descriptions = new(StringComparer.Ordinal)
    {
        [ConsolidationVocabulary.RoleGoodwill] = ("Goodwill", LedgerAccountTypes.Asset),
        [ConsolidationVocabulary.RoleGoodwillAmortisation] = ("Goodwill amortisation", LedgerAccountTypes.Expense),
        [ConsolidationVocabulary.RoleGoodwillImpairment] = ("Goodwill impairment", LedgerAccountTypes.Expense),
        [ConsolidationVocabulary.RoleNegativeGoodwill] = ("Negative goodwill", LedgerAccountTypes.Liability),
        [ConsolidationVocabulary.RoleMinorityInterest] = ("Minority interest", LedgerAccountTypes.Equity),
        [ConsolidationVocabulary.RoleMinorityResult] = ("Result attributable to minority interest", LedgerAccountTypes.Expense),
        [ConsolidationVocabulary.RoleDeferredTax] = ("Deferred tax", LedgerAccountTypes.Asset),
        [ConsolidationVocabulary.RoleUnrealisedProfit] = ("Tax effect of unrealised profit", LedgerAccountTypes.Expense),
    };

    /// <summary>
    /// Builds a line on the consolidation difference account of the group.
    /// </summary>
    /// <param name="group">The group that names the account.</param>
    /// <param name="net">The debit less the credit.</param>
    /// <returns>The line, which is about no member.</returns>
    public static AdjustmentLineSpec Difference(ConsolidationGroup group, decimal net)
    {
        ArgumentNullException.ThrowIfNull(group);
        return new AdjustmentLineSpec(EntityTenantId: null, group.ConsolidationDifferenceCode, "Consolidation difference", LedgerAccountTypes.Equity, net);
    }

    /// <summary>
    /// Builds a line on a synthetic account.
    /// </summary>
    /// <param name="group">The group that names the account.</param>
    /// <param name="role">The role of the account, see <see cref="ConsolidationVocabulary.SyntheticDefaults"/>.</param>
    /// <param name="entityTenantId">The member the line is about, if any.</param>
    /// <param name="net">The debit less the credit.</param>
    /// <param name="type">The account type to use instead of the usual one of the role, if any (a negative goodwill that is income of the year is a revenue).</param>
    /// <returns>The line.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The role does not exist.</exception>
    public static AdjustmentLineSpec Line(ConsolidationGroup group, string role, Guid? entityTenantId, decimal net, string? type = null)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(role);
        return Descriptions.TryGetValue(role, out var description)
            ? new AdjustmentLineSpec(entityTenantId, group.SyntheticCode(role), description.Name, type ?? description.Type, net)
            : throw new ArgumentOutOfRangeException(nameof(role), role, "The synthetic account role does not exist.");
    }
}
