// <copyright file="AssignSuccessorCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Designates the successor of a position.</summary>
public sealed record AssignSuccessorCommand : ICommand<PositionDto>, ITransactionalRequest
{
    /// <summary>Gets the position.</summary>
    public Guid PositionId { get; init; }

    /// <summary>Gets the successor.</summary>
    public Optional<Guid?> SuccessorEmployeeId { get; init; }

    /// <summary>Gets the readiness of the successor.</summary>
    public Optional<string?> ReadinessLevel { get; init; }
}
