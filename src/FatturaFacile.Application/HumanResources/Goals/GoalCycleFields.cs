// <copyright file="GoalCycleFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>The writable values of a goal cycle.</summary>
public abstract record GoalCycleFields
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> StartsOn { get; init; }

    /// <summary>Gets the last day.</summary>
    public Optional<DateOnly?> EndsOn { get; init; }

    /// <summary>Gets the status (draft or active).</summary>
    public Optional<string?> Status { get; init; }
}
