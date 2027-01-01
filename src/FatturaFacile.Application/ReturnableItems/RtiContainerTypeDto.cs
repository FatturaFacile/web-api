// <copyright file="RtiContainerTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A container type.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="Category">The category.</param>
/// <param name="TrackingMode">The tracking mode.</param>
/// <param name="PoolProvider">The pool provider.</param>
/// <param name="TareWeightKg">The tare weight kg.</param>
/// <param name="CapacityLiters">The capacity liters.</param>
/// <param name="DimensionsCm">The dimensions cm.</param>
/// <param name="ReplacementValue">The replacement value.</param>
/// <param name="DepositAmount">The deposit amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="DefaultFreeDays">The default free days.</param>
/// <param name="DefaultDailyDemurrageRate">The default daily demurrage rate.</param>
/// <param name="BillingCycle">The billing cycle.</param>
/// <param name="RequiresSanitationOnReturn">The requires sanitation on return.</param>
/// <param name="MaxUsesBeforeSanitation">The max uses before sanitation.</param>
/// <param name="RequiresPeriodicInspection">The requires periodic inspection.</param>
/// <param name="InspectionIntervalMonths">The inspection interval months.</param>
/// <param name="IsActive">The is active.</param>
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
    /// <param name="t">Container type.</param>
    /// <returns>The container type.</returns>
    public static RtiContainerTypeDto From(RtiContainerType t)
    {
        ArgumentNullException.ThrowIfNull(t);
        return new(t.Id, t.Code, t.Name, t.Description, t.Category, t.TrackingMode, t.PoolProvider, t.TareWeightKg, t.CapacityLiters, t.DimensionsCm, t.ReplacementValue, t.DepositAmount, t.Currency, t.DefaultFreeDays, t.DefaultDailyDemurrageRate, t.BillingCycle, t.RequiresSanitationOnReturn, t.MaxUsesBeforeSanitation, t.RequiresPeriodicInspection, t.InspectionIntervalMonths, t.IsActive);
    }
}
