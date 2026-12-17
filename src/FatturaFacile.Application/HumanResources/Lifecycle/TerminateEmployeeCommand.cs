// <copyright file="TerminateEmployeeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Employees;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>Ends the employment of an employee.</summary>
public sealed record TerminateEmployeeCommand : ICommand<EmployeeDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the last day of employment.</summary>
    public Optional<DateOnly?> TerminationDate { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets whether the event is recorded as an offboarding, true when left out.</summary>
    public Optional<bool?> StartOffboarding { get; init; }

    /// <summary>Gets the day the notice was given.</summary>
    public Optional<DateOnly?> NoticeGivenOn { get; init; }

    /// <summary>Gets the terminating party, employer or employee.</summary>
    public Optional<string?> TerminatedBy { get; init; }

    /// <summary>Gets the offboarding template.</summary>
    public Optional<Guid?> OffboardingTemplateId { get; init; }
}
