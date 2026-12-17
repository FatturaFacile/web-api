// <copyright file="CadPartInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.CadImports;

/// <summary>A sent part.</summary>
public sealed record CadPartInput
{
    /// <summary>Gets the item code.</summary>
    public Optional<string?> ItemCode { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public Optional<string?> Uom { get; init; }

    /// <summary>Gets the unit cost.</summary>
    public Optional<decimal?> UnitCost { get; init; }

    /// <summary>Gets the level.</summary>
    public Optional<int?> Level { get; init; }

    /// <summary>Gets the parent code.</summary>
    public Optional<string?> ParentCode { get; init; }

    /// <summary>Gets the drawing number.</summary>
    public Optional<string?> DrawingNumber { get; init; }

    /// <summary>Gets whether the part complies with RoHS.</summary>
    public Optional<bool?> RohsCompliant { get; init; }

    /// <summary>Gets whether the part complies with REACH.</summary>
    public Optional<bool?> ReachCompliant { get; init; }

    /// <summary>Gets whether the part complies with the conflict minerals rules.</summary>
    public Optional<bool?> ConflictMineralsCompliant { get; init; }

    /// <summary>Converts a validated input to a part.</summary>
    /// <returns>The part.</returns>
    public CadPart ToPart() => new()
    {
        ItemCode = ItemCode.Value ?? string.Empty,
        Name = Name.Value ?? string.Empty,
        Quantity = Quantity.Value ?? 1m,
        Uom = Uom.Value ?? "PCS",
        UnitCost = UnitCost.Value ?? 0m,
        Level = Level.Value ?? 1,
        ParentCode = ParentCode.Value,
        DrawingNumber = DrawingNumber.Value,
        RohsCompliant = RohsCompliant.Value ?? true,
        ReachCompliant = ReachCompliant.Value ?? true,
        ConflictMineralsCompliant = ConflictMineralsCompliant.Value ?? true,
    };
}
