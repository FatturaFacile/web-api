// <copyright file="DriverDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>An allocation driver (Laravel "DriverResource").</summary>
public sealed record DriverDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the driver type.</summary>
    public string DriverType { get; init; } = string.Empty;

    /// <summary>Gets the unit of measure.</summary>
    public string? Unit { get; init; }

    /// <summary>Gets a value indicating whether the driver is a system driver.</summary>
    public bool IsSystem { get; init; }

    /// <summary>Gets a value indicating whether the driver can be used.</summary>
    public bool IsActive { get; init; }
}
