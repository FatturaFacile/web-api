// <copyright file="HireEmployeeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>Hires an employee and opens the first contract.</summary>
public sealed record HireEmployeeCommand : ICommand<EmployeeDto>, ITransactionalRequest
{
    /// <summary>Gets the first name.</summary>
    public Optional<string?> FirstName { get; init; }

    /// <summary>Gets the last name.</summary>
    public Optional<string?> LastName { get; init; }

    /// <summary>Gets the work e-mail address.</summary>
    public Optional<string?> WorkEmail { get; init; }

    /// <summary>Gets the gross annual salary.</summary>
    public Optional<decimal?> BaseAnnualSalary { get; init; }

    /// <summary>Gets the hiring date, today when missing.</summary>
    public Optional<DateOnly?> HireDate { get; init; }

    /// <summary>Gets the employee number, generated when missing.</summary>
    public Optional<string?> EmployeeNumber { get; init; }

    /// <summary>Gets the platform user of the employee.</summary>
    public Optional<Guid?> UserId { get; init; }

    /// <summary>Gets the department.</summary>
    public Optional<Guid?> DepartmentId { get; init; }

    /// <summary>Gets the team.</summary>
    public Optional<Guid?> TeamId { get; init; }

    /// <summary>Gets the business unit.</summary>
    public Optional<Guid?> BusinessUnitId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the position.</summary>
    public Optional<Guid?> PositionId { get; init; }

    /// <summary>Gets the job grade.</summary>
    public Optional<Guid?> JobGradeId { get; init; }

    /// <summary>Gets the manager.</summary>
    public Optional<Guid?> ManagerId { get; init; }

    /// <summary>Gets the employment type.</summary>
    public Optional<string?> EmploymentType { get; init; }

    /// <summary>Gets the contract type.</summary>
    public Optional<string?> ContractType { get; init; }

    /// <summary>Gets the weekly hours.</summary>
    public Optional<decimal?> WeeklyHours { get; init; }

    /// <summary>Gets the length of the probation period in months.</summary>
    public Optional<int?> ProbationMonths { get; init; }
}
