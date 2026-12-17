// <copyright file="RoutingFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>The fields of a routing form.</summary>
public abstract record RoutingFields
{
    /// <summary>Gets the produced item.</summary>
    public Optional<Guid?> MfgItemId { get; init; }

    /// <summary>Gets the bill of materials.</summary>
    public Optional<Guid?> BomId { get; init; }

    /// <summary>Gets the status.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the revision label.</summary>
    public Optional<string?> Revision { get; init; }

    /// <summary>Gets whether the routing becomes the default of the item.</summary>
    public Optional<bool?> IsDefault { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> EffectiveFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public Optional<DateOnly?> EffectiveTo { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the ordered operations.</summary>
    public Optional<IReadOnlyList<RoutingOperationInput>?> Operations { get; init; }
}
