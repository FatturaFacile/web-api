// <copyright file="LoadUnitCountsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Overview;

/// <summary>
/// The number of load units per status.
/// </summary>
/// <param name="Created">The units created.</param>
/// <param name="Open">The units being filled.</param>
/// <param name="Sealed">The units sealed.</param>
/// <param name="Stored">The units stored in a bin.</param>
/// <param name="InTransit">The units on their way.</param>
/// <param name="Staged">The units staged for loading.</param>
/// <param name="Shipped">The units shipped.</param>
/// <param name="Consumed">The units consumed.</param>
/// <param name="Damaged">The units damaged.</param>
public sealed record LoadUnitCountsDto(int Created, int Open, int Sealed, int Stored, int InTransit, int Staged, int Shipped, int Consumed, int Damaged)
{
    /// <summary>Gets the counts of a warehouse without load units.</summary>
    public static LoadUnitCountsDto Empty { get; } = new(Created: 0, Open: 0, Sealed: 0, Stored: 0, InTransit: 0, Staged: 0, Shipped: 0, Consumed: 0, Damaged: 0);
}
