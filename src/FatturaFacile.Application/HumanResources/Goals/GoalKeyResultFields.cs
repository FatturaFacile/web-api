// <copyright file="GoalKeyResultFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>The writable values of a key result.</summary>
public abstract record GoalKeyResultFields
{
    /// <summary>Gets the metric.</summary>
    public Optional<string?> Metric { get; init; }

    /// <summary>Gets the unit of the metric.</summary>
    public Optional<string?> Unit { get; init; }

    /// <summary>Gets the value the metric starts from.</summary>
    public Optional<decimal?> StartValue { get; init; }

    /// <summary>Gets the value to reach.</summary>
    public Optional<decimal?> TargetValue { get; init; }

    /// <summary>Gets the value now.</summary>
    public Optional<decimal?> CurrentValue { get; init; }
}
