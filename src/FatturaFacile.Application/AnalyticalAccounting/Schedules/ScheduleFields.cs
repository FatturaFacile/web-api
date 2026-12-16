// <copyright file="ScheduleFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>The fields shared by the creation and the change of a step-down schedule (Laravel "ScheduleRequest").</summary>
public abstract record ScheduleFields
{
    /// <summary>Gets the name (up to 160 characters), unique among the schedules of the tenant.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description (up to 2000 characters).</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets a value indicating whether the schedule can be used; a schedule is active unless it is sent as inactive.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the steps of the cascade, at least one.</summary>
    public Optional<IReadOnlyList<ScheduleStepInput>?> Steps { get; init; }
}
