// <copyright file="CreateRpAllocationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Books an employee on a project (and work breakdown node) or holds them for an open opportunity.</summary>
public sealed record CreateRpAllocationCommand : ICommand<RpAllocationOutcomeDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the booking type, SoftTentative or HardCommitted.</summary>
    public Optional<string?> BookingType { get; init; }

    /// <summary>Gets the project, required for a committed booking.</summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>Gets the work breakdown node.</summary>
    public Optional<Guid?> WbsNodeId { get; init; }

    /// <summary>Gets the role.</summary>
    public Optional<Guid?> RoleId { get; init; }

    /// <summary>Gets the opportunity a tentative booking waits for.</summary>
    public Optional<Guid?> CrmOpportunityId { get; init; }

    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public Optional<DateOnly?> EndDate { get; init; }

    /// <summary>Gets the hours booked on every working day, above 0 and up to 24.</summary>
    public Optional<decimal?> AllocatedHoursPerDay { get; init; }

    /// <summary>Gets a value indicating whether the hours are billable, true when absent.</summary>
    public Optional<bool?> IsBillable { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets a value indicating whether the booking may overload the employee, true when absent.</summary>
    public Optional<bool?> AllowOverload { get; init; }

    /// <summary>Gets the skills the booking needs: a lapsed skill or certificate becomes a warning.</summary>
    public Optional<IReadOnlyList<string>?> RequiredSkillIds { get; init; }
}
