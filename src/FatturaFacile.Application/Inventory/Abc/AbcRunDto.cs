// <copyright file="AbcRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// A stored ABC run (the legacy "InventoryAbcRunResource"); the items are only present when they were loaded.
/// </summary>
/// <param name="Id">The run.</param>
/// <param name="WarehouseId">The warehouse the run was limited to.</param>
/// <param name="PeriodDays">The length of the period.</param>
/// <param name="AShare">The share of class A, two decimals.</param>
/// <param name="BShare">The share of classes A and B, two decimals.</param>
/// <param name="PeriodStart">The start of the period.</param>
/// <param name="PeriodEnd">The end of the period.</param>
/// <param name="TotalConsumptionValue">The total consumption value, two decimals.</param>
/// <param name="ItemCount">The number of ranked items.</param>
/// <param name="ClassACount">The number of class A items.</param>
/// <param name="ClassBCount">The number of class B items.</param>
/// <param name="ClassCCount">The number of class C items.</param>
/// <param name="Applied">Whether the classes were applied to the stock items.</param>
/// <param name="RunBy">The user that started the run.</param>
/// <param name="CreatedAt">When the run was stored.</param>
/// <param name="Items">The ranked items, by rank; <see langword="null"/> in a list.</param>
public sealed record AbcRunDto(
    Guid Id,
    Guid? WarehouseId,
    int PeriodDays,
    string AShare,
    string BShare,
    DateTime PeriodStart,
    DateTime PeriodEnd,
    string TotalConsumptionValue,
    int ItemCount,
    int ClassACount,
    int ClassBCount,
    int ClassCCount,
    bool Applied,
    Guid? RunBy,
    DateTime? CreatedAt,
    IReadOnlyList<AbcRunItemDto>? Items)
{
    /// <summary>
    /// Formats a value with two decimals, as the legacy decimal casts do.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    public static string Two(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>
    /// Maps a run.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="items">The ranked items, or <see langword="null"/> when they were not loaded.</param>
    /// <returns>The DTO.</returns>
    public static AbcRunDto From(InventoryAbcRun run, IReadOnlyList<AbcRunItemDto>? items)
    {
        ArgumentNullException.ThrowIfNull(run);
        return new AbcRunDto(
            run.Id,
            run.WarehouseId,
            run.PeriodDays,
            Two(run.AShare),
            Two(run.BShare),
            run.PeriodStart,
            run.PeriodEnd,
            Two(run.TotalConsumptionValue),
            run.ItemCount,
            run.ClassACount,
            run.ClassBCount,
            run.ClassCCount,
            run.Applied,
            run.RunBy,
            run.CreatedAt,
            items);
    }
}
