// <copyright file="BomFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>The fields of a bill of materials form.</summary>
public abstract record BomFields
{
    /// <summary>Gets the produced item.</summary>
    public Optional<Guid?> MfgItemId { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the number.</summary>
    public Optional<string?> BomNumber { get; init; }

    /// <summary>Gets the revision.</summary>
    public Optional<string?> Revision { get; init; }

    /// <summary>Gets the type.</summary>
    public Optional<string?> BomType { get; init; }

    /// <summary>Gets the base quantity.</summary>
    public Optional<decimal?> BaseQuantity { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public Optional<string?> Uom { get; init; }

    /// <summary>Gets the start of validity.</summary>
    public Optional<DateOnly?> EffectiveFrom { get; init; }

    /// <summary>Gets the end of validity.</summary>
    public Optional<DateOnly?> EffectiveTo { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the lines.</summary>
    public Optional<IReadOnlyList<BomComponentInput>?> Components { get; init; }
}
