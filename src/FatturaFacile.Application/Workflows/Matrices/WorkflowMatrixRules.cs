// <copyright file="WorkflowMatrixRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Workflows;
using FluentValidation.Results;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>The field rules of a matrix.</summary>
public static partial class WorkflowMatrixRules
{
    private const int MaxItems = 50;

    [GeneratedRegex("^[a-z][a-z0-9_]*$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex FieldPattern { get; }

    /// <summary>Checks a whole matrix.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="matrix">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, WorkflowMatrixFields matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        ContractRules.Text(failures, "code", matrix.Code, Presence.Optional, 100);
        ContractRules.Text(failures, "name", matrix.Name, Presence.Required, 255);
        ContractRules.OneOf(failures, "subject_type", matrix.SubjectType, Presence.Required, [.. WorkflowSubjects.Modules.Keys]);
        Currency(failures, "currency", matrix.Currency.Value);
        if (matrix.Priority.Value is < 1 or > 100_000)
        {
            ContractRules.Add(failures, "priority", "The priority field must be between 1 and 100000.");
        }

        ContractRules.Amount(failures, "auto_approve_below", matrix.AutoApproveBelow, Presence.Optional, 0m, max: null);
        if (matrix.HasFallback)
        {
            ContractRules.OneOf(failures, "fallback_approver.approver_type", matrix.FallbackType, Presence.Required, WorkflowMatrixApproverTypes.Fallback);
            ContractRules.Text(failures, "fallback_approver.approver_value", matrix.FallbackValue, Presence.Required, 255);
        }

        Conditions(failures, matrix.Conditions);
        Tiers(failures, matrix.Tiers);
        if (matrix.Tiers.Count == 0 && !matrix.HasFallback && matrix.AutoApproveBelow.Value is null)
        {
            ContractRules.Add(failures, "tiers", "Add at least one tier, a fallback approver or an automatic approval limit.");
        }
    }

    private static void Currency(ICollection<ValidationFailure> failures, string field, string? value)
    {
        if (!string.IsNullOrEmpty(value) && (value.Length != 3 || !value.All(char.IsAsciiLetter)))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be 3 letters.");
        }
    }

    private static void Conditions(ICollection<ValidationFailure> failures, IReadOnlyList<WorkflowMatrixConditionInput> sent)
    {
        if (sent.Count > MaxItems)
        {
            ContractRules.Add(failures, "conditions", "The conditions field must not have more than 50 items.");
        }

        for (var i = 0; i < sent.Count; i++)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"conditions.{i}.");
            var condition = sent[i];
            ContractRules.Text(failures, prefix + "field", condition.Field, Presence.Required, 100);
            if (condition.Field.Value is { Length: > 0 } field && !FieldPattern.IsMatch(field))
            {
                ContractRules.Add(failures, prefix + "field", "The field format is invalid.");
            }

            ContractRules.OneOf(failures, prefix + "operator", condition.Operator, Presence.Required, WorkflowMatrixOperators.All);
            if (!condition.Value.HasValue)
            {
                ContractRules.Add(failures, prefix + "value", "The value field must be present.");
            }
            else if (condition.Value.Value is { } value
                && (value.ValueKind == JsonValueKind.Object || value.GetRawText().Length > 2000))
            {
                ContractRules.Add(failures, prefix + "value", "The value field must be a value or a short list.");
            }
        }
    }

    private static void Tiers(ICollection<ValidationFailure> failures, IReadOnlyList<WorkflowMatrixTierInput> sent)
    {
        if (sent.Count > MaxItems)
        {
            ContractRules.Add(failures, "tiers", "The tiers field must not have more than 50 items.");
        }

        for (var i = 0; i < sent.Count; i++)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"tiers.{i}.");
            var tier = sent[i];
            if (tier.TierLevel.Value is not (>= 1 and <= MaxItems))
            {
                ContractRules.Add(failures, prefix + "tier_level", "The tier level field must be between 1 and 50.");
            }

            ContractRules.OneOf(failures, prefix + "approver_type", tier.ApproverType, Presence.Required, WorkflowMatrixApproverTypes.All);
            var needsValue = !string.Equals(tier.ApproverType.Value, WorkflowMatrixApproverTypes.ReportingManager, StringComparison.Ordinal);
            ContractRules.Text(failures, prefix + "approver_value", tier.ApproverValue, needsValue ? Presence.Required : Presence.Optional, 255);
            ContractRules.OneOf(failures, prefix + "approval_type", tier.ApprovalType, Presence.Optional, WorkflowApprovalTypes.All);
            ContractRules.Amount(failures, prefix + "threshold_min", tier.ThresholdMin, Presence.Optional, 0m, max: null);
            ContractRules.Amount(failures, prefix + "threshold_max", tier.ThresholdMax, Presence.Optional, 0m, max: null);
            Currency(failures, prefix + "currency", tier.Currency.Value);
            if (tier.ThresholdMin.Value > tier.ThresholdMax.Value)
            {
                ContractRules.Add(failures, prefix + "threshold_min", "The lower threshold must not exceed the upper threshold.");
            }
        }
    }
}
