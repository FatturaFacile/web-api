// <copyright file="GoalKeyResultWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Builds and changes key results.</summary>
public static class GoalKeyResultWriter
{
    /// <summary>Builds a new key result; its current value starts at its start value.</summary>
    /// <param name="goalId">The goal.</param>
    /// <param name="fields">The sent values.</param>
    /// <param name="order">The position among the key results of the goal.</param>
    /// <returns>The key result, with its progress.</returns>
    public static GoalKeyResult Build(Guid goalId, GoalKeyResultFields fields, int order)
    {
        ArgumentNullException.ThrowIfNull(fields);
        var start = fields.StartValue.Or(fallback: null) ?? 0m;
        var keyResult = new GoalKeyResult
        {
            GoalId = goalId,
            Metric = fields.Metric.Value!.Trim(),
            Unit = fields.Unit.Or(fallback: null),
            StartValue = start,
            TargetValue = fields.TargetValue.Value!.Value,
            CurrentValue = fields.CurrentValue.Or(fallback: null) ?? start,
            SortOrder = order,
        };
        keyResult.Progress = GoalRules.KeyResultProgress(keyResult.StartValue, keyResult.TargetValue, keyResult.CurrentValue);
        return keyResult;
    }

    /// <summary>Applies the sent values to a key result and works out its progress again.</summary>
    /// <param name="keyResult">The key result.</param>
    /// <param name="fields">The sent values.</param>
    public static void Apply(GoalKeyResult keyResult, GoalKeyResultFields fields)
    {
        ArgumentNullException.ThrowIfNull(keyResult);
        ArgumentNullException.ThrowIfNull(fields);
        keyResult.Metric = fields.Metric.Or(fallback: null)?.Trim() ?? keyResult.Metric;
        keyResult.Unit = fields.Unit.Or(keyResult.Unit);
        keyResult.StartValue = fields.StartValue.Or(fallback: null) ?? keyResult.StartValue;
        keyResult.TargetValue = fields.TargetValue.Or(fallback: null) ?? keyResult.TargetValue;
        keyResult.CurrentValue = fields.CurrentValue.Or(fallback: null) ?? keyResult.CurrentValue;
        keyResult.Progress = GoalRules.KeyResultProgress(keyResult.StartValue, keyResult.TargetValue, keyResult.CurrentValue);
    }
}
