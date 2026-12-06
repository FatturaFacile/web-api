// <copyright file="GridRows.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Shared fixture data for the grid engine tests.
/// </summary>
public static class GridRows
{
    public static GridRow Beta { get; } = new() { Id = IdOf(3), Name = "beta", Amount = 10m, Quantity = 5, Status = GridRowStatus.Active, Active = true };

    public static GridRow Unnamed { get; } = new() { Id = IdOf(2), Name = null, Amount = 5m, Quantity = null, Status = GridRowStatus.Draft };

    public static GridRow Alpha { get; } = new() { Id = IdOf(4), Name = "alpha", Amount = 20m, Quantity = 1, Status = GridRowStatus.Active, Active = true };

    public static GridRow Blank { get; } = new() { Id = IdOf(1), Name = string.Empty, Amount = 5m, Quantity = 3, Status = GridRowStatus.Closed };

    /// <summary>
    /// Gets the rows in source order: Beta, Unnamed, Alpha, Blank.
    /// </summary>
    public static IReadOnlyList<GridRow> All { get; } = [Beta, Unnamed, Alpha, Blank];

    public static IQueryable<GridRow> Query() => All.AsQueryable();

    public static GridColumnMap<GridRow> Columns(bool withId = true)
    {
        var map = new GridColumnMap<GridRow>();
        if (withId)
        {
            map.Add("id", r => r.Id);
        }

        return map
            .Add("name", r => r.Name)
            .Add("amount", r => r.Amount)
            .Add("quantity", r => r.Quantity)
            .Add("status", r => r.Status)
            .Add("active", r => r.Active)
            .Add("created_at", r => r.CreatedAt);
    }

    public static Guid IdOf(int order) => new(order, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
}
