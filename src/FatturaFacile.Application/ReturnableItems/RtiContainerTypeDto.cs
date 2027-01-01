// <copyright file="RtiContainerTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A container type.</summary>
public sealed record RtiContainerTypeDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    string Category,
    string TrackingMode,
    string? PoolProvider,
    decimal? TareWeightKg,
    decimal? CapacityLiters,
    string? DimensionsCm,
    decimal ReplacementValue,
    decimal DepositAmount,
    string Currency,
    int DefaultFreeDays,
    decimal DefaultDailyDemurrageRate,
    string BillingCycle,
    bool RequiresSanitationOnReturn,
    int MaxUsesBeforeSanitation,
    bool RequiresPeriodicInspection,
    int? InspectionIntervalMonths,
    bool IsActive)
{
    /// <summary>The view of a type.</summary>
    /// <param name="t">The t.</param>
    /// <returns>The result.</returns>
    public static RtiContainerTypeDto From(RtiContainerType t)
    {
        ArgumentNullException.ThrowIfNull(t);
        return new(t.Id, t.Code, t.Name, t.Description, t.Category, t.TrackingMode, t.PoolProvider, t.TareWeightKg, t.CapacityLiters, t.DimensionsCm, t.ReplacementValue, t.DepositAmount, t.Currency, t.DefaultFreeDays, t.DefaultDailyDemurrageRate, t.BillingCycle, t.RequiresSanitationOnReturn, t.MaxUsesBeforeSanitation, t.RequiresPeriodicInspection, t.InspectionIntervalMonths, t.IsActive);
    }
}
