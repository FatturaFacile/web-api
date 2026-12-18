// <copyright file="SetRpTargetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Sets the target of a department, of a cost center or (both null) of the tenant.</summary>
public sealed record SetRpTargetCommand : ICommand<RpTargetDto>, ITransactionalRequest
{
    /// <summary>Gets the department.</summary>
    public Optional<Guid?> DepartmentId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the target percentage.</summary>
    public Optional<decimal?> TargetPercent { get; init; }
}
