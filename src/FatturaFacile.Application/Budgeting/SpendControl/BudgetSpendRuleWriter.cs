// <copyright file="BudgetSpendRuleWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Applies a payload to a rule and records it in the audit trail.</summary>
/// <param name="dimensions">The dimensions.</param>
/// <param name="audit">The audit.</param>
public sealed class BudgetSpendRuleWriter(BudgetSpendDimensions dimensions, BudgetAuditTrail audit)
{
    /// <summary>Applies the sent fields.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task.</returns>
    public Task ApplyAsync(BudgetSpendRule rule, BudgetSpendRuleFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(fields);
        return ApplyCoreAsync(rule, fields, cancellationToken);
    }

    /// <summary>Records a change of a rule.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="action">create, update or delete.</param>
    /// <param name="previousMode">The mode before.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(BudgetSpendRule rule, string action, string? previousMode, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return audit.RecordSubjectAsync(
            BudgetAuditSubjects.Rule,
            rule.Id,
            action,
            new BudgetAuditDetails
            {
                FromStatus = previousMode,
                ToStatus = string.Equals(action, "delete", StringComparison.Ordinal) ? null : rule.Mode,
                Payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = rule.Name, ["threshold_percent"] = BudgetNumbers.Amount(rule.ThresholdPercent) },
            },
            cancellationToken);
    }

    private static string Join(IReadOnlyList<string> values) => string.Join(',', values.Distinct(StringComparer.Ordinal));

    private async Task ApplyCoreAsync(BudgetSpendRule rule, BudgetSpendRuleFields fields, CancellationToken cancellationToken)
    {
        await dimensions.EnsureAsync(fields.AccountId.Value, fields.CostCenterId.Value, fields.ProjectId.Value, cancellationToken).ConfigureAwait(false);
        rule.Name = fields.Name.Value ?? rule.Name;
        rule.AccountId = fields.AccountId.HasValue ? fields.AccountId.Value : rule.AccountId;
        rule.CostCenterId = fields.CostCenterId.HasValue ? fields.CostCenterId.Value : rule.CostCenterId;
        rule.ProjectId = fields.ProjectId.HasValue ? fields.ProjectId.Value : rule.ProjectId;
        rule.Mode = fields.Mode.Value ?? rule.Mode;
        rule.ThresholdPercent = fields.ThresholdPercent.Value ?? rule.ThresholdPercent;
        rule.DocumentTypes = fields.DocumentTypes.Value is { } types ? Join(types) : rule.DocumentTypes;
        rule.Stages = fields.Stages.Value is { } stages ? Join(stages) : rule.Stages;
        rule.EnforceWithoutBudget = fields.EnforceWithoutBudget.Value ?? rule.EnforceWithoutBudget;
        rule.Priority = fields.Priority.Value ?? rule.Priority;
        rule.IsActive = fields.IsActive.Value ?? rule.IsActive;
    }
}
