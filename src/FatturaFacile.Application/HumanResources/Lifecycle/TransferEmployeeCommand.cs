// <copyright file="TransferEmployeeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>Moves an employee within the organisation.</summary>
public sealed record TransferEmployeeCommand : ICommand<EmployeeLifecycleEventDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the new department.</summary>
    public Optional<Guid?> ToDepartmentId { get; init; }

    /// <summary>Gets the new team.</summary>
    public Optional<Guid?> ToTeamId { get; init; }

    /// <summary>Gets the new business unit.</summary>
    public Optional<Guid?> ToBusinessUnitId { get; init; }

    /// <summary>Gets the new cost center.</summary>
    public Optional<Guid?> ToCostCenterId { get; init; }

    /// <summary>Gets the new position.</summary>
    public Optional<Guid?> ToPositionId { get; init; }

    /// <summary>Gets the new manager.</summary>
    public Optional<Guid?> ToManagerId { get; init; }

    /// <summary>Gets the effective date.</summary>
    public Optional<DateOnly?> EffectiveDate { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
