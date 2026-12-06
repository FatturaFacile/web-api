// <copyright file="GridRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// A plain row used to exercise the grid engine with LINQ to Objects.
/// </summary>
public sealed class GridRow
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string? Name { get; init; }

    public decimal Amount { get; init; }

    public int? Quantity { get; init; }

    public GridRowStatus Status { get; init; }

    public bool Active { get; init; }

    public DateTime CreatedAt { get; init; }
}
