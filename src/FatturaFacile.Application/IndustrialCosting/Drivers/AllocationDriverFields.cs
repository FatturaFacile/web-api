// <copyright file="AllocationDriverFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Drivers;

/// <summary>The fields of an allocation driver.</summary>
public abstract record AllocationDriverFields
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public Optional<string?> UnitOfMeasure { get; init; }

    /// <summary>Gets the source.</summary>
    public Optional<string?> SourceModule { get; init; }

    /// <summary>Gets the behaviour.</summary>
    public Optional<string?> DriverType { get; init; }
}
