// <copyright file="CostCenterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>A cost center (Laravel "CostCenterResource").</summary>
public sealed record CostCenterDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the parent cost center.</summary>
    public Guid? ParentId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the type.</summary>
    public string CenterType { get; init; } = string.Empty;

    /// <summary>Gets the user who answers for the cost center.</summary>
    public Guid? ResponsibleUserId { get; init; }

    /// <summary>Gets a value indicating whether the cost center is in use.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the first day the cost center is valid.</summary>
    public DateOnly? ValidFrom { get; init; }

    /// <summary>Gets the last day the cost center is valid.</summary>
    public DateOnly? ValidTo { get; init; }
}
