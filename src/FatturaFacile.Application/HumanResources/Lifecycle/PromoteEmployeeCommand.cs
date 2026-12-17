// <copyright file="PromoteEmployeeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>Promotes an employee to a new salary and optionally a new position or grade.</summary>
public sealed record PromoteEmployeeCommand : ICommand<EmployeeLifecycleEventDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the new position.</summary>
    public Optional<Guid?> NewPositionId { get; init; }

    /// <summary>Gets the new job grade.</summary>
    public Optional<Guid?> NewJobGradeId { get; init; }

    /// <summary>Gets the new gross annual salary.</summary>
    public Optional<decimal?> NewBaseAnnualSalary { get; init; }

    /// <summary>Gets the effective date.</summary>
    public Optional<DateOnly?> EffectiveDate { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
