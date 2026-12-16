// <copyright file="ScheduleRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.AnalyticalAccounting.Runs;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FluentValidation.Results;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>The rules of a step-down schedule form (Laravel "ScheduleRequest") and the copy of its fields to a schedule and its steps.</summary>
public static class ScheduleRules
{
    private const int MaxName = 160;
    private const int MaxDescription = 2000;
    private const decimal MaxWeight = 100m;
    private const int WeightDecimals = 4;

    /// <summary>Checks the fields that need no database.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, ScheduleFields body)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "name", body.Name, Presence.Required, MaxName);
        ContractRules.Text(failures, "description", body.Description, Presence.Optional, MaxDescription);
        if (!body.Steps.HasValue || body.Steps.Value is null)
        {
            ContractRules.Add(failures, "steps", "The steps field is required.");
            return;
        }

        var steps = body.Steps.Value;
        if (steps.Count == 0)
        {
            ContractRules.Add(failures, "steps", "The steps field must have at least 1 items.");
        }

        var orders = new HashSet<int>();
        var senders = new HashSet<Guid>();
        for (var index = 0; index < steps.Count; index++)
        {
            CheckStep(failures, steps[index], "steps." + index.ToString(CultureInfo.InvariantCulture), orders, senders);
        }
    }

    /// <summary>Checks the name, the centers and the drivers the steps point at.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="exceptId">The schedule being changed.</param>
    /// <param name="schedules">The database checks of the schedules.</param>
    /// <param name="centers">The database checks of the centers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public static Task CheckLookupsAsync(ICollection<ValidationFailure> failures, ScheduleFields body, Guid? exceptId, ScheduleLookups schedules, CenterLookups centers, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(schedules);
        ArgumentNullException.ThrowIfNull(centers);
        return CheckLookupsCoreAsync(failures, body, exceptId, schedules, centers, cancellationToken);
    }

    /// <summary>Copies the fields that were sent to a schedule; a schedule is active unless it is sent as inactive.</summary>
    /// <param name="schedule">The schedule.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(ApportionmentSchedule schedule, ScheduleFields body)
    {
        ArgumentNullException.ThrowIfNull(schedule);
        ArgumentNullException.ThrowIfNull(body);
        schedule.Name = body.Name.Value!;
        if (body.Description.HasValue)
        {
            schedule.Description = body.Description.Value;
        }

        schedule.IsActive = body.IsActive.Value ?? true;
    }

    /// <summary>Builds the steps of a schedule from the form.</summary>
    /// <param name="schedule">The schedule.</param>
    /// <param name="body">The fields.</param>
    /// <returns>The new steps.</returns>
    public static IReadOnlyList<ApportionmentScheduleStep> BuildSteps(ApportionmentSchedule schedule, ScheduleFields body)
    {
        ArgumentNullException.ThrowIfNull(schedule);
        ArgumentNullException.ThrowIfNull(body);
        var steps = new List<ApportionmentScheduleStep>();
        foreach (var step in body.Steps.Value!)
        {
            steps.Add(new ApportionmentScheduleStep
            {
                ApportionmentScheduleId = schedule.Id,
                StepOrder = step.StepOrder!.Value,
                SourceCenterId = step.SourceCenterId!.Value,
                AllocationDriverId = step.AllocationDriverId,
                DriverType = step.DriverType!,
                IncludeDescendants = step.IncludeDescendants ?? false,
                FixedWeightsJson = AnalyticalJson.WriteMetadata(step.FixedWeights),
                TargetFilterJson = AnalyticalJson.WriteMetadata(step.TargetFilter),
            });
        }

        return steps;
    }

    private static async Task CheckLookupsCoreAsync(ICollection<ValidationFailure> failures, ScheduleFields body, Guid? exceptId, ScheduleLookups schedules, CenterLookups centers, CancellationToken cancellationToken)
    {
        if (body.Name.Value is { Length: > 0 and <= MaxName } name && await schedules.NameTakenAsync(name, exceptId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "name", "The name has already been taken.");
        }

        if (body.Steps.Value is not { } steps)
        {
            return;
        }

        for (var index = 0; index < steps.Count; index++)
        {
            var key = "steps." + index.ToString(CultureInfo.InvariantCulture);
            if (steps[index].SourceCenterId is { } center && !await centers.ExistsAsync(center, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, key + ".source_center_id", $"The selected {ContractRules.Label(key + ".source_center_id")} is invalid.");
            }

            if (steps[index].AllocationDriverId is { } driver && !await schedules.DriverExistsAsync(driver, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, key + ".allocation_driver_id", $"The selected {ContractRules.Label(key + ".allocation_driver_id")} is invalid.");
            }
        }
    }

    private static void CheckStep(ICollection<ValidationFailure> failures, ScheduleStepInput step, string key, HashSet<int> orders, HashSet<Guid> senders)
    {
        ContractRules.WholeNumber(failures, key + ".step_order", new Optional<int?>(step.StepOrder), Presence.Required, 1);
        if (step.StepOrder is { } order && !orders.Add(order))
        {
            ContractRules.Add(failures, key + ".step_order", $"The {ContractRules.Label(key + ".step_order")} field has a duplicate value.");
        }

        _ = ContractRules.Filled(failures, key + ".source_center_id", new Optional<Guid?>(step.SourceCenterId), Presence.Required);
        if (step.SourceCenterId is { } sender && !senders.Add(sender))
        {
            ContractRules.Add(failures, key + ".source_center_id", $"The {ContractRules.Label(key + ".source_center_id")} field has a duplicate value.");
        }

        ContractRules.OneOf(failures, key + ".driver_type", new Optional<string?>(step.DriverType), Presence.Required, AnalyticalContract.DriverTypes);
        var weights = CheckWeights(failures, step.FixedWeights, key + ".fixed_weights_json");
        if (string.Equals(step.DriverType, ApportionmentRunStatuses.FixedPercentage, StringComparison.Ordinal))
        {
            CheckFixedPercentages(failures, step, weights, key + ".fixed_weights_json");
        }
    }

    private static List<(string Center, decimal Weight)> CheckWeights(ICollection<ValidationFailure> failures, JsonElement? element, string key)
    {
        var weights = new List<(string Center, decimal Weight)>();
        if (element is not { } fixedWeights)
        {
            return weights;
        }

        if (fixedWeights.ValueKind != JsonValueKind.Object)
        {
            ContractRules.Add(failures, key, $"The {ContractRules.Label(key)} field format is invalid.");
            return weights;
        }

        using var properties = fixedWeights.EnumerateObject();
        foreach (var property in properties)
        {
            var field = key + "." + property.Name;
            if (property.Value.ValueKind != JsonValueKind.Number || !property.Value.TryGetDecimal(out var weight))
            {
                ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a number.");
                continue;
            }

            ContractRules.Amount(failures, field, new Optional<decimal?>(weight), Presence.Required, 0m, MaxWeight, minExclusive: true);
            weights.Add((property.Name, weight));
        }

        return weights;
    }

    private static void CheckFixedPercentages(ICollection<ValidationFailure> failures, ScheduleStepInput step, List<(string Center, decimal Weight)> weights, string key)
    {
        var sum = 0m;
        foreach (var (center, weight) in weights)
        {
            if (!Guid.TryParse(center, CultureInfo.InvariantCulture, out var id))
            {
                ContractRules.Add(failures, key, $"The {ContractRules.Label(key)} field format is invalid.");
                continue;
            }

            sum += AnalyticalMoney.Truncate(weight, WeightDecimals);
            if (id == step.SourceCenterId)
            {
                ContractRules.Add(failures, key, "A step cannot allocate to its own sender.");
            }
        }

        if (sum != MaxWeight)
        {
            ContractRules.Add(failures, key, "The fixed percentages must add up to 100.0000.");
        }
    }
}
