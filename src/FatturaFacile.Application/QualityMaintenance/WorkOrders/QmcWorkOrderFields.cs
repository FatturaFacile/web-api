// <copyright file="QmcWorkOrderFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>The fields of a new work order or of a change.</summary>
public abstract record QmcWorkOrderFields
{
    /// <summary>Gets the asset.</summary>
    public Optional<Guid?> AssetId { get; init; }

    /// <summary>Gets the kind of work.</summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>Gets the maintenance plan.</summary>
    public Optional<Guid?> PlanId { get; init; }

    /// <summary>Gets whether the work order is a draft.</summary>
    public Optional<bool?> Draft { get; init; }

    /// <summary>Gets the checklist steps.</summary>
    public Optional<IReadOnlyList<QmcWorkOrderTaskInput>?> Tasks { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the priority.</summary>
    public Optional<string?> Priority { get; init; }

    /// <summary>Gets the scheduled date.</summary>
    public Optional<DateOnly?> ScheduledDate { get; init; }

    /// <summary>Gets the assigned technician.</summary>
    public Optional<Guid?> AssignedTechnicianId { get; init; }

    /// <summary>Gets the technicians.</summary>
    public Optional<IReadOnlyList<string>?> TechnicianIds { get; init; }

    /// <summary>Gets the problem.</summary>
    public Optional<string?> ProblemDescription { get; init; }

    /// <summary>Gets the symptom.</summary>
    public Optional<string?> Symptom { get; init; }

    /// <summary>Gets the cause.</summary>
    public Optional<string?> Cause { get; init; }

    /// <summary>Gets the remedy.</summary>
    public Optional<string?> Remedy { get; init; }

    /// <summary>Gets the failure code.</summary>
    public Optional<string?> FailureCode { get; init; }

    /// <summary>Gets the non-conformity.</summary>
    public Optional<Guid?> NcrId { get; init; }

    /// <summary>Gets the condition rule.</summary>
    public Optional<Guid?> ConditionRuleId { get; init; }

    /// <summary>Gets the estimated cost.</summary>
    public Optional<decimal?> EstimatedCost { get; init; }

    /// <summary>Gets whether the work stops the asset.</summary>
    public Optional<bool?> StopsAsset { get; init; }
}
