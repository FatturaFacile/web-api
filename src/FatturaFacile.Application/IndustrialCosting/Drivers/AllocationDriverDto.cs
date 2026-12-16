// <copyright file="AllocationDriverDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Drivers;

/// <summary>An allocation driver.</summary>
public sealed record AllocationDriverDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the unit of measure.</summary>
    public string UnitOfMeasure { get; init; } = string.Empty;

    /// <summary>Gets the source.</summary>
    public string SourceModule { get; init; } = string.Empty;

    /// <summary>Gets the behaviour.</summary>
    public string DriverType { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the driver is a shared default.</summary>
    public bool IsGlobal { get; init; }
}
