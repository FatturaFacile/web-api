// <copyright file="CreateShiftExceptionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Departs from the sequences on a day, for an employee, a department or the company; without a shift type the day stays free.</summary>
public sealed record CreateShiftExceptionCommand : ICommand<ShiftExceptionDto>, ITransactionalRequest
{
    /// <summary>Gets the day.</summary>
    public Optional<DateOnly?> ExceptionDate { get; init; }

    /// <summary>Gets the employee.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the department.</summary>
    public Optional<Guid?> DepartmentId { get; init; }

    /// <summary>Gets the shift type of the day.</summary>
    public Optional<Guid?> ShiftTypeId { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
