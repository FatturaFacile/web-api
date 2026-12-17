// <copyright file="StartStatusPeriodCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Employees;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>Starts a suspension or a parental leave.</summary>
public sealed record StartStatusPeriodCommand : ICommand<EmployeeDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the status of the period.</summary>
    public required string Status { get; init; }

    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> EffectiveDate { get; init; }

    /// <summary>Gets the planned last day.</summary>
    public Optional<DateOnly?> EndsOn { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
