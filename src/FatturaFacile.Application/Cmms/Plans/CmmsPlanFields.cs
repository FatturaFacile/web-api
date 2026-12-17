// <copyright file="CmmsPlanFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>The fields of a maintenance plan as sent.</summary>
public abstract record CmmsPlanFields
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the asset.</summary>
    public Optional<Guid?> AssetId { get; init; }

    /// <summary>Gets the trigger.</summary>
    public Optional<string?> TriggerType { get; init; }

    /// <summary>Gets the calendar interval.</summary>
    public Optional<int?> TimeInterval { get; init; }

    /// <summary>Gets the calendar unit.</summary>
    public Optional<string?> TimeUnit { get; init; }

    /// <summary>Gets the meter units between two executions.</summary>
    public Optional<decimal?> UsageInterval { get; init; }

    /// <summary>Gets the days of advance notice.</summary>
    public Optional<int?> AdvanceNoticeDays { get; init; }

    /// <summary>Gets the days of tolerance.</summary>
    public Optional<int?> ToleranceDays { get; init; }

    /// <summary>Gets the estimated minutes.</summary>
    public Optional<int?> EstimatedDurationMinutes { get; init; }

    /// <summary>Gets the required skills.</summary>
    public Optional<IReadOnlyList<string>?> RequiredSkills { get; init; }

    /// <summary>Gets the safety instructions.</summary>
    public Optional<string?> SafetyInstructions { get; init; }

    /// <summary>Gets the lock-out/tag-out procedure.</summary>
    public Optional<string?> LotoProcedure { get; init; }

    /// <summary>Gets the priority.</summary>
    public Optional<string?> Priority { get; init; }

    /// <summary>Gets whether the plan is active.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the date the calendar cycle starts from.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the checklist, which replaces the previous one.</summary>
    public Optional<IReadOnlyList<CmmsPlanTaskInput>?> Tasks { get; init; }

    /// <summary>Gets the spare parts, which replace the previous ones.</summary>
    public Optional<IReadOnlyList<CmmsPlanPartInput>?> Parts { get; init; }
}
