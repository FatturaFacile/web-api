// <copyright file="PrintAfterTableFlow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The block of elements placed after the last row of the table (flow "after_table").</summary>
/// <param name="Members">The elements of the block.</param>
/// <param name="Page">The index of the page the block is drawn on.</param>
/// <param name="Shift">The distance in millimetres every element is moved down from its declared position.</param>
internal sealed record PrintAfterTableFlow(IReadOnlyList<PrintLayoutElement> Members, int Page, double Shift)
{
    /// <summary>Gets the block of a layout in which no element flows after the table.</summary>
    public static PrintAfterTableFlow None { get; } = new([], 0, 0d);
}
