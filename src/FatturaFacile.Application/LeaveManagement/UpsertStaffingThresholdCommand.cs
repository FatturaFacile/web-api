// <copyright file="UpsertStaffingThresholdCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Sets the minimum staffing (presidio minimo) of a department: the threshold is created, or replaced; the dates and notes are set to what is
/// sent, while a flag that is not sent keeps its value.
/// </summary>
public sealed record UpsertStaffingThresholdCommand : ICommand<LmStaffingThresholdDto>, ITransactionalRequest
{
    /// <summary>Gets the department.</summary>
    public Guid DepartmentId { get; init; }

    /// <summary>Gets the fewest people who must be present.</summary>
    public int? MinPresentCount { get; init; }

    /// <summary>Gets the smallest share of the department who must be present, in percent.</summary>
    public decimal? MinPresentPercent { get; init; }

    /// <summary>Gets a value indicating whether a request that breaks the minimum is refused.</summary>
    public bool? EnforceHardBlock { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly? EffectiveFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? EffectiveTo { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets a value indicating whether the threshold is used.</summary>
    public bool? IsActive { get; init; }
}
