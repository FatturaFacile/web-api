// <copyright file="PpeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// An item of the register.
/// </summary>
/// <param name="Id">The item.</param>
/// <param name="SerialCode">The serial code.</param>
/// <param name="Category">The category.</param>
/// <param name="Size">The size.</param>
/// <param name="MinHeightCm">The smallest height.</param>
/// <param name="MaxHeightCm">The largest height.</param>
/// <param name="MinWeightKg">The smallest weight.</param>
/// <param name="MaxWeightKg">The largest weight.</param>
/// <param name="Brand">The brand.</param>
/// <param name="Model">The model.</param>
/// <param name="BatchNumber">The batch number.</param>
/// <param name="PurchaseDate">The purchase date.</param>
/// <param name="FirstUseDate">The first use date.</param>
/// <param name="ManufacturerMaxLifespanDate">The end of the lifespan.</param>
/// <param name="RentalCycleCount">The rental cycles.</param>
/// <param name="CumulativeUsageHours">The hours of use.</param>
/// <param name="LastInspectionDate">The last inspection.</param>
/// <param name="NextInspectionDueDate">The next inspection.</param>
/// <param name="Status">The status.</param>
/// <param name="BlockedReason">Why it cannot be handed out today.</param>
/// <param name="LifespanRemainingDays">The days left.</param>
/// <param name="LifespanPercentUsed">The share of the life used.</param>
/// <param name="IsAssignable">Whether it can be handed out today.</param>
public sealed record PpeDto(
    Guid Id,
    string SerialCode,
    string Category,
    string Size,
    int? MinHeightCm,
    int? MaxHeightCm,
    int? MinWeightKg,
    int? MaxWeightKg,
    string? Brand,
    string? Model,
    string? BatchNumber,
    DateOnly? PurchaseDate,
    DateOnly? FirstUseDate,
    DateOnly ManufacturerMaxLifespanDate,
    int RentalCycleCount,
    decimal CumulativeUsageHours,
    DateOnly? LastInspectionDate,
    DateOnly? NextInspectionDueDate,
    string Status,
    string? BlockedReason,
    int LifespanRemainingDays,
    decimal LifespanPercentUsed,
    bool IsAssignable)
{
    /// <summary>Builds the item as seen on a day.</summary>
    /// <param name="asset">The item.</param>
    /// <param name="today">The day.</param>
    /// <returns>The item as returned to the client.</returns>
    public static PpeDto From(PpeAsset asset, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(asset);
        var reason = asset.BlockedReason(today);
        return new PpeDto(
            asset.Id,
            asset.SerialCode,
            asset.Category,
            asset.Size,
            asset.MinHeightCm,
            asset.MaxHeightCm,
            asset.MinWeightKg,
            asset.MaxWeightKg,
            asset.Brand,
            asset.Model,
            asset.BatchNumber,
            asset.PurchaseDate,
            asset.FirstUseDate,
            asset.ManufacturerMaxLifespanDate,
            asset.RentalCycleCount,
            asset.CumulativeUsageHours,
            asset.LastInspectionDate,
            asset.NextInspectionDueDate,
            asset.Status,
            reason,
            asset.LifespanRemainingDays(today),
            asset.LifespanPercentUsed(today),
            reason is null);
    }
}
