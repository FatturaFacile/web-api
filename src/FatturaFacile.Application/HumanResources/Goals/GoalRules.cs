// <copyright file="GoalRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>The progress arithmetic of the goals: key results, averages and the weighted roll-up.</summary>
public static class GoalRules
{
    /// <summary>The highest progress.</summary>
    public const decimal FullProgress = 100m;

    /// <summary>Limits a progress to the range from 0 to 100.</summary>
    /// <param name="progress">The progress.</param>
    /// <returns>The progress within the range.</returns>
    public static decimal Clamp(decimal progress) => Math.Max(0m, Math.Min(FullProgress, progress));

    /// <summary>Works out how far a key result is on its way from the start value to the target.</summary>
    /// <param name="start">The start value.</param>
    /// <param name="target">The target value.</param>
    /// <param name="current">The current value.</param>
    /// <returns>The progress from 0 to 100; a key result without distance is complete once the target is met.</returns>
    public static decimal KeyResultProgress(decimal start, decimal target, decimal current)
    {
        var onTarget = current >= target ? FullProgress : 0m;
        return target == start ? onTarget : Math.Round(Clamp((current - start) / (target - start) * FullProgress), 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>Averages progress figures.</summary>
    /// <param name="progress">The figures.</param>
    /// <returns>The average, or null without figures.</returns>
    public static decimal? Average(IReadOnlyCollection<decimal> progress)
    {
        ArgumentNullException.ThrowIfNull(progress);
        return progress.Count == 0 ? null : Math.Round(progress.Average(), 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>Averages progress figures by weight.</summary>
    /// <param name="goals">The weights and progress figures.</param>
    /// <returns>The weighted average, or null without goals or without any weight.</returns>
    public static decimal? WeightedAverage(IReadOnlyCollection<(decimal Weight, decimal Progress)> goals)
    {
        ArgumentNullException.ThrowIfNull(goals);
        var weight = goals.Sum(x => x.Weight);
        return goals.Count == 0 || weight <= 0m ? null : Math.Round(goals.Sum(x => x.Progress * x.Weight) / weight, 2, MidpointRounding.AwayFromZero);
    }
}
