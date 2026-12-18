// <copyright file="RpTargetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>A billable utilization target.</summary>
public sealed record RpTargetDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the target percentage.</summary>
    public decimal TargetPercent { get; init; }
}
