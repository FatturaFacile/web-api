// <copyright file="GridSortDirection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Grid;

/// <summary>
/// Sort direction of a grid ("sort_dir=asc|desc"). Empty cells always come last, whatever the direction.
/// </summary>
public enum GridSortDirection
{
    /// <summary>
    /// Ascending order (the default).
    /// </summary>
    Ascending = 0,

    /// <summary>
    /// Descending order.
    /// </summary>
    Descending = 1,
}
