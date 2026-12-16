// <copyright file="AllocationRuleRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Controlling;
using FluentValidation.Results;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>The checks and the mapping shared by the creation and the change of a rule.</summary>
public static class AllocationRuleRules
{
    private const int NameLength = 160;

    /// <summary>Checks the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    public static void Check(ICollection<ValidationFailure> failures, AllocationRuleFields body)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "name", body.Name, Presence.Required, NameLength);
        ContractRules.OneOf(failures, "driver_type", body.DriverType, Presence.Required, AllocationContract.Drivers);
        if (body.SourceCostCenterId.Value is null)
        {
            ContractRules.Add(failures, "source_cost_center_id", "The source cost center id field is required.");
        }

        if (body.StepOrder.Value is < 1 or > 99)
        {
            ContractRules.Add(failures, "step_order", "The step order field must be between 1 and 99.");
        }

        if (body.Recipients.Value is not { Count: > 0 } recipients)
        {
            ContractRules.Add(failures, "recipients", "The recipients field is required.");
            return;
        }

        for (var index = 0; index < recipients.Count; index++)
        {
            CheckRecipient(failures, recipients[index], index, body.SourceCostCenterId.Value);
        }
    }

    /// <summary>Checks the rows the form points at.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="lookups">The database checks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public static Task CheckLookupsAsync(ICollection<ValidationFailure> failures, AllocationRuleFields body, ControllingLookups lookups, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(lookups);
        return CheckLookupsCoreAsync(failures, body, lookups, cancellationToken);
    }

    /// <summary>Writes a checked form on a rule; an absent step or state keeps the current one.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="body">The form.</param>
    public static void Apply(CostAllocationRule rule, AllocationRuleFields body)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(body);
        rule.Name = body.Name.Value!;
        rule.SourceCostCenterId = body.SourceCostCenterId.Value!.Value;
        rule.DriverType = body.DriverType.Value!;
        rule.StepOrder = body.StepOrder.Value ?? rule.StepOrder;
        rule.IsActive = body.IsActive.Value ?? rule.IsActive;
        rule.Recipients = [.. body.Recipients.Value!.Select(r => new CostAllocationRecipient(r.Type!, r.Id!.Value, r.Weight))];
    }

    private static void CheckRecipient(ICollection<ValidationFailure> failures, AllocationRecipientInput recipient, int index, Guid? source)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"recipients.{index}");
        if (recipient.Type is null || !AllocationContract.RecipientTypes.Contains(recipient.Type, StringComparer.Ordinal))
        {
            ContractRules.Add(failures, $"{prefix}.type", $"The selected {prefix}.type is invalid.");
        }

        if (recipient.Id is null)
        {
            ContractRules.Add(failures, $"{prefix}.id", $"The {prefix}.id field is required.");
        }
        else if (recipient.Id == source)
        {
            ContractRules.Add(failures, $"{prefix}.id", "The source cost center cannot be its own recipient.");
        }

        if (recipient.Weight < 0m)
        {
            ContractRules.Add(failures, $"{prefix}.weight", $"The {prefix}.weight field must be at least 0.");
        }
    }

    private static async Task CheckLookupsCoreAsync(ICollection<ValidationFailure> failures, AllocationRuleFields body, ControllingLookups lookups, CancellationToken cancellationToken)
    {
        if (body.SourceCostCenterId.Value is { } source && !await lookups.CenterExistsAsync(source, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "source_cost_center_id", "The selected source cost center id is invalid.");
        }

        var recipients = body.Recipients.Value ?? [];
        for (var index = 0; index < recipients.Count; index++)
        {
            if (recipients[index] is not { Id: { } id, Type: { } type })
            {
                continue;
            }

            var exists = type switch
            {
                AllocationContract.CostCenterRecipient => await lookups.CenterExistsAsync(id, cancellationToken).ConfigureAwait(false),
                AllocationContract.JobRecipient => await lookups.JobExistsAsync(id, cancellationToken).ConfigureAwait(false),
                _ => true,
            };
            if (!exists)
            {
                var field = string.Create(CultureInfo.InvariantCulture, $"recipients.{index}.id");
                ContractRules.Add(failures, field, $"The selected {field} is invalid.");
            }
        }
    }
}
