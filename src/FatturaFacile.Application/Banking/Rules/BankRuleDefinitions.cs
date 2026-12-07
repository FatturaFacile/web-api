// <copyright file="BankRuleDefinitions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.Banking.Rules;

/// <summary>
/// Builds the <see cref="BankRuleDefinition"/> of a create or update request: a field that was sent replaces the stored value, a
/// field that was not sent keeps it (a new rule takes the defaults).
/// </summary>
public static class BankRuleDefinitions
{
    /// <summary>
    /// Builds the definition of a new rule.
    /// </summary>
    /// <param name="fields">The validated request fields.</param>
    /// <returns>The definition.</returns>
    public static BankRuleDefinition ForNew(BankRuleFields fields)
    {
        ArgumentNullException.ThrowIfNull(fields);
        return new BankRuleDefinition
        {
            Name = fields.Name.Value!.Trim(),
            Category = fields.Category.Value!,
            Priority = fields.Priority.Value ?? BankReconciliationRule.DefaultPriority,
            IsActive = fields.IsActive.Value ?? true,
            Direction = fields.Direction.Value,
            ExpectedAmount = fields.ExpectedAmount.Value,
            AmountTolerance = fields.AmountTolerance.Value ?? 0m,
            MinAmount = fields.MinAmount.Value,
            MaxAmount = fields.MaxAmount.Value,
            ReferenceContains = fields.ReferenceContains.Value,
            DescriptionContains = fields.DescriptionContains.Value,
            CounterpartyIban = fields.CounterpartyIban.Value,
            CounterpartyNameContains = fields.CounterpartyNameContains.Value,
            LedgerAccountCode = fields.LedgerAccountCode.Value,
        };
    }

    /// <summary>
    /// Builds the definition of a rule after an update.
    /// </summary>
    /// <param name="rule">The stored rule.</param>
    /// <param name="fields">The validated request fields.</param>
    /// <returns>The definition.</returns>
    public static BankRuleDefinition Merge(BankReconciliationRule rule, BankRuleFields fields)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(fields);
        return new BankRuleDefinition
        {
            Name = fields.Name.HasValue ? fields.Name.Value!.Trim() : rule.Name,
            Category = fields.Category.Or(rule.Category)!,
            Priority = fields.Priority.Or(rule.Priority) ?? rule.Priority,
            IsActive = fields.IsActive.Or(rule.IsActive) ?? rule.IsActive,
            Direction = fields.Direction.Or(rule.Direction),
            ExpectedAmount = fields.ExpectedAmount.Or(rule.ExpectedAmount),
            AmountTolerance = fields.AmountTolerance.Or(rule.AmountTolerance) ?? rule.AmountTolerance,
            MinAmount = fields.MinAmount.Or(rule.MinAmount),
            MaxAmount = fields.MaxAmount.Or(rule.MaxAmount),
            ReferenceContains = fields.ReferenceContains.Or(rule.ReferenceContains),
            DescriptionContains = fields.DescriptionContains.Or(rule.DescriptionContains),
            CounterpartyIban = fields.CounterpartyIban.Or(rule.CounterpartyIban),
            CounterpartyNameContains = fields.CounterpartyNameContains.Or(rule.CounterpartyNameContains),
            LedgerAccountCode = fields.LedgerAccountCode.Or(rule.LedgerAccountCode),
        };
    }
}
