// <copyright file="TeamDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>A team of the company.</summary>
public sealed record TeamDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets or initializes a value indicating whether the team is in use.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }
}
