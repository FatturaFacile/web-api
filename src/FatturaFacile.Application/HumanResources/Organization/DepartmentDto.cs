// <copyright file="DepartmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>A department.</summary>
public sealed record DepartmentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the parent department.</summary>
    public Guid? ParentId { get; init; }

    /// <summary>Gets the business unit.</summary>
    public Guid? BusinessUnitId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the manager.</summary>
    public Guid? ManagerEmployeeId { get; init; }

    /// <summary>Gets a value indicating whether the department is in use.</summary>
    public bool IsActive { get; init; }
}
