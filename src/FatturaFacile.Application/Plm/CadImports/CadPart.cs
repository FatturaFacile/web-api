// <copyright file="CadPart.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.CadImports;

/// <summary>One part of a CAD export, stored with the import session.</summary>
public sealed record CadPart
{
    /// <summary>Gets the item code.</summary>
    public string ItemCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; } = 1m;

    /// <summary>Gets the unit of measure.</summary>
    public string Uom { get; init; } = "PCS";

    /// <summary>Gets the unit cost.</summary>
    public decimal UnitCost { get; init; }

    /// <summary>Gets the level below the product.</summary>
    public int Level { get; init; } = 1;

    /// <summary>Gets the parent code.</summary>
    public string? ParentCode { get; init; }

    /// <summary>Gets the drawing number.</summary>
    public string? DrawingNumber { get; init; }

    /// <summary>Gets a value indicating whether the part complies with RoHS.</summary>
    public bool RohsCompliant { get; init; } = true;

    /// <summary>Gets a value indicating whether the part complies with REACH.</summary>
    public bool ReachCompliant { get; init; } = true;

    /// <summary>Gets a value indicating whether the part complies with the conflict minerals rules.</summary>
    public bool ConflictMineralsCompliant { get; init; } = true;
}
