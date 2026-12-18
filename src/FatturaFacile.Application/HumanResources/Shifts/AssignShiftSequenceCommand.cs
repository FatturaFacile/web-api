// <copyright file="AssignShiftSequenceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Makes an employee follow a shift sequence for a period; the offset starts the rotation further on.</summary>
public sealed record AssignShiftSequenceCommand : ICommand<ShiftSequenceAssignmentDto>, ITransactionalRequest
{
    /// <summary>Gets the employee (the personnel record).</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the sequence.</summary>
    public Optional<Guid?> ShiftSequenceId { get; init; }

    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the last day; null for no end.</summary>
    public Optional<DateOnly?> EndDate { get; init; }

    /// <summary>Gets the days the rotation starts further on.</summary>
    public Optional<int?> OffsetDays { get; init; }
}
