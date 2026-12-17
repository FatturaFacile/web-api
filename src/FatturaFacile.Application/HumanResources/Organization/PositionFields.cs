// <copyright file="PositionFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>The writable values of a position.</summary>
public abstract record PositionFields
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the job title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the department.</summary>
    public Optional<Guid?> DepartmentId { get; init; }

    /// <summary>Gets the job grade.</summary>
    public Optional<Guid?> JobGradeId { get; init; }

    /// <summary>Gets the position reported to.</summary>
    public Optional<Guid?> ReportsToPositionId { get; init; }

    /// <summary>Gets the budgeted headcount.</summary>
    public Optional<int?> HeadcountBudget { get; init; }

    /// <summary>Gets the critical role flag.</summary>
    public Optional<bool?> IsCriticalRole { get; init; }

    /// <summary>Gets the active flag.</summary>
    public Optional<bool?> IsActive { get; init; }
}
