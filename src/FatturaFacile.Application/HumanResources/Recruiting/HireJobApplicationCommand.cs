// <copyright file="HireJobApplicationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Hires the candidate of an application as an employee, optionally starting an onboarding from a template.</summary>
public sealed record HireJobApplicationCommand : ICommand<HiredEmployeeDto>, ITransactionalRequest
{
    /// <summary>Gets the application.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the gross annual salary.</summary>
    public Optional<decimal?> BaseAnnualSalary { get; init; }

    /// <summary>Gets the day the employee starts.</summary>
    public Optional<DateOnly?> HireDate { get; init; }

    /// <summary>Gets the work e-mail address (the e-mail of the candidate when left out).</summary>
    public Optional<string?> WorkEmail { get; init; }

    /// <summary>Gets the department (the one of the posting when left out).</summary>
    public Optional<Guid?> DepartmentId { get; init; }

    /// <summary>Gets the position (the one of the posting when left out).</summary>
    public Optional<Guid?> PositionId { get; init; }

    /// <summary>Gets the employment type (the one of the posting when left out).</summary>
    public Optional<string?> EmploymentType { get; init; }

    /// <summary>Gets the contract type (permanent when left out).</summary>
    public Optional<string?> ContractType { get; init; }

    /// <summary>Gets the weekly hours, from 1 to 60 (40 when left out).</summary>
    public Optional<decimal?> WeeklyHours { get; init; }

    /// <summary>Gets the length of the probation period in months, from 0 to 12 (3 when left out).</summary>
    public Optional<int?> ProbationMonths { get; init; }

    /// <summary>Gets the onboarding template whose tasks are started for the new employee.</summary>
    public Optional<Guid?> OnboardingTemplateId { get; init; }
}
