// <copyright file="ActivityPoolFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>The fields of an activity pool.</summary>
public abstract record ActivityPoolFields
{
    /// <summary>Gets the center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the kind of activity.</summary>
    public Optional<string?> ActivityType { get; init; }

    /// <summary>Gets the driver.</summary>
    public Optional<Guid?> DriverId { get; init; }

    /// <summary>Gets the cost.</summary>
    public Optional<decimal?> TotalActivityCost { get; init; }

    /// <summary>Gets the driver volume.</summary>
    public Optional<decimal?> TotalDriverVolume { get; init; }

    /// <summary>Gets the standard cost per driver unit.</summary>
    public Optional<decimal?> StandardRatePerDriverUnit { get; init; }
}
