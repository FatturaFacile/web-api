// <copyright file="SaveRosterAssignmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Creates a shift from a template, assigned to an employee or open, or assigns and moves an existing one.</summary>
public sealed record SaveRosterAssignmentCommand : ICommand<RosterAssignmentResultDto>, ITransactionalRequest
{
    /// <summary>Gets the shift to move, or null to create one.</summary>
    public Guid? AssignmentId { get; init; }

    /// <summary>Gets the roster period; required to create a shift, ignored for an existing one.</summary>
    public Guid? RosterSchedulePeriodId { get; init; }

    /// <summary>Gets the local day of the shift.</summary>
    public DateOnly? ShiftDate { get; init; }

    /// <summary>Gets the shift template.</summary>
    public Guid? ShiftTemplateId { get; init; }

    /// <summary>Gets the employee, or null for an open shift.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets the role or skill the shift requires; an existing shift keeps its own when this is null.</summary>
    public Guid? RequiredRoleOrSkillId { get; init; }
}
